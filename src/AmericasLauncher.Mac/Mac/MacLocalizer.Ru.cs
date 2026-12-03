// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| Russian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string RuData = """
# ---- sidebar and window
- New Update available ||| - Доступно обновление
Github Page ||| Страница на GitHub
Home ||| Главная
Launch ||| Запуск
Save ||| Сохранения
Mods ||| Моды
Soon ||| Скоро
Coming soon: no Apple Silicon runner loads mods yet ||| Скоро: ни один раннер для Apple Silicon пока не загружает моды
Port Status ||| Статус порта
Runners ||| Раннеры
Settings ||| Настройки
Language ||| Язык
A new launcher update is available ||| Доступно обновление лаунчера
Questions & Requests?\nClick here ||| Вопросы и предложения?\nНажмите здесь
# ---- home
Welcome to Americas Launcher ||| Добро пожаловать в Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Установите раннер, выберите настройки и запустите свою копию игры. Лаунчер бесплатен и всегда останется бесплатным.
Quick Play ||| Быстрая игра
Change Settings, New Setup, Delete Setup ||| Изменить настройки, новая настройка, удалить настройку
Change Settings ||| Изменить настройки
New Setup ||| Новая настройка
Delete Setup ||| Удалить настройку
Set Up ||| Настроить
Check Update ||| Проверить обновления
Build ||| Собрать
▶  Play ||| ▶  Играть
Planned / Future Updates ||| Планируемые обновления
•  More Apple Silicon runners as they become playable on a Mac. ||| •  Больше раннеров для Apple Silicon, когда в них можно будет играть на Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Моды, как только раннер для Apple Silicon начнёт их загружать.
Release Notes ||| Примечания к выпуску
Setup saved. Press Check Update. ||| Настройка сохранена. Нажмите «Проверить обновления».
Checking... ||| Проверка...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| У этого Custom Runner ещё нет URL GitHub. Откройте шестерёнку > «Изменить настройки».
Up to date. ||| Актуально.
A new version is available. Press Update. ||| Доступна новая версия. Нажмите «Обновить».
Not installed yet. Press Update to download it, then Build. ||| Ещё не установлено. Нажмите «Обновить», чтобы скачать, затем «Собрать».
Could not check (offline or git missing). ||| Не удалось проверить (нет сети или не установлен git).
Could not check: {0} ||| Не удалось проверить: {0}
Runner: {0}. Check Update, Build, then Play. ||| Раннер: {0}. Проверить обновления, Собрать, затем Играть.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Настройте один раз: выберите раннер (рекомендуется MacBox GDK) и его настройки. Дальше только «Проверить обновление», «Собрать» и «Играть».
VIctory Halfwave is temporarily removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| VIctory Halfwave временно удалён: его репозиторий на GitHub закрыли. Настройте Быструю игру с другим раннером.
Update ||| Обновить
Save and finish setup ||| Сохранить и завершить настройку
Save and close ||| Сохранить и закрыть
# ---- launch
Before you launch ||| Перед запуском
Before the game starts: ||| Перед стартом игры:
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Внимание: BareMetalVI на Mac с 16 ГБ пока не помещает открытый мир в память. При загрузке мира GPU исчерпывает память, и macOS может перезагрузить весь Mac (kernel panic). Сначала сохраните работу в других программах.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • Первый запуск компилирует шейдеры игры и может занять несколько минут. Следующие запуски быстрее.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Вариант Xbox Series S / X работает не со всеми раннерами. Если видите чёрный экран или игра падает, попробуйте другую версию Xbox Series.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Советуем рекомендуемые настройки каждого раннера. Их и что они делают видно в Настройках.
Start the game now? ||| Запустить игру сейчас?
Launch options for this runner ||| Параметры запуска для этого раннера
Rename this Custom Runner ||| Переименовать этот свой раннер
Runner Status ||| Статус раннера
Please select a runner ||| Выберите раннер
Runner Settings ||| Настройки раннера
Upscaler: Game ||| Апскейлер: игры
↻  Update Source ||| ↻  Обновить исходники
Download or update the runner's source with git. Nothing is built or run. ||| Скачать или обновить исходный код раннера через git. Ничего не собирается и не запускается.
Install / Update ||| Установить / Обновить
▶  Launch Game ||| ▶  Запустить игру
■  Stop Game ||| ■  Остановить игру
⏱  Benchmark ||| ⏱  Бенчмарк
⚙  Build ||| ⚙  Собрать
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Запускает собственный бенчмарк раннера: игра сама проходит меню, персонаж стоит, измеряются 120 кадров в мире после 60 кадров прогрева, и игра закрывается. Около 7 минут на M1 Pro с 16 ГБ. Результаты сохраняются в Application Support/AmericasLauncher/bench.
Emulator version: - ||| Версия эмулятора: -
Emulator version: not installed ||| Версия эмулятора: не установлена
Emulator version: {0} ||| Версия эмулятора: {0}
Source: {0} · not built yet ||| Исходники: {0} · ещё не собрано
Source: {0} · built: {1} ||| Исходники: {0} · собрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Папка игры и exe-файл игры не выбраны. Выберите их в настройках.
Click 'Update Source', then 'Build' first. ||| Сначала нажмите «Обновить код», затем «Собрать».
Click 'Install / Update' first. ||| Сначала нажмите «Установить / обновить».
Send ||| Отправить
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Нажмите, чтобы переключать Xbox Series X, Xbox Series S и ВЫКЛ для этого раннера.
This runner has no console selection. ||| У этого раннера нет выбора консоли.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Нажмите, чтобы переключать апскейлер раннера: встроенный в игру, AMD FSR или выключен. MetalFX пока не предлагает ни один раннер для Mac.
This runner has no upscaler choice. ||| У этого раннера нет выбора апскейлера.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жёлтый: в репозитории есть новые исходники («Обновить исходники») или они скачаны, но ещё не собраны («Собрать»).
Yellow: Runner is installed, but an update is available. ||| Жёлтый: раннер установлен, но доступно обновление.
Black: Runner is not built yet. ||| Чёрный: раннер ещё не собран.
Black: Runner is not installed yet. ||| Чёрный: раннер ещё не установлен.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (VIctory-macOS and Custom Runners built from VIctory). ||| Эту страницу поддерживают только раннеры на основе VIctory (VIctory-macOS и свои раннеры, собранные из VIctory).
Save folder ||| Папка сохранений
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Находится автоматически в Wine-префиксе раннера: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. У каждого раннера свои сохранения. Изменить папку здесь нельзя.
Open save folder ||| Открыть папку сохранений
Refresh ||| Обновить
Runner: none installed yet. ||| Раннер: пока ни одного не установлено.
Runner: {0} ||| Раннер: {0}
Could not open the folder: {0} ||| Не удалось открыть папку: {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Папки сохранений пока нет. Установите раннер на основе VIctory и запустите игру один раз: папка создастся автоматически.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Папки сохранений пока нет. Поиграйте с этим раннером и сохранитесь один раз: папка создастся автоматически.
# ---- port status
Data:  ||| Данные: 
, else the  ||| , иначе 
 by @Sentaxic, else  |||  от @Sentaxic, иначе 
Loading... ||| Загрузка...
Overall progress · closest effort to playable ||| Общий прогресс · ближайший к играбельности проект
Top 3 avg: --% ||| Среднее топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Среднее топ-3: {0}% · Достигнуто: {1}
✓ Reached ||| ✓ Достигнуто
Pending ||| Ожидается
Story progress ||| Прогресс сюжета
Rendering ||| Рендеринг
Performance ||| Производительность
Stability ||| Стабильность
Mac runners ||| Раннеры для Mac
What changed ||| Что изменилось
Click any runner to open its GitHub repository in your browser. ||| Нажмите на любой раннер, чтобы открыть его репозиторий GitHub в браузере.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Репозиторий заблокирован (DMCA): установленная копия запускается, обновления не работают
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Раннеры могут исчезнуть с GitHub в любой момент (например, из-за DMCA-запросов), и многие уже исчезли. Раннер из списка может без предупреждения перестать скачиваться или обновляться; сохраните копию того, что у вас работает.
Open GitHub ↗ ||| Открыть GitHub ↗
Failed to load: {0} ||| Не удалось загрузить: {0}
Updated ||| Обновлено
Updated: {0} ||| Обновлено: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Настройте папку игры, путь к exe, хранилище и обновления лаунчера.
Check for Updates ||| Проверить обновления
Auto Update: OFF ||| Автообновление: ВЫКЛ
Auto Update: ON ||| Автообновление: ВКЛ
On: a new version is installed as soon as the launcher opens. ||| Включено: новая версия устанавливается сразу при открытии лаунчера.
Current version ||| Текущая версия
Current version: v{0} ||| Текущая версия: v{0}
Update Now ||| Обновить сейчас
Open Release ||| Открыть релиз
Checking for updates... ||| Проверка обновлений...
You are up to date (v{0}). ||| У вас актуальная версия (v{0}).
Update available: {0} (current: v{1}). ||| Доступно обновление: {0} (текущая: v{1}).
Could not check for updates: {0} ||| Не удалось проверить обновления: {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Найдено обновление {0}, но лаунчер запущен не из приложения, поэтому не может заменить себя.
Update {0} found, but its download is not ready yet. ||| Найдено обновление {0}, но файл для загрузки ещё не готов.
Updating to {0}... the launcher restarts by itself. ||| Обновление до {0}... лаунчер перезапустится сам.
Updating to {0}: {1} ||| Обновление до {0}: {1}
Update failed: {0} ||| Не удалось обновиться: {0}
Game Folder ||| Папка игры
Select Game Folder ||| Выбрать папку игры
Game Executable ||| Исполняемый файл игры
Select Game Exe ||| Выбрать exe игры
Custom Runners ||| Свои раннеры
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слота для ваших раннеров. Введите URL репозитория GitHub без «.git» в конце. Пример: https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Свой раннер 1
2. Custom Runner 2 ||| 2. Свой раннер 2
3. Custom Runner 3 ||| 3. Свой раннер 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки этого раннера отключены, пока не указан адрес GitHub.
Saved: {0} ||| Сохранено: {0}
Recommended Settings ||| Рекомендуемые настройки
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| Проект каждого раннера рекомендует настройки для запуска игры. Они применяются при каждом запуске. Ваши параметры запуска ниже имеют приоритет. На Apple Silicon используются общие рекомендации раннера.
Recommended settings: ON ||| Рекомендуемые настройки: ВКЛ
Recommended settings: OFF ||| Рекомендуемые настройки: ВЫКЛ
This runner has no recommended settings. ||| У этого раннера нет рекомендуемых настроек.
Launch Options ||| Параметры запуска
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Дополнительные настройки для каждого раннера. Применяются при каждом запуске. Сохраняются автоматически.
RUNNER ||| РАННЕР
EXTRA ARGUMENTS ||| ДОПОЛНИТЕЛЬНЫЕ АРГУМЕНТЫ
Added after the runner's own arguments, e.g. --console series-s ||| Добавляются после собственных аргументов раннера, например --console series-s
ENVIRONMENT VARIABLES ||| ПЕРЕМЕННЫЕ СРЕДЫ
Name ||| Имя
Value ||| Значение
Remove ||| Удалить
None yet. Add one, or paste a list of NAME=value lines. ||| Пока нет. Добавьте переменную или вставьте список строк вида NAME=value.
+ Add ||| + Добавить
Add a variable ||| Добавить переменную
Paste list ||| Вставить список
Add NAME=value lines from the clipboard ||| Добавить строки NAME=value из буфера обмена
Copy list ||| Копировать список
Copy these variables as NAME=value lines ||| Скопировать эти переменные как строки NAME=value
Remove all ||| Удалить все
Remove every variable for this runner ||| Удалить все переменные этого раннера
Storage & Cache ||| Хранилище и кэш
Cool Start (Reset) ||| Cool Start (сброс)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Удалить все раннеры, кэш и локальные файлы Americas Launcher, чтобы начать с чистого листа
Clear All Caches ||| Очистить все кэши
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Удалить кэш шейдеров и конвейеров всех раннеров. Раннеры, лифт игры и сохранения остаются
There are no caches to clear. ||| Кэшей для очистки нет.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| Удалить {0} кэшей?\n\n{1}\n\nСначала закройте игру. Раннеры, лифт игры и сохранения остаются. При следующем запуске шейдеры будут компилироваться заново, поэтому какое-то время игра будет работать медленно.
Cleared {0} of caches. Could not delete:\n{1} ||| Очищено {0} кэшей. Не удалось удалить:\n{1}
Cleared {0} of caches. ||| Очищено {0} кэшей.
Refresh Sizes ||| Обновить размеры
Custom Directories ||| Пользовательские папки
Runners Folder ||| Папка раннеров
Browse... ||| Обзор...
Reset ||| Сбросить
Pipeline Cache ||| Кэш конвейеров
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| Папка с amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| .dmg Game Porting Toolkit от Apple, нужен для первой настройки раннера для Mac
Pipeline / Shader Cache ||| Кэш конвейеров / шейдеров
Delete Cache ||| Удалить кэш
Installed Runners ||| Установленные раннеры
Delete ||| Удалить
Review Before Build: OFF ||| Проверка перед сборкой: ВЫКЛ
Review Before Build: ON ||| Проверка перед сборкой: ВКЛ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Разделяет «Установить / Обновить» на «Обновить исходники» (скачивает раннер через git, ничего не собирает и не запускает) и «Собрать» (собирает скачанные исходники без обновления), чтобы новый код раннера можно было проверить до сборки.
# ---- dialogs
No ||| Нет
OK ||| OK
Yes ||| Да
""";
}
