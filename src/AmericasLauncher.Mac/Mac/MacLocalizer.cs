// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace AmericasLauncher.Mac;

/// <summary>
/// Launcher language on the Mac: English, Ukrainian, Russian, French, Spanish or Simplified Chinese (the original launcher's v2.0.0 added
/// English and Russian, v2.0.5 French and Spanish; its Localizer walks WPF controls, so the Mac has this Avalonia one built the same way). The interface is
/// written in English in XAML and code; <see cref="T"/> translates one string, and <see cref="ApplyAll"/> walks the
/// open windows and swaps the text it finds, keeping the English original so switching back restores it. While a
/// translation is on, a timer repeats the walk so text that code sets later follows. Logs and release notes stay
/// in English. The translations are in MacLocalizer.Uk.cs, .Ru.cs, .Fr.cs, .Es.cs and .Zh.cs as "English ||| translation"
/// lines; {0}, {1} stand for any text and {n0} for a number.
/// </summary>
public static partial class MacLocalizer
{
    public const string English = "en";
    public const string Ukrainian = "uk";
    public const string Russian = "ru";
    public const string French = "fr";
    public const string Spanish = "es";
    public const string SimplifiedChinese = "zh-Hans";

    /// <summary>The languages offered, in the selector's order: code and the name in that language.</summary>
    public static readonly (string Code, string Name)[] Languages =
        [(English, "English"), (Ukrainian, "Українська"), (Russian, "Русский"), (French, "Français"), (Spanish, "Español"), (SimplifiedChinese, "简体中文")];

    public static string Language { get; private set; } = English;

    /// <summary>A known language code, else English.</summary>
    public static string Normalize(string? code) => code is Ukrainian or Russian or French or Spanish or SimplifiedChinese ? code : English;

    // ---------------------------------------------------------------- translation

    private sealed class Table
    {
        public readonly Dictionary<string, string> Exact = new(StringComparer.Ordinal);
        public readonly List<(Regex Pattern, string Target)> Patterns = [];
    }

    private static readonly Dictionary<string, Table> Tables = new();
    private static readonly ConcurrentDictionary<string, string> Cache = new();
    private static readonly Regex Placeholder = new(@"\{(n?)(\d)\}", RegexOptions.CultureInvariant);

    private static Table TableFor(string language)
    {
        lock (Tables)
        {
            if (Tables.TryGetValue(language, out var table)) return table;
            table = new Table();
            var data = language switch { Ukrainian => UkData, Russian => RuData, French => FrData, Spanish => EsData, SimplifiedChinese => ZhData, _ => "" };
            foreach (var raw in data.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
                if (at < 0) continue;
                Add(table, line[..at].Replace("\\n", "\n"), line[(at + 5)..].Replace("\\n", "\n"));
            }
            Tables[language] = table;
            return table;
        }
    }

    private static void Add(Table table, string english, string translated)
    {
        if (!Placeholder.IsMatch(english))
        {
            table.Exact[english] = translated;
            return;
        }
        var sb = new StringBuilder("^");
        var pos = 0;
        foreach (Match m in Placeholder.Matches(english))
        {
            sb.Append(Regex.Escape(english[pos..m.Index]));
            sb.Append(m.Groups[1].Length > 0 ? $"(?<g{m.Groups[2].Value}>\\d+)" : $"(?<g{m.Groups[2].Value}>.+?)");
            pos = m.Index + m.Length;
        }
        sb.Append(Regex.Escape(english[pos..])).Append('$');
        table.Patterns.Add((new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant), translated));
    }

    /// <summary>The text in the current language (the text itself when it has no translation, or in English).</summary>
    public static string T(string text) => T(text, Language);

    /// <summary>The text in <paramref name="language"/>.</summary>
    public static string T(string text, string language)
    {
        if (language == English || string.IsNullOrEmpty(text)) return text;
        if (Cache.Count > 4000) Cache.Clear();
        return Cache.GetOrAdd(language + "\u0001" + text, _ => Translate(TableFor(language), text));
    }

    private static string Translate(Table table, string s)
    {
        if (table.Exact.TryGetValue(s, out var exact)) return exact;

        // The same text with spaces around it.
        var trimmed = s.Trim();
        if (trimmed.Length > 0 && trimmed.Length != s.Length)
        {
            var inner = Translate(table, trimmed);
            if (inner != trimmed)
            {
                var start = s.Length - s.TrimStart().Length;
                return s[..start] + inner + s[(start + trimmed.Length)..];
            }
        }

        foreach (var (pattern, target) in table.Patterns)
        {
            var m = pattern.Match(s);
            if (!m.Success) continue;
            return Placeholder.Replace(target, p =>
            {
                var g = m.Groups["g" + p.Groups[2].Value];
                return g.Success ? Translate(table, g.Value) : p.Value;
            });
        }

        // A text of several lines: each line on its own.
        if (s.Contains('\n'))
        {
            var lines = s.Split('\n');
            var changed = false;
            for (var i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length == 0) continue;
                var t = Translate(table, lines[i]);
                if (t == lines[i]) continue;
                lines[i] = t;
                changed = true;
            }
            if (changed) return string.Join("\n", lines);
        }
        return s;
    }

    // ---------------------------------------------------------------- the screen

    private sealed class Slot { public string? Original; public string? Shown; }
    private sealed class Entry { public readonly Slot[] Slots = [new(), new(), new(), new(), new()]; }

    private static readonly ConditionalWeakTable<object, Entry> Entries = new();
    private static DispatcherTimer? _timer;

    /// <summary>Sets the language and updates every open window; a translation keeps a timer running for text
    /// that code sets later.</summary>
    public static void SetLanguage(string? language)
    {
        Language = Normalize(language);
        ApplyAll();
        if (Language != English)
        {
            if (_timer == null)
            {
                _timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(300) };
                _timer.Tick += (_, _) => ApplyAll();
            }
            _timer.Start();
        }
        else
        {
            _timer?.Stop();
        }
    }

    private static readonly List<WeakReference<Window>> Registered = [];

    /// <summary>Keeps <paramref name="window"/> translated (the main window registers itself; the app's window
    /// list covers the dialogs).</summary>
    public static void Register(Window window)
    {
        lock (Registered) Registered.Add(new WeakReference<Window>(window));
    }

    public static void ApplyAll()
    {
        var windows = new List<Window>();
        lock (Registered)
        {
            Registered.RemoveAll(r => !r.TryGetTarget(out _));
            foreach (var r in Registered)
                if (r.TryGetTarget(out var w)) windows.Add(w);
        }
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime life)
            windows.AddRange(life.Windows);
        foreach (var window in windows.Distinct())
            Apply(window);
    }

    /// <summary>Translates (or, in English, restores) the text under <paramref name="root"/>.</summary>
    public static void Apply(ILogical root)
    {
        try
        {
            Handle(root);
            foreach (var d in root.GetLogicalDescendants()) Handle(d);
        }
        catch { /* the interface must never break over a translation */ }
    }

    private static void Handle(ILogical d)
    {
        // Text set by code or a binding is set with SetCurrentValue, so a binding stays in place.
        if (d is TextBlock tb && tb.Inlines is not { Count: > 0 })
        {
            var t = Next(tb, 0, tb.Text);
            if (t != null) tb.SetCurrentValue(TextBlock.TextProperty, t);
        }
        else if (d is Run run)
        {
            var t = Next(run, 0, run.Text);
            if (t != null) run.SetCurrentValue(Run.TextProperty, t);
        }

        // Items of a drop-down are left alone: the language names stay in their own language.
        if (d is ContentControl cc && d is not ComboBoxItem && cc.Content is string content)
        {
            var t = Next(cc, 1, content);
            if (t != null) cc.SetCurrentValue(ContentControl.ContentProperty, t);
        }
        if (d is HeaderedContentControl hc && hc.Header is string header)
        {
            var t = Next(hc, 3, header);
            if (t != null) hc.SetCurrentValue(HeaderedContentControl.HeaderProperty, t);
        }
        if (d is Window w && !string.IsNullOrEmpty(w.Title))
        {
            var t = Next(w, 4, w.Title);
            if (t != null) w.SetCurrentValue(Window.TitleProperty, t);
        }
        if (d is TextBox box && box.Watermark is string mark)
        {
            var t = Next(box, 3, mark);
            if (t != null) box.SetCurrentValue(TextBox.WatermarkProperty, t);
        }
        if (d is Control c && ToolTip.GetTip(c) is string tip)
        {
            var t = Next(c, 2, tip);
            if (t != null) ToolTip.SetTip(c, t);
        }
    }

    /// <summary>The text to show for one property, or null when it already shows it. A property is remembered by
    /// its English original; text that code changed since the last pass is a new original.</summary>
    private static string? Next(object owner, int slot, string? current)
    {
        if (string.IsNullOrEmpty(current)) return null;
        if (!Entries.TryGetValue(owner, out var entry))
        {
            if (Language == English || T(current) == current) return null;
            entry = Entries.GetOrCreateValue(owner);
        }
        var s = entry.Slots[slot];
        if (s.Shown == null || current != s.Shown) s.Original = current;
        var target = T(s.Original!);
        s.Shown = target;
        return target == current ? null : target;
    }
}
