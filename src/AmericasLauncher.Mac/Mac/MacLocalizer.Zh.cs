// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Mac;

// English text ||| Simplified Chinese text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string ZhData = """
# ---- sidebar and window
Github Page ||| GitHub 页面
Home ||| 主页
Launch ||| 启动
Save ||| 存档
Mods ||| 模组
Soon ||| 即将推出
Port Status ||| 移植进度
Runners ||| 运行器
Settings ||| 设置
Language ||| 语言
A new launcher update is available ||| 启动器有新版本可用
Questions & Requests?\nClick here ||| 有问题或建议？\n点击这里
# ---- home
Welcome to Americas Launcher ||| 欢迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安装一个运行器，选择你的设置，然后启动你自己的游戏副本。本启动器永久免费。
Quick Play ||| 快速开始
Change Settings, New Setup, Delete Setup ||| 更改设置、新建配置、删除配置
Change Settings ||| 更改设置
New Setup ||| 新建配置
Delete Setup ||| 删除配置
Set Up ||| 开始配置
Check Update ||| 检查更新
Build ||| 构建
▶  Play ||| ▶  开始游戏
Planned / Future Updates ||| 计划 / 未来更新
•  More Apple Silicon runners as they become playable on a Mac. ||| •  随着更多运行器可在 Apple 芯片 Mac 上运行，将陆续加入。
Release Notes ||| 更新日志
Setup saved. Press Check Update. ||| 配置已保存。请按检查更新。
Checking... ||| 正在检查...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自定义运行器还没有 GitHub 网址。请使用齿轮 > 更改设置。
Up to date. ||| 已是最新。
A new version is available. Press Update. ||| 有新版本可用，请点击「更新」。
Not installed yet. Press Update to download it, then Build. ||| 尚未安装。请按更新下载，然后构建。
Could not check (offline or git missing). ||| 无法检查（离线或缺少 git）。
Could not check: {0} ||| 无法检查：{0}
Runner: {0}. Check Update, Build, then Play. ||| 运行器：{0}。请依次检查更新、构建，然后开始游戏。
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：选择运行器（推荐 MacBox GDK）并调整设置。此后只需检查更新、构建并开始游戏。
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| 此运行器的 GitHub 仓库已下架，因此已将其移除。请选择其他运行器来配置快速游玩。
Update ||| 更新
Save and finish setup ||| 保存并完成配置
Save and close ||| 保存并关闭
# ---- launch
Before you launch ||| 启动之前
Before the game starts: ||| 游戏开始前：
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • 警告：BareMetalVI 目前无法在配备 16 GB 内存的 Mac 上容纳整个开放世界。加载世界时 GPU 内存会耗尽，macOS 可能因内核崩溃而重启。请先保存其他应用中的工作。
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • 首次启动需要编译游戏着色器，可能耗时数分钟。之后启动会更快。
• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, untested: it may crash, show a black screen or run very slowly. ||| • 警告：此运行器面向配备 Apple M3 或更新芯片且拥有至少 24 GB 内存的 Mac。仍可尝试在本机启动，但未经测试，可能崩溃、黑屏或运行缓慢。
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • 建议使用各运行器的推荐设置。可在「设置」中查看具体选项及其作用。
Start the game now? ||| 现在启动游戏？
Launch options for this runner ||| 此运行器的启动选项
Rename this Custom Runner ||| 重命名此自定义运行器
Runner Status ||| 运行器状态
Please select a runner ||| 请选择运行器
Runner Settings ||| 运行器设置
Upscaler: Game ||| 超分辨率：游戏内置
↻  Update Source ||| ↻  更新源码
Download or update the runner's source with git. Nothing is built or run. ||| 使用 git 下载或更新运行器的源码。不会构建或运行任何内容。
Install / Update ||| 安装 / 更新
▶  Launch Game ||| ▶  启动游戏
■  Stop Game ||| ■  停止游戏
⏱  Benchmark ||| ⏱  基准测试
⚙  Build ||| ⚙  构建
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| 运行此运行器自带的基准测试：游戏会自动通过菜单，在场景中保持静止，预热 60 帧后测量 120 帧，再退出。在配备 16 GB 内存的 M1 Pro 上约需 7 分钟。结果保存在 Application Support/AmericasLauncher/bench。
Emulator version: - ||| 模拟器版本：-
Emulator version: not installed ||| 模拟器版本：未安装
Emulator version: {0} ||| 模拟器版本：{0}
Source: {0} · not built yet ||| 源码：{0} · 尚未构建
Source: {0} · built: {1} ||| 源码：{0} · 已构建：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 尚未选择游戏文件夹和游戏可执行文件。请在设置中选择。
Click 'Update Source', then 'Build' first. ||| 请先点击「更新源码」，再点击「构建」。
Click 'Install / Update' first. ||| 请先点击「安装 / 更新」。
Send ||| 发送
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 点击可在此运行器的 Xbox Series X、Xbox Series S 和关闭之间循环切换。
This runner has no console selection. ||| 此运行器没有控制台选项。
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| 点击可循环切换此运行器支持的超分辨率模式：游戏内置、AMD FSR 或关闭。目前没有 Mac 运行器提供 MetalFX。
This runner has no upscaler choice. ||| 此运行器无法选择超分辨率模式。
Memory: auto ({0}) ||| 内存：自动（{0}）
Memory: {0} ||| 内存：{0}
Ray tracing: ON ||| 光线追踪：开启
Ray tracing: OFF ||| 光线追踪：关闭
Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start. ||| 点击可开启或关闭此运行器的游戏光线追踪。关闭后将停止构建光线追踪结构，运行更快、内存占用更低，同时取消光追阴影和反射。设置在下次启动时生效。
Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size also sets the Xbox profile its project pairs with it. ||| 点击可在此运行器的推荐内存配置之间切换：自动（根据本机内存）或指定 Mac 内存容量。较低的配置会限制纹理和窗口大小，降低游戏内存占用。指定容量时也会设为该项目为此容量搭配的 Xbox 配置。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黄色：上游有新源码（更新源码），或已下载但尚未构建（构建）。
Yellow: Runner is installed, but an update is available. ||| 黄色：运行器已安装，但有可用更新。
Green: Runner is installed and up to date. ||| 绿色：运行器已安装且为最新版本。
Red: Runner repository was deleted or is no longer working. ||| 红色：运行器的仓库已被删除或不再可用。
Up to date ||| 已是最新版本
New update available ||| 有新的更新可用
Could not check for updates ||| 无法检查更新
Lighting: {0} ||| 光照：{0}
Black: Runner is not built yet. ||| 黑色：运行器尚未构建。
Black: Runner is not installed yet. ||| 黑色：运行器尚未安装。
{0} — Apple Silicon ||| {0} — Apple 芯片
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| 只有基于 VIctory 的运行器支持此页面（即从 VIctory 构建的自定义运行器）。
Save folder ||| 存档文件夹
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| 自动从运行器的 Wine 前缀中查找：drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves。每个运行器分别保存自己的存档。此处无法更改该文件夹。
Open save folder ||| 打开存档文件夹
Refresh ||| 刷新
Runner: none installed yet. ||| 运行器：尚未安装。
Runner: {0} ||| 运行器：{0}
Could not open the folder: {0} ||| 无法打开文件夹：{0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| 存档文件夹尚未创建。安装基于 VIctory 的运行器并启动一次游戏，系统会自动创建该文件夹。
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| 存档文件夹尚未创建。使用此运行器启动游戏并保存一次，系统会自动创建该文件夹。
# ---- port status
Data:  ||| 数据：
, else  |||, sinon
Loading... ||| 正在加载...
MW-Score v2.0 · Apple Silicon index ||| MW-Score v2.0 · Apple Silicon 指数
Top 3 avg: -- ||| 前 3 平均：--
Top 3 avg: {0} · Reached: {1} ||| 前 3 平均：{0} · 已达成：{1}
✓ Reached ||| ✓ 已达到
Pending ||| 待完成
Story progress ||| 剧情进度
Rendering ||| 渲染
Performance ||| 性能
Stability ||| 稳定性
Mac runners ||| Mac 运行器
What changed ||| 更新内容
Click any runner to open its GitHub repository in your browser. ||| 点击任意运行器，在浏览器中打开其 GitHub 仓库。
Repository blocked (DMCA): installed copies still launch, updates fail ||| 仓库因 DMCA 被封锁：已安装的副本仍可启动，但无法更新
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| GitHub 上的运行器仓库随时可能下架，例如因 DMCA 请求，且已有多个仓库下架。此处列出的运行器可能突然无法下载或更新，请保留可用版本的副本。
Open GitHub ↗ ||| 打开 GitHub ↗
Failed to load: {0} ||| 加载失败：{0}
Updated ||| 已更新
Updated: {0} ||| 已更新：{0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| 配置游戏目录、可执行文件路径、存储和启动器更新。
Check for Updates ||| 检查更新
Auto Update: OFF ||| 自动更新：关闭
Auto Update: ON ||| 自动更新：开启
On: a new version is installed as soon as the launcher opens. ||| 开启后，启动器一打开就会安装新版本。
Current version ||| 当前版本
Current version: v{0} ||| 当前版本：v{0}
Update Now ||| 立即更新
Open Release ||| 打开发布
Checking for updates... ||| 正在检查更新...
You are up to date (v{0}). ||| 已是最新（v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（当前：v{1}）。
Could not check for updates: {0} ||| 无法检查更新：{0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| 发现更新 {0}，但启动器当前未从其应用程序包运行，因此无法替换自身。
Update {0} found, but its download is not ready yet. ||| 发现更新 {0}，但其下载尚未准备好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 启动器会自动重启。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Update failed: {0} ||| 更新失败：{0}
Game Folder ||| 游戏文件夹
Select Game Folder ||| 选择游戏文件夹
Game Executable ||| 游戏可执行文件
Select Game Exe ||| 选择游戏可执行文件
Custom Runners ||| 自定义运行器
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 可添加三个自定义运行器。请输入末尾不带 .git 的 GitHub 仓库网址。例如：https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. 自定义运行器 1
2. Custom Runner 2 ||| 2. 自定义运行器 2
3. Custom Runner 3 ||| 3. 自定义运行器 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| 已清除。在设置 GitHub 网址之前，此自定义运行器的按钮处于禁用状态。
Saved: {0} ||| 已保存：{0}
Recommended Settings ||| 推荐设置
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| 各运行器项目都有自己的游戏运行建议。每次启动时会应用推荐设置，下方的自定义启动选项优先。在 Apple 芯片 Mac 上，会采用该运行器的通用推荐设置。
Recommended settings: ON ||| 推荐设置：开启
Recommended settings: OFF ||| 推荐设置：关闭
Game Settings (F10 menu) ||| 游戏设置（F10 菜单）
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. Hover over an option for what it does. ||| 这些选项与运行器的游戏内设置菜单相同（按 F10，Mac 键盘按 fn+F10）。此处的选项会保存到菜单使用的同一个 settings.ini 文件，并在启动时生效。通过游戏内菜单做的更改也会在下次打开此处时显示。「默认」沿用运行器自身的设置。将指针移到选项上可查看用途。
This runner has no settings menu. ||| 此运行器没有设置菜单。
Resolution ||| 分辨率
Frame-rate cap ||| 帧率上限
Upscaler mode ||| 超分辨率模式
Upscaler (MetalFX) ||| 超分辨率（MetalFX）
Frame generation ||| 帧生成
FG motion clean-up ||| 帧生成动态画面修正
Window scaling ||| 窗口缩放
Frame-rate counter ||| 帧率计数器
What it does: ||| 功能
When to turn it on: ||| 适用场景
Variables passed while it is on: ||| 开启时传入的变量
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| 直接使用游戏内存创建渲染目标，沿用主机上的做法，省去为渲染目标单独分配内存的开销。
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| 默认从 GPU 内存中省去大型采样纹理最精细的 3 个层级，最多可省去 4 级。每省去一级，约可节省该纹理当前占用的四分之三，但近处纹理会更模糊。
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| MACBOX_TEXTURE_DROP_TOP_MIP 生效所需的最短纹理边长，单位为像素。未设置此阈值时默认为 1024。
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| 按实际大小为私有纹理分配内存，暂存堆限制为 64 MB，避免大量空闲内存被分配在共享堆中。
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| 游戏由分散的 64 KB 内存块构建的渲染目标也会直接使用游戏内存，并按线性布局排列。
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| 合并游戏内存中相邻的 64 KB 内存块，让更多渲染目标可直接使用游戏内存，约可节省 220 MB。如果游戏反复在同一处崩溃，请将此项设为 0。
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| 用于计算的深度缓冲区副本也直接使用游戏内存，约可节省 77 MB。
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| 游戏用于流式加载纹理和几何数据的内存预算，单位为 MB（主机为 3977 MB）。调低可节省内存，但墙壁和场景细节可能延迟出现或无法加载。低于约 1600 MB 时，世界将无法加载。
The size the game renders its frame at. ||| 游戏渲染画面的分辨率。
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| 保留最多 32 MB 暂未使用的纹理以供复用，30 帧后释放。
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| 游戏的着色器容器留在磁盘上，按需加载，避免运行器自身的内存占用持续增长。
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| 着色器会标记读取的纹理，以便在首次使用时创建尚未初始化的纹理。关闭此项可能导致白屏或过场动画停止播放。
Shaders mark the memory pages they write, so their results go back to the game. ||| 着色器会标记写入的内存页，以便将结果写回游戏。
This runner has no recommended settings. ||| 此运行器没有推荐设置。
Launch Options ||| 启动选项
Extra settings for each runner. Used every time it starts. Saved automatically. ||| 各运行器的附加设置。每次启动时应用，并自动保存。
RUNNER ||| 运行器
EXTRA ARGUMENTS ||| 额外参数
Added after the runner's own arguments, e.g. --console series-s ||| 添加在运行器自身参数之后，例如 --console series-s
ENVIRONMENT VARIABLES ||| 环境变量
Name ||| 名称
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 还没有。添加一个，或粘贴多行 NAME=value 列表。
+ Add ||| + 添加
Add a variable ||| 添加变量
Paste list ||| 粘贴列表
Add NAME=value lines from the clipboard ||| 从剪贴板添加 NAME=value 行
Copy list ||| 复制列表
Copy these variables as NAME=value lines ||| 将这些变量复制为 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此运行器的所有变量
Storage & Cache ||| 存储与缓存
Cool Start (Reset) ||| 酷启（重置）
Delete all runners, cache, and Americas Launcher local files to start fresh ||| 删除所有运行器、缓存和 Americas Launcher 本地文件，以重新开始配置
Clear All Caches ||| 清除所有缓存
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| 删除所有运行器的着色器和管线缓存。运行器、提取的游戏文件和存档会保留
There are no caches to clear. ||| 没有可清除的缓存。
{0} folders, see Clear All Caches ||| {0} 个文件夹，详见「清除所有缓存」
Cache ||| 缓存
Clear cache ||| 清除缓存
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| 要删除 {0} 缓存吗？\n\n{1}\n\n请先关闭游戏。运行器、提取的游戏文件和存档会保留。下次启动时会重新编译着色器，速度会暂时变慢。
Cleared {0} of caches. Could not delete:\n{1} ||| 已清除 {0} 缓存。以下内容无法删除：\n{1}
Cleared {0} of caches. ||| 已清除 {0} 缓存。
Refresh Sizes ||| 刷新大小
Custom Directories ||| 自定义目录
Runners Folder ||| 运行器文件夹
Browse... ||| 浏览...
Reset ||| 重置
Pipeline Cache ||| 管线缓存
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| 包含 amd_fidelityfx_upscaler_dx12.dll 的文件夹（AMD FidelityFX SDK 中的 Kits/FidelityFX/signedbin）
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| 首次配置 Mac 运行器所需的 Apple Game Porting Toolkit .dmg 磁盘映像
Pipeline / Shader Cache ||| 管线 / 着色器缓存
Delete Cache ||| 删除缓存
Installed Runners ||| 已安装的运行器
Delete ||| 删除
Review Before Build: OFF ||| 构建前审查：关闭
Review Before Build: ON ||| 构建前审查：开启
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 将安装 / 更新拆分为“更新源码”（用 git 下载运行器，不构建也不运行）和“构建”（构建已下载的源码，不更新），以便在构建前检查运行器的新代码。
# ---- dialogs
No ||| 否
OK ||| 确定
Yes ||| 是
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| 有可用更新
Folders ||| 文件夹
New ||| 新建
Buy me a coffee ||| 请我喝杯咖啡
Quit ||| 退出
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| 各运行器的下载和构建文件夹。「添加本地文件夹」可使用现有的 Git 工作目录。「移动文件夹」可将运行器移至其他位置，例如另一块磁盘。路径含有空格会导致 Wine 构建失败。
Folder: {0} ||| 文件夹：{0}
Folder not found ||| 找不到文件夹
Local folder (linked from the runners folder) ||| 本地文件夹（通过运行器文件夹中的链接访问）
Not installed ||| 未安装
Downloaded, not built ||| 已下载，未构建
Build: {0} ||| 构建：{0}
Add local folder ||| 添加本地文件夹
Move folder ||| 移动文件夹
Open folder ||| 打开文件夹
A folder is being moved. ||| 正在移动文件夹。
Wait until the install or update ends. ||| 请等待安装或更新完成。
Stop the game first. ||| 请先关闭游戏。
Choose the folder with {0} ||| 选择包含 {0} 的文件夹
Choose where to move {0} ||| 选择 {0} 的移动目标位置
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| 路径中含有空格，会导致 Wine 构建失败。请选择名称不含空格的文件夹，或重命名相关文件夹。
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| 此文件夹不是 Git 工作副本，无法检查更新。仍要使用吗？
The runner's current folder is kept, renamed to {0}. Continue? ||| 运行器当前的文件夹将保留，并重命名为 {0}。要继续吗？
Could not use the folder: {0} ||| 无法使用此文件夹：{0}
{0} already exists. Remove it or pick another folder. ||| {0} 已存在。请移除它或选择其他文件夹。
Could not move the folder: {0} ||| 无法移动此文件夹：{0}
Launcher Language ||| 启动器语言
Show Pre-launch Tips: ON ||| 显示启动前提示：开启
Show Pre-launch Tips: OFF ||| 显示启动前提示：关闭
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| 在游戏启动前显示提示。关闭后可跳过该对话框，随时可在此重新开启。
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| 为渲染目标分配独立内存，避免覆盖游戏内存（额外占用约 1 GB）。
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| 避免将渲染目标放到游戏内存的零散区域。测试中，这样做曾覆盖游戏自身的数据。
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| 避免拼接游戏内存块来存放渲染目标。测试中，这样做导致游戏读到无效数据并崩溃。
The compute copies of depth buffers get memory of their own. ||| 为计算着色器使用的深度缓冲区副本分配独立内存。
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| 游戏暂时未访问的 GPU 内存保留在原位，与测试时的行为一致。
Picture ||| 画面
Ray tracing and shadows ||| 光线追踪与阴影
Lighting and effects ||| 光照与特效
Textures and detail ||| 纹理与细节
Water and volumetrics ||| 水体与体积效果
Controls ||| 控制方式
Output ||| 输出
Upscaling ||| 超分辨率
Frames ||| 帧
Keyboard, mouse and trackpad ||| 键盘、鼠标与触控板
Untested: the title reads these, their effect on a Mac is not known yet ||| 未经测试：游戏会读取这些选项，但它们在 Mac 上的效果尚不明确
Takes effect at once ||| 立即生效
Takes effect at the next start ||| 下次启动时生效
Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings) ||| 分辨率和帧率的启动变量保存在此运行器的启动选项中，优先于推荐设置
Graphics preset ||| 画质预设
Skip probe resolve ||| 跳过光照探针解析
How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30. ||| 控制运行层向游戏提交帧的频率。使用 cap 或更低的画质预设时，游戏本身也会限制在 30 帧。
The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %. ||| MetalFX 放大前的游戏渲染分辨率。quality 沿用游戏设置（宽高各为输出的三分之二），balanced 为 58%。
The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side. ||| MetalFX 放大前，3D 渲染画面的宽和高分别占输出的比例。quality 为 0.67，balanced 为 0.58，performance 为 0.5，ultra performance 为 0.33。
cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults. ||| cap 将帧率限制为 30 FPS 并关闭动态模糊。shadows 在此基础上降低阴影分辨率。low 进一步降低光照、反射、水面和细节质量。ultralow 继续缩短草地和细节的可见距离。inspect 仅将游戏默认设置写入日志。
1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed. ||| 设为 1 会跳过一道环境光照处理（屏幕空间探针的时域解析），以提升性能。
File: {0} ||| 文件：{0}
Not saved: {0} ||| 未保存：{0}
Start the game once with this runner: it writes the file with every option. It will be at: {0} ||| 使用此运行器启动一次游戏，即可生成包含所有选项的文件。文件位置为 {0}
Render scale (title's) ||| 渲染缩放（游戏自身）
Temporal anti-aliasing ||| 时间抗锯齿
Motion blur ||| 运动模糊
Motion blur limit ||| 运动模糊上限
Motion blur scale ||| 运动模糊缩放
Gamma ||| 伽马
Sync interval ||| 同步间隔
Desired frame rate ||| 期望帧率
Sun shadow quality ||| 太阳阴影质量
Global illumination quality ||| 全局光照质量
Graphics quality preset ||| 画质预设
Lighting quality ||| 光照质量
Local shadow quality ||| 局部阴影质量
Mirror quality ||| 镜面质量
Particle quality ||| 粒子质量
Reflection quality ||| 反射质量
Subsurface scattering ||| 次表面散射
Tessellation ||| 曲面细分
Texture quality ||| 纹理质量
Volumetrics quality ||| 体积效果质量
Water quality ||| 水面质量
Light through thin surfaces ||| 透过薄表面的光
Ray-tracing structure quality ||| 光线追踪结构质量
Damage models ||| 损伤模型
Decal quality ||| 贴花质量
Decoration texture shift ||| 装饰纹理偏移
Deep surface quality ||| 深层表面质量
Sun screen-space shadows ||| 太阳屏幕空间阴影
Fur display quality ||| 毛发显示质量
Grass detail distance ||| 草地细节距离
Hair memory budget ||| 头发内存预算
Hair simulation quality ||| 头发模拟质量
Object detail distance ||| 物体细节距离
Texture distance, all ||| 纹理距离（全部）
Texture distance, high mat ||| 纹理距离（高细节材质）
Texture distance, medium mat ||| 纹理距离（中细节材质）
Texture distance, low mat ||| 纹理距离（低细节材质）
Texture distance, buildings ||| 纹理距离（建筑）
Texture distance, objects ||| 纹理距离（物体）
Texture distance, HD models ||| 纹理距离（HD 模型）
Texture distance, lone HD ||| 纹理距离（孤立 HD）
Texture distance, distant ||| 纹理距离（远处）
Texture distance, far 1 ||| 纹理距离（远 1）
Texture distance, far 2 ||| 纹理距离（远 2）
Texture distance, far 3 ||| 纹理距离（远 3）
Texture distance, far 4 ||| 纹理距离（远 4）
Small object cull size ||| 小物体剔除大小
Texture upgrades a frame ||| 每帧纹理升级数
Texture streaming quality ||| 纹理流送质量
Lens flare resolution shift ||| 镜头光晕分辨率偏移
People texture limit ||| 人物纹理上限
People props texture limit ||| 人物道具纹理上限
Parallax occlusion quality ||| 视差遮蔽质量
Ray-traced sun shadows ||| 光线追踪太阳阴影
Ray-traced local shadows ||| 光线追踪局部阴影
Ray-traced distant lights ||| 光线追踪远处光源
Ray-traced moving shadows ||| 光线追踪移动阴影
See-through shadow quality ||| 透视表面阴影质量
Tinted see-through shadows ||| 有色透视表面阴影
Grass shadows ||| 草地阴影
Long shadows ||| 长阴影
Particle shadows ||| 粒子阴影
Soft shadows ||| 柔和阴影
Sharpening strength (adv.) ||| 锐化强度（高级）
Screen-space samples ||| 屏幕空间采样
Transfer queues ||| 传输队列
Tree quality ||| 树木质量
Tree tessellation ||| 树木曲面细分
Imposter quality ||| 替身模型质量
Vehicle detail bias ||| 载具细节偏差
Vehicle texture limit ||| 载具纹理上限
High-detail vehicles ||| 高细节载具
Volumetric lighting quality ||| 体积光照质量
Volumetric full resolution ||| 全分辨率体积效果
Water lighting quality ||| 水面光照质量
Water reflection width ||| 水面反射宽度
Water reflection height ||| 水面反射高度
Water screen-space reflection ||| 水面屏幕空间反射
Water simulation quality ||| 水面模拟质量
Water wave simulation ||| 水波模拟
Water tessellation ||| 水面曲面细分
Weapon texture limit ||| 武器纹理上限
Height-map shadow quality ||| 高度图阴影质量
Map multisampling ||| 地图多重采样
Variable-rate shading ||| 可变速率着色
Time-of-day quality ||| 昼夜效果质量
Texture level bias ||| 纹理级别偏移
1. Get the runner ||| 1. 获取运行器
2. Play ||| 2. 开始游戏
3. Game settings ||| 3. 游戏设置
Show in Finder ||| 在访达中显示
Launch options ||| 启动选项
F10 (fn+F10 on a Mac keyboard) shows the settings menu over the game: resolution, upscaler, frame generation and more, kept for the next launch. ||| 按 F10（Mac 键盘上按 fn+F10）可在游戏内打开设置菜单，调整分辨率、超分辨率、帧生成等选项。设置会保留到下次启动。
First launch only: the runner translates the game's shaders, which can take several minutes, and the first minutes in the world are slower. ||| 首次启动时，运行器需要转译游戏的着色器，可能耗时数分钟。进入游戏后的前几分钟运行也会较慢。
# ---- v3.0.0 interface
General ||| 常规
Play ||| 开始游戏
Library ||| 库
More ||| 更多
Collapse menu ||| 收起菜单
Expand menu ||| 展开菜单
Hide runner pages ||| 隐藏运行器页面
Show runner pages ||| 显示运行器页面
Current ||| 当前版本
What changed in each version of the launcher for macOS, newest first. ||| macOS 启动器各版本的更新内容，按从新到旧排列。
The save folder of each runner, found in its Wine prefix. Each runner keeps its own saves. ||| 每个运行器的存档文件夹位于各自的 Wine 前缀中。各运行器的存档独立保存。
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox or winmac, by runner). Each runner keeps its own saves. The folder cannot be changed here. ||| 自动在运行器的 Wine 前缀中查找：drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves（<runner> 对应 victory、macbox 或 winmac）。各运行器的存档独立保存。此处无法更改该文件夹。
Game settings ||| 游戏设置
Recommended Runners for now ||| 目前推荐的运行器
16 or 18 GB ||| 16 或 18 GB
24 GB or more ||| 24 GB 或以上
Palmera (experimental) ||| Palmera（实验性）
More Apple Silicon runners as they become playable on a Mac. ||| 随着更多 Apple 芯片运行器能够在 Mac 上运行游戏，将陆续添加支持。
A notarized app, so macOS opens it without asking. ||| 通过 Apple 公证，让 macOS 打开应用时无需确认。
Leaderboard ||| 排行榜
Milestone ||| 里程碑
Best FPS ||| 最高帧率
MW-Score ||| MW-Score
Launcher ||| 启动器
Game ||| 游戏
Launcher updates ||| 启动器更新
Logs and release notes stay in English. ||| 日志和发行说明保留英文。
Review Before Build ||| 构建前检查
Pre-launch Tips ||| 启动前提示
Questions & Requests? ||| 有问题与建议？
Quit Americas Launcher? ||| 退出 Americas Launcher？
Choose the Game Folder in Settings and the game's own picture shows here. ||| 在设置中选择游戏文件夹后，此处会显示游戏自带的图片。
xbs_splash.png was not found in the Game Folder. ||| 游戏文件夹中找不到 xbs_splash.png。
Open GitHub ||| 打开 GitHub
# ---- uninstall
Uninstall ||| 卸载
Removes this runner's source and build from the launcher's folder. Your saves, data and settings stay. A copy you added yourself is never touched. ||| 从启动器文件夹中移除该运行器的源代码和构建产物。存档、数据、设置及你自行添加的副本均会保留。
Remove {0} from the launcher's folder?\nYour saves, data and settings stay. ||| 要从启动器文件夹中移除 {0} 吗？\n你的存档、数据和设置会保留。
{0} was uninstalled. Your saves and settings were kept. ||| 已卸载 {0}。你的存档和设置已保留。
The console the game sees. Series S runs fastest; Series X is more demanding (more CPU and memory). Takes effect at the next start. ||| 游戏识别到的主机型号。Series S 运行最快，Series X 需要更多 CPU 资源和内存。下次启动时生效。
# ---- welcome
Choose the game folder ||| 选择游戏文件夹
Recommended ||| 推荐
Set up this runner ||| 设置此运行器
Skip ||| 跳过
Three quick steps. Every one can be skipped, and everything can be changed later in Settings. ||| 只需三个步骤，每一步都可跳过，之后可在设置中更改。
Your language ||| 界面语言
Where the game is ||| 游戏位置
The runner for Quick Play (MacBox GDK is recommended) ||| 快速游玩使用的运行器（推荐 MacBox GDK）
No game folder chosen yet. ||| 尚未选择游戏文件夹。
Game folder: {0} ||| 游戏文件夹：{0}
# ---- game settings pop-up and larp tabs
Game Settings ||| 游戏设置
Close ||| 关闭
Display ||| 显示
HUD and stats ||| HUD 与统计数据
Memory ||| 显存
Quality ||| 质量
Shadows ||| 阴影
Textures ||| 纹理
Upscaler ||| 超分辨率
Detail ||| 细节
Latency ||| 延迟
HDR10 ||| HDR10
Menu ||| 菜单
Other ||| 其他
Mouse ||| 鼠标
Camera ||| 镜头
Vehicle ||| 载具
Controller ||| 手柄
On-screen indicators ||| 屏幕指示器
Performance panels ||| 性能面板
Small panel ||| 小型面板
Memory budgets ||| 内存预算
Pipeline cache ||| 管线缓存
# ---- 3.4.0: game screen, play time, Save backups and library, Settings categories
Now playing ||| 正在游玩
Back to launcher ||| 返回启动器
Stop game ||| 停止游戏
Stopping… ||| 正在停止…
This session ||| 本次会话
Total play time ||| 总游玩时长
Started ||| 开始时间
Last save backup ||| 上次备份存档
Shortcuts ||| 快捷操作
Back up saves ||| 备份存档
Saves folder ||| 存档文件夹
Runner folder ||| 运行器文件夹
Game folder ||| 游戏文件夹
Copy or save log ||| 复制或保存日志
Session details ||| 会话详情
Live log ||| 实时日志
Type here to answer a question from the runner, then press Return. ||| 在此输入对运行器提示的回复，然后按 Return 键提交。
Open game screen ||| 打开游戏画面
Play is locked until this game is closed. ||| 请先关闭当前游戏，才能再次启动游戏。
Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts. ||| 提示：WinMac 在游戏内有自己的菜单（F10）。在此更改的设置会在下次启动游戏时生效。
Version ||| 版本
Console ||| 控制台
None yet ||| 暂无
The game is not waiting for any input. ||| 游戏当前无需输入。
That folder does not exist yet. ||| 该文件夹尚未创建。
Stop the running game before starting another one. ||| 请先关闭正在运行的游戏，再启动其他游戏。
Log copied and saved to {0} ||| 已复制日志并保存到 {0}
Could not save the log: {0} ||| 无法保存日志：{0}
Play time ||| 游戏时长
Nothing played yet. The time each runner runs shows here. ||| 暂无游玩记录。各运行器的运行时长将显示在此处。
In all: {0} ||| 总计：{0}
Running now ||| 正在运行
Last played {0} ||| 上次游玩 {0}
{n0} h {n1} min ||| {n0} 小时 {n1} 分钟
{n0} h ||| {n0} 小时
{n0} min ||| {n0} 分钟
less than a minute ||| 不到一分钟
Back up your progress, install saves and open the save folders. ||| 备份游戏进度、安装存档或打开存档文件夹。
Backups ||| 备份
Search saves ||| 搜索存档
Selected save ||| 选中的存档
Pick a save from the list ||| 从列表中选择一个存档
Install ||| 安装
Export ||| 导出
Import ||| 导入
Keep a runner's saves on this Mac as a save in this list ||| 将此 Mac 上某个运行器的存档保存到此列表
Add a saves folder from anywhere (a backup, another Mac or PC) to this list ||| 将任意位置的存档文件夹添加到此列表，例如备份或其他 Mac 或 PC 上的存档
Only saves made on this Mac can be deleted ||| 只能删除在此 Mac 上创建的存档
Saves from the saves folder of the launcher's GitHub repository, and the ones made on this Mac. Install puts the chosen save into a runner's saves folder; every VIctory based runner supports it. ||| 列表包含启动器 GitHub 仓库的 saves 文件夹内的存档，以及在此 Mac 上创建的存档。安装后，选中的存档会放入运行器的存档文件夹。所有基于 VIctory 的运行器均支持此功能。
On this Mac ||| 此 Mac 上的存档
Automatic backup: ON ||| 自动备份：已开启
Automatic backup: OFF ||| 自动备份：已关闭
Keeps your best save in {n0} backup slots. ||| 使用 {n0} 个备份槽位保留最佳存档。
Open backups folder ||| 打开备份文件夹
Back up best save now ||| 立即备份最佳存档
Best save now ||| 当前最佳存档
No saves found yet. Start a runner and save the game once, or add a folder below. ||| 尚未找到存档。请启动一个运行器并保存一次游戏，或在下方添加文件夹。
Most progress, then newest ||| 优先按进度排序，进度相同时优先选最新存档
Newest, then most progress ||| 优先按时间排序，时间相同时优先选进度最多的存档
Only on start and after a game ||| 仅在游戏启动和结束时
Every {n0} minutes ||| 每 {n0} 分钟
Best save ||| 最佳存档
Check ||| 检查
Last check: {0} ||| 上次检查：{0}
Saves found ||| 找到的存档
Add folder ||| 添加文件夹
Add a saves folder the launcher does not know, e.g. a copy on another disk ||| 添加启动器尚未识别的存档文件夹，例如另一块磁盘上的副本
No runner is installed yet. ||| 尚未安装运行器。
No saves folder yet: {0}. ||| 存档文件夹尚未创建：{0}。
A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves. ||| 首次在游戏中保存时，运行器会在其 Wine 环境目录下创建存档文件夹（data/TITLE_ID/saves）。
Best ||| 最佳
Added folder ||| 已添加的文件夹
Could not read: {0} ||| 无法读取：{0}
No saves folder found in {0} ||| 在 {0} 中找不到存档文件夹
No save slots in this folder yet. ||| 此文件夹中暂无存档槽位。
Last: {0} · {n0} save slot ||| 最近存档：{0} · {n0} 个存档槽位
Last: {0} · {n0} save slots ||| 最近存档：{0} · {n0} 个存档槽位
Back up ||| 备份
Take this folder off the list. Nothing is deleted. ||| 从列表中移除此文件夹，保留所有文件。
{n0} of {n1} ||| {n0} / {n1}
Backup history ||| 备份历史
No backups yet ||| 暂无备份
The first one appears here after a runner has saved the game. ||| 运行器首次保存游戏后，首个备份会显示在此处。
Untitled save ||| 未命名存档
Manual ||| 手动
Auto ||| 自动
Locked ||| 已锁定
Saved in game {0} · backed up {1} · {2} ||| 游戏内保存时间 {0} · 备份时间 {1} · {2}
Saved in game {0} · backed up {1} · {2} · {3} ||| 游戏内保存时间 {0} · 备份时间 {1} · {2} · {3}
backed up {0} · {1} ||| 备份时间 {0} · {1}
Restore ||| 恢复
Unlock ||| 解锁
Lock ||| 锁定
Put this save back into a runner's saves folder ||| 将此存档恢复到运行器的存档文件夹
Let the rotation delete this backup when the slots are full ||| 备份槽位用满时，允许自动清理此备份
Keep this backup: the rotation never deletes a locked backup ||| 锁定此备份，以在自动清理时保留
Choose a saves folder, a runner's data folder, or the runner folder ||| 选择存档文件夹、运行器的 data 文件夹或运行器文件夹
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder. ||| 该文件夹中找不到存档。请选择存档文件夹、包含 TITLE_ID/saves 的 data 文件夹或运行器文件夹。
Delete the backup "{0}" from {1}? This cannot be undone. ||| 要从 {1} 删除备份“{0}”吗？此操作无法撤销。
This backup is locked. ||| 此备份已被锁定。
Close the running game and wait for an install to finish before changing saves. ||| 请先关闭正在运行的游戏，并等待安装完成，再更改存档。
No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made. ||| 所有运行器都还没有存档文件夹。请启动一个运行器并保存一次游戏，以创建存档文件夹（data/TITLE_ID/saves）。
Restore "{0}" into: ||| 选择“{0}”的恢复位置：
Restore this save into {0}? ||| 要将此存档恢复到 {0} 吗？
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| 当前存档会先备份，然后被替换。被替换的文件夹会保留为 saves.replaced，直到下一次还原或安装。
Cancel ||| 取消
Install "{0}" into: ||| 将“{0}”安装到：
Install this save into {0}? ||| 要将此存档安装到 {0} 吗？
No installed runner has a saves folder yet. ||| 已安装的运行器中尚无存档文件夹。
Export the saves of: ||| 选择要导出存档的运行器：
Choose the saves folder ||| 选择存档文件夹
The folder must be named "saves". Choose the saves folder itself. ||| 文件夹必须名为 "saves"。请选择存档文件夹本身。
A name for this save: ||| 为此存档命名：
Delete the save "{0}" from this Mac? This cannot be undone. ||| 要从此 Mac 删除存档“{0}”吗？此操作无法撤销。
Loading the saves list... ||| 正在加载存档列表…
Could not load the saves list: {0} The last loaded list is still shown. ||| 无法加载存档列表：{0}。当前显示的是上次加载的列表。
Downloading {0}... ||| 正在下载 {0}…
Backing up {0}... ||| 正在备份 {0}…
Installed "{0}" into {1}. {2} ||| 已将“{0}”安装到 {1}。{2}
Install failed: {0} ||| 安装失败：{0}
Saved "{0}" on this Mac. ||| 已将“{0}”保存到此 Mac。
Could not save it: {0} ||| 无法保存：{0}
Deleted "{0}". ||| 已删除“{0}”。
Could not delete it: {0} ||| 无法删除：{0}
Copied ||| 已复制
Copy path ||| 复制路径
The version you have, and when the launcher looks for a new one. ||| 查看当前版本和启动器检查更新的时间。
This launcher is two or more releases behind. Update it: runners and fixes change quickly, and old versions stop working with them. ||| 启动器已落后两个或更多版本。请更新启动器，以兼容新版运行器并获取最新修复。
# ---- WinMac launch tiles (v0.1.7) and the runner add-on
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. ||| 游戏的输出分辨率取自 Series S 配置支持的显示模式。3D 画面以较低分辨率渲染，再放大到该分辨率。更改输出分辨率后，最初几次启动会重新转换着色器。
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| 游戏的输出分辨率取自 Series S 配置支持的显示模式。3D 画面以较低分辨率渲染，再放大到该分辨率。更改输出分辨率后，最初几次启动会重新转换着色器。此选项也会设定与该分辨率配套的较小界面内存池。需要先选择画质预设。
World ||| 游戏世界
Start-up ||| 启动
FSR 4 upscaler: launch variables ||| FSR 4 超分辨率启动变量
Window and display: launch variables ||| 窗口与显示启动变量
Crowds, traffic and draw distance: launch variables ||| 人群、车流和绘制距离启动变量
Shader preparation and intro: launch variables ||| 着色器准备与开场动画启动变量
Keyboard and controller: launch variables ||| 键盘与手柄启动变量
Render quality ||| 渲染质量
Aspect ratio ||| 宽高比
Retina drawing ||| Retina 渲染
M1 and M2 profile ||| M1 和 M2 配置
FSR 4 ||| FSR 4
FSR 4 model ||| FSR 4 模型
Crowd density ||| 人群密度
Traffic density ||| 车流密度
Draw distance ||| 绘制距离
Shader preparation ||| 着色器准备
Preparation workers ||| 并行处理数
Intro movies ||| 开场动画
Control layout ||| 操作布局
on ||| 开启
off ||| 关闭
fit 16:9 ||| 保持 16:9
stretch to fill ||| 拉伸填满
automatic ||| 自动
rescan before launch ||| 启动前重新扫描
prepare only ||| 仅准备
skip ||| 跳过
Install FSR 4 ||| 安装 FSR 4
Reinstall FSR 4 ||| 重新安装 FSR 4
■  Cancel ||| ■  取消
The size the title draws before the upscaler scales it up. balanced (58 %) is WinMac's default: 1120x624 for 1080p. quality is the title's own size (1280x720 for 1080p), sharper and slower. Below 58 % runs faster and looks softer. ||| 超分辨率放大前的游戏渲染分辨率。balanced（58%）是 WinMac 的默认设置，输出为 1080p 时渲染为 1120x624。quality 沿用游戏分辨率（输出为 1080p 时渲染为 1280x720），画面更清晰，性能开销更大。低于 58% 运行更快，但画面更柔和。
fit 16:9 (WinMac's default) keeps the picture 16:9 with black bars where the window or screen is wider or taller. stretch to fill uses the whole window and can distort the picture. ||| 保持 16:9（WinMac 默认）会维持画面比例，窗口或屏幕更宽或更高时会补黑边。拉伸填满会使用整个窗口，画面可能变形。
on (the default) draws at the display's own pixels. Turn it off if the game window stays black. ||| 开启（默认）会按显示器的原生像素尺寸绘制。如果游戏窗口持续黑屏，请关闭此选项。
Experimental, for M1 and M2 Macs: 720p output and no Retina drawing (on M2 also a fence that keeps indirect compute in order). A Resolution or Retina drawing set here wins over it. Other Macs ignore it. ||| 面向 M1 和 M2 Mac 的实验性配置，输出为 720p，关闭 Retina 渲染。M2 还会启用同步栅栏，确保间接计算按顺序执行。此处手动设置的分辨率或 Retina 渲染选项优先。其他 Mac 会忽略此配置。
AMD's FSR 4 upscales in MetalFX temporal's place: thin things such as overhead wires stay whole while the camera moves. Install it first (the Install FSR 4 button on this runner's page). Fast on M5; on M1 to M4 it is experimental and slower. Needs 1920x1080 output. Without it installed, MetalFX upscales. ||| 用 AMD FSR 4 取代 MetalFX 时域超分辨率，让架空电线等细小物体在镜头移动时保持完整。请先点击此运行器页面上的「安装 FSR 4」。在 M5 上运行较快，在 M1 至 M4 上属于实验功能，速度较慢。需要 1920x1080 输出。未安装时仍使用 MetalFX 放大。
lite (the default) is FSR 4.1.2 INT8 Lite, the fastest. lite-pixfix adds the port's pixelization fix. full is the 4.1.1 model, full-exact the same with exact math, full-lossy the 4.1.1 model on fewer frames. The full models cost more GPU time. ||| lite（默认）使用速度最快的 FSR 4.1.2 INT8 Lite。lite-pixfix 加入此移植版的像素化修复。full 使用 4.1.1 完整模型，full-exact 使用相同模型并进行精确计算，full-lossy 则减少运行 4.1.1 模型的帧数。完整模型需要更多 GPU 处理时间。
How many people are about, as a part of the title's own crowd. WinMac's default is 50 %; 100 % is the title's own. Lower is lighter on the CPU. ||| 设置场景中行人数量占游戏原设定的比例。WinMac 默认为 50%，100% 沿用游戏原设定。调低可减轻 CPU 负担。
The same for vehicles, on the road and parked. WinMac's default is 50 %; 100 % is the title's own. ||| 设置道路上行驶和停放的车辆数量占游戏原设定的比例。WinMac 默认为 50%，100% 沿用游戏原设定。
How far the world's detail is drawn, as a part of the title's own. WinMac's default is 70 %; 100 % leaves it alone. Lower is lighter, and far things appear later. ||| 设置场景细节绘制距离占游戏原设定的比例。WinMac 默认为 70%，100% 沿用游戏原设定。调低可减轻负载，远处的物体会在靠近后才出现。
automatic (the default) translates the shader pack before the game starts when it changed, and skips it after a finished pass. rescan before launch checks the pack again. all pipelines before launch also builds every graphics and compute pipeline first: a long start, less stutter. prepare only prepares the shaders and exits without starting the game. off skips preparation and uses what is already in the cache. ||| 自动（默认）会在着色器包变更时于开玩前转换着色器，转换完成后可跳过。启动前重新扫描会再次检查着色器包。启动前构建全部管线还会预先构建所有图形和计算管线：启动较慢，但卡顿更少。仅准备会在完成着色器准备后退出。关闭会跳过准备，直接使用已有缓存。
How many shaders are prepared at once (WinMac's default is 4). More is faster on Macs with more cores and memory. ||| 同时准备的着色器数量（WinMac 默认为 4）。核心和内存较多的 Mac 提高此值后可加快处理速度。
skip tells the game its intro movies are not there, so it goes straight on. If a start hangs at a black screen with it on, set it back to default. ||| 跳过会让游戏直接略过开场动画。若启用后启动卡在黑屏，请恢复默认设置。
pc (the default): the PC layout with mouse look. legacy: the older keyboard table. xbox: the layout from before WinMac's PR #21, with Xbox prompts, stick-based mouse look and F8 to release the mouse. ||| pc（默认）使用支持鼠标控制视角的 PC 布局。legacy 使用旧版键位映射。xbox 使用 WinMac PR #21 之前的布局，显示 Xbox 按键提示，用摇杆控制视角，按 F8 释放鼠标。
Play with ||| 输入设备
Combine keyboard and controllers ||| 合并键盘与手柄输入
Mouse speed ||| 鼠标速度
keyboard and mouse ||| 键盘和鼠标
Xbox controller ||| Xbox 手柄
DualSense / PlayStation controller ||| DualSense / PlayStation 手柄
Nintendo controller ||| 任天堂手柄
on (the default): the keyboard, mouse and every controller act as one player. off: each controller is a player of its own. ||| 开启（默认）后，键盘、鼠标和所有手柄共同控制同一位玩家。关闭后，每个手柄控制一位独立的玩家。
Camera speed for the mouse and trackpad (1 is the default). ||| 鼠标和触控板控制镜头的速度（默认为 1）。
# ---- WinMac.app options, quick sets, button mappings
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. 1728x1080 and 2304x1440 are 16:10 and fill a MacBook screen; for 2304x1440 on Series S set Render quality to 44%. 2560x1440 and 3840x2160 need the Series X console. ||| 游戏的输出分辨率取自 Series S 配置支持的显示模式。3D 画面以较低分辨率渲染，再放大到该分辨率。更改输出分辨率后，最初几次启动会重新转换着色器。1728x1080 和 2304x1440 为 16:10，可填满 MacBook 屏幕；在 Series S 上使用 2304x1440 时，请将渲染质量设为 44%。2560x1440 和 3840x2160 需要 Series X 主机。
Upscaler: launch variables ||| 超分辨率启动变量
Frame-rate counter and F10 menu: launch variables ||| 帧率计数器与 F10 菜单启动变量
Mouse, sticks and steering: launch variables ||| 鼠标、摇杆和转向启动变量
Memory: launch variables ||| 内存启动变量
Compute and hybrid rays: launch variables ||| 计算与混合光线追踪启动变量
Ray tracing ||| 光线追踪
Counter size ||| 计数器大小
In-game settings menu (F10) ||| 游戏内设置菜单（F10）
Press Enter on start-up ||| 启动时按下回车键
Mouse look ||| 鼠标控制视角
Mouse dead zone ||| 鼠标死区
Stick dead zone ||| 摇杆死区
Gradual steering ||| 渐进转向
Memory preset ||| 内存预设
Texture levels to skip ||| 跳过的纹理层级数
Metal budget (GB) ||| Metal 内存预算（GB）
Release unused textures ||| 释放未使用的纹理
Prevent App Nap ||| 阻止 App Nap
Bypass shader cache ||| 跳过着色器缓存
Bundled compute helpers ||| 内置计算辅助程序
Traversal mode ||| 遍历模式
Load all replacements ||| 加载所有替代项
FSR 4 Lite ||| FSR 4 Lite
FSR 4 Lite + pixel fix ||| FSR 4 Lite + 像素化修复
FSR 4.1.1 full model ||| FSR 4.1.1 完整模型
FSR 4.1.1 full, exact math ||| FSR 4.1.1 完整模型（精确计算）
FSR 4.1.1 full, lossy ||| FSR 4.1.1 完整模型（有损模式）
MetalFX temporal ||| MetalFX 时域超分辨率
MetalFX spatial ||| MetalFX 空间超分辨率
bilinear ||| 双线性
the game's own ||| 游戏自带
16 GB Mac ||| 16 GB 内存的 Mac
previous ||| 旧版
standard ||| 标准
experimental ||| 实验性
How big the frame-rate counter at the top is drawn, 1 to 6. ||| 调整顶部帧率计数器的显示大小，范围为 1 至 6。
on (the default): F10, fn+F10 or View + Menu on a pad opens WinMac's settings over the game. off hides it. ||| 默认开启。按 F10、fn+F10 或同时按下手柄上的 View 和 Menu 键，可在游戏内打开 WinMac 设置。关闭后将隐藏此菜单。
on (the default): the launcher presses Enter 20, 30 and 40 seconds in, so the game passes its first screens by itself. off leaves them to you. ||| 默认开启。启动后第 20、30 和 40 秒，启动器会自动按下 Enter 键，跳过游戏的起始画面。关闭后需要手动操作。
on (the default): moving the mouse turns the camera. Click the game window to capture the mouse; F6 or Option+Esc releases it. ||| 默认开启。移动鼠标即可转动镜头。点击游戏窗口可捕获鼠标，按 F6 或 Option+Esc 可释放鼠标。
Small mouse movements below this are ignored. ||| 小于此阈值的鼠标移动会被忽略。
A controller stick's movement below this is ignored (0.15 by default). Raise it if the camera or character drifts. ||| 小于此阈值的手柄摇杆输入会被忽略，默认值为 0.15。如果镜头或角色自行移动，请调高此值。
on (the default): A and D steer to full lock in about a tenth of a second, so cars do not jerk. off steers at once. ||| 默认开启。按下 A 或 D 后，方向盘在约 0.1 秒内转到最大角度，避免车辆猛打方向。关闭后会立即转到最大角度。
16 GB Mac: WinMac's set for Macs with 16 GB of memory (textures given up earlier, shader containers kept on disk). The launcher's recommended settings already pick it on 16 and 18 GB Macs. ||| 16 GB 内存的 Mac 为 WinMac 提供的预设，会更早释放纹理，并将着色器容器保存在磁盘上。启动器在配有 16 GB 或 18 GB 内存的 Mac 上会自动推荐此预设。
Leaves out the finest levels of large textures: saves memory, textures look softer. 0 is the default. ||| 跳过大型纹理最精细的层级以节省内存，纹理会显得较模糊。默认值为 0。
Above this much GPU memory, WinMac gives empty heaps back at once. Lower helps a small Mac keep room for macOS. ||| GPU 内存用量超过此阈值后，WinMac 会立即释放空的内存堆。降低阈值可在内存较小的 Mac 上为 macOS 留出更多空间。
on: frees textures the game is not using when the GPU nears its memory limit. ||| 开启后，GPU 内存接近上限时会释放游戏当前未使用的纹理。
on (the default): macOS does not slow the game down when its window is in the background. ||| 默认开启。游戏窗口在后台时，macOS 不会降低游戏的运行速度。
on: builds every Metal pipeline again instead of reading the saved ones. Only for troubleshooting: starts get much slower. ||| 开启后会重新构建所有 Metal 管线。此选项仅用于排查问题，会显著延长启动时间。
With Compute rays: on (the default) uses WinMac's eight faster compute shaders for indirect lighting, clouds and more. off uses the game's own, translated. ||| 使用计算着色器追踪光线时，此项默认开启，并使用 WinMac 的 8 个较快的计算着色器来处理间接光照、云层等效果。关闭后会使用转译后的游戏自带着色器。
With Compute rays: how rays walk the scene. standard (3) is the default, previous (2) the older box test, experimental (4) builds on 3. ||| 使用计算着色器追踪光线时，此项控制光线在场景中的遍历方式。标准（3）为默认值，旧版（2）使用较早的包围盒测试，实验性（4）在标准方案上改进。
With Hybrid rays: on loads every bundled tracing replacement as well. Hardware rays always loads them. ||| 使用混合光线追踪时，开启此项也会加载所有随附的光线追踪替代实现。硬件光线追踪始终会加载这些实现。
Fastest ||| 最高性能
Balanced ||| 均衡
Best picture ||| 最佳画质
Reset all ||| 全部重置
720p output, balanced render quality, MetalFX, fewer people and cars, shorter draw distance. For any Mac, and the first choice on 16 GB. ||| 720p 输出、均衡渲染画质、MetalFX、更少的行人和车辆，以及更短的绘制距离。适合所有 Mac，也是 16 GB 内存机型的首选。
1080p at the game's own render size (quality), FSR 4 Lite where it is installed, the game's own crowds, traffic and draw distance. Needs a fast Mac (M3 Pro or newer, 24 GB or more). ||| 以游戏原生渲染尺寸（画质）输出 1080p，已安装 FSR 4 时使用 FSR 4 Lite，保留游戏原有的行人、车流量和绘制距离。需要性能较强的 Mac（M3 Pro 或更新机型，至少 24 GB 内存）。
Every option on this page back to default: WinMac's own choices and the launcher's recommended settings. ||| 将本页所有选项恢复为 WinMac 默认值和启动器推荐设置。
Quick set-up: one click picks the main options for you. You can change any of them below. ||| 一键应用主要设置。之后可在下方逐项调整。
Set every option on this page back to default? ||| 要将本页所有选项恢复默认吗？
Prepare recent pipelines ||| 预构建近期用过的管线
Builds the Metal pipelines you used in earlier play again, with your current settings, then quits. Useful after a cache reset or an update: the first minutes of play get smoother. Takes several minutes. ||| 根据当前设置，重新构建此前游玩时使用过的 Metal 管线，完成后自动退出。适用于缓存重置或更新后，可让进入游戏后的前几分钟更流畅。此过程需要几分钟。
Preparing the Metal pipelines of your earlier play. This takes several minutes; the game quits by itself. ||| 正在预构建此前游玩时使用的 Metal 管线。此过程需要几分钟，完成后游戏将自动退出。
Button mappings ||| 按键映射
Which keys, mouse buttons and controller buttons do what in the game. ||| 查看键盘、鼠标和手柄按键在游戏中对应的操作。
Filter actions or keys ||| 筛选操作或按键
Keyboard and mouse ||| 键盘和鼠标
Choose what each physical button sends to the game. All connected controllers share this layout; the prompts show the game button. ||| 设置每个实体按键向游戏发送的输入。所有已连接的手柄共用这套布局，游戏提示会显示对应的游戏按键。
Type the keys for each action, separated by commas, or NONE to unbind. MOUSE1, MOUSE2 and MOUSE3 are the left, right and middle buttons. ||| 输入各操作对应的按键，用英文逗号分隔，或输入 NONE 取消绑定。MOUSE1、MOUSE2 和 MOUSE3 分别代表鼠标左键、右键和中键。
Changes apply on the next launch. ||| 更改将在下次启动时生效。
Check the binding for {0} ||| 请检查 {0} 的按键绑定
Button mappings saved: {0} ||| 已保存按键映射：{0}
Unbound ||| 未绑定
The button mappings come with WinMac's source: press Install / Update first. ||| 按键映射随 WinMac 源代码提供，请先点击“安装或更新”。
Auto Update ||| 自动更新
Show Pre-launch Tips ||| 显示启动前提示
Recommended settings ||| 推荐设置
Automatic backup ||| 自动备份
Choose… ||| 选择…
The runner's settings for the game, the same as its F10 menu. Changes apply at the next start; "default" keeps the runner's own choice. ||| 运行器的游戏设置，与 F10 菜单中的设置一致。更改将在下次启动时生效。选择“默认”会沿用运行器自己的设置。
Tools ||| 工具
Activity log ||| 活动日志
What the runner prints while it downloads, builds and runs ||| 运行器在下载、构建及运行时输出的日志
Automatic ||| 自动
Xbox ||| Xbox
DualSense ||| DualSense
Nintendo ||| 任天堂
Keyboard, mouse and any paired controller all work; the prompts show your keys. ||| 键盘、鼠标和已配对的手柄均可使用，提示会显示键盘按键。
The game sees no controller and shows your keys in its prompts. ||| 游戏不会识别手柄，提示会显示键盘按键。
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Xbox buttons. ||| 请先在 macOS 的“系统设置”中通过蓝牙配对手柄。游戏提示将显示 Xbox 按键。
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show PlayStation buttons. ||| 请先在 macOS 的“系统设置”中通过蓝牙配对手柄。游戏提示将显示 PlayStation 按键。
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Nintendo buttons. ||| 请先在 macOS 的“系统设置”中通过蓝牙配对手柄。游戏提示将显示任天堂手柄按键。
Button mappings… ||| 按键映射…
Open on GitHub ||| 在 GitHub 上打开
Uninstall… ||| 卸载…
Advanced ||| 高级
Launch options for experienced users: extra arguments and environment variables ||| 面向有经验用户的启动选项，可添加启动参数和环境变量
What the runner's project recommends; the launcher uses it at every start unless Recommended settings is off in Settings. ||| 使用运行器项目推荐的设置。启动器会在每次启动时应用这些设置，可在设置中关闭“推荐设置”。
Each runner's project recommends settings for running the game on a Mac, and the launcher uses them at every start. What a runner recommends is on its page, under Advanced; your own launch options win over it. ||| 每个运行器项目都提供在 Mac 上运行游戏的推荐设置，启动器会在每次启动时应用它们。可在各运行器页面的“高级”区域查看推荐设置。自定义启动选项优先。
working… ||| 正在处理…
Downloading update ||| 正在下载更新
Removing ||| 正在移除
Deleting the pipeline cache ||| 正在删除管线缓存
Clearing caches ||| 正在清除缓存
Install updates automatically ||| 自动安装更新
A new version is installed as soon as the launcher opens. ||| 启动器打开时会立即安装新版本。
Your own runners ||| 自定义运行器
Up to three runners from GitHub that are not in the list. Paste the repository's address, for example https://github.com/Marvisak/VIctory; each one gets a page under Launch. ||| 最多可从 GitHub 添加三个列表之外的运行器。粘贴仓库地址，例如 https://github.com/Marvisak/VIctory，每个运行器都会在“启动”下获得独立页面。
Slot 1 ||| 栏位 1
Slot 2 ||| 栏位 2
Slot 3 ||| 栏位 3
Calculating sizes… ||| 正在计算大小…
No runners installed yet. ||| 尚未安装运行器。
Clear All Caches… ||| 清除所有缓存…
Deletes every runner's shader and pipeline cache. Runners, the game and saves are kept; the next starts translate shaders again. ||| 删除所有运行器的着色器缓存和管线缓存。运行器、游戏和存档会保留。下次启动游戏时会重新转译着色器。
Start Over ||| 恢复初始状态
Start Over… ||| 恢复初始状态…
Deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings, as on a first start. The game files you chose are not touched. Copy any save you want to keep first. ||| 删除所有运行器及其游戏数据和存档，同时清除缓存、存档备份和启动器设置，使启动器恢复到首次打开时的状态。你选择的游戏文件会保留。请先复制想要保留的存档。
This deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings. It cannot be undone.\n\nStart over? ||| 此操作会删除所有运行器及其游戏数据和存档，同时清除缓存、存档备份和启动器设置，且无法撤销。\n\n要恢复初始状态吗？
Done. The launcher is as on a first start. ||| 启动器已恢复到首次打开时的状态。
Starting over ||| 正在恢复初始状态
Saved in the runner's settings.ini. ||| 保存在运行器的 settings.ini 中。
Start the game once with this runner: it writes the file with every option. ||| 使用此运行器启动一次游戏，即可生成包含所有选项的文件。
# ---- WinMac 0.1.8: reduced-grid FSR 4, screen effects, native DualSense
Sets up AMD's FSR 4 upscaler for WinMac through a community Metal port (its v4.7 release): a 31 MB download and about a minute of building. Needs macOS 26 or newer and Xcode's Metal toolchain. Once installed, FSR 4 Lite upscales by default; Game Settings, Picture, Upscaler picks another model. ||| 通过社区移植的 Metal 版 AMD FSR 4（v4.7）为 WinMac 安装超分辨率功能。需下载 31 MB，构建约需一分钟。需要 macOS 26 或更新版本以及 Xcode 的 Metal 工具链。安装后默认使用 FSR 4 Lite，可在“游戏设置”中的“画面”下通过“超分辨率”选择其他模型。
What scales the picture up to the output size. FSR 4 Lite is WinMac's default on every Mac once FSR 4 is installed (the Install FSR 4 button), else MetalFX temporal, sharp and fast. FSR 4 keeps thin things such as overhead wires steady in motion and needs 1920x1080 output; on M1 to M4 it costs more GPU time than on M5, so choose MetalFX temporal there if the frame rate matters more. The full models cost more than Lite; the reduced-grid ones cost less and lose some detail, and need FSR 4 installed again (Reinstall FSR 4) if it was installed before WinMac 0.1.8. Picking here clears the upscaler chosen in the F10 menu, which would win over it. ||| 将游戏画面放大到输出分辨率。点击“安装 FSR 4”完成安装后，WinMac 会在所有 Mac 上默认使用 FSR 4 Lite。未安装时会使用速度快、画面清晰的 MetalFX 时域超分辨率。FSR 4 可减轻架空电线等细小物体在运动中的闪烁，要求输出分辨率为 1920x1080。FSR 4 在 M1 至 M4 上比在 M5 上占用更多 GPU 时间，如果更看重帧率，可选择 MetalFX 时域超分辨率。完整模型比 Lite 占用更多资源。低网格模型更省资源，但会损失部分细节。如果 FSR 4 安装于 WinMac 0.1.8 之前，使用低网格模型需点击“重新安装 FSR 4”。在此选择会清除 F10 菜单中设定的超分辨率选项，因为该菜单的选项优先。
WinMac's own defaults: the game's 1080p output at balanced render quality (58 %) with FSR 4 Lite where it is installed, else MetalFX. ||| WinMac 默认以均衡渲染画质（58 %）输出 1080p。已安装 FSR 4 时使用 FSR 4 Lite，其他情况下使用 MetalFX。
What you play with. keyboard and mouse: the game sees no controller and shows your keys in its prompts. A controller: pair it with macOS first; the game shows its buttons (Xbox, DualSense / PlayStation or Nintendo) and the keyboard and mouse keep working. whatever I used last: the prompts follow the last device used (with a DualSense on native input, the DualSense tab). The xbox control layout always shows Xbox buttons. ||| 选择游玩时使用的输入设备。选择“键盘和鼠标”后，游戏不会识别手柄，提示会显示键盘按键。使用手柄前，请先在 macOS 中配对。游戏会显示对应的 Xbox、DualSense／PlayStation 或任天堂手柄按键，键盘和鼠标仍可使用。选择“最近使用的设备”后，提示会随最后使用的设备切换。使用 DualSense 原生输入时，请在 DualSense 标签页设置。Xbox 控制布局始终显示 Xbox 按键。
Controller rumble (Wine) ||| 手柄振动（Wine）
Vibration of Xbox and other controllers through Wine; off by default. A DualSense on native input vibrates through its own settings (the DualSense tab). ||| 通过 Wine 为 Xbox 等手柄提供振动，默认关闭。使用原生输入的 DualSense 由其专用设置控制振动（见 DualSense 标签页）。
Flicker and flash fixes: launch variables ||| 闪烁与闪光修复：启动变量
Screen effects: launch variables ||| 画面效果：启动变量
Input and prompts: launch variables ||| 输入与提示：启动变量
Vibration: launch variables ||| 振动：启动变量
Driving and game effects: launch variables ||| 驾驶与游戏效果：启动变量
Touchpad, light and USB: launch variables ||| 触摸板、灯条与 USB：启动变量
Controller speaker and radio: launch variables ||| 手柄扬声器与电台：启动变量
FSR 4 Lite, reduced grid ||| FSR 4 Lite，缩小网格
FSR 4.1.1 full, reduced grid ||| FSR 4.1.1 完整版，缩小网格
whatever I used last ||| 上次使用的设备
Reflection speckle fix ||| 修复反射色斑
on: clears stale ray directions, so reflections show no colored flashes with stand-in lighting. Off by default. ||| 开启后清除残留的光线方向数据，避免使用替代光照时反射出现彩色闪光。默认关闭。
Scenery flicker fix ||| 修复场景闪烁
on: waits for the GPU before culling distant scenery. Can stop trees and buildings blinking out for a frame, but may lower the frame rate. Off by default. ||| 开启后会等 GPU 完成处理，再剔除远处景物。可避免树木和建筑短暂消失一帧，但可能降低帧率。默认关闭。
Depth of field ||| 景深
off keeps the whole picture in focus, backgrounds in cutscenes and when aiming included. A change translates those shaders again on the next start. ||| 关闭后整幅画面保持清晰，包括过场动画和瞄准时的背景。更改后，下次启动游戏时会重新转换相关着色器。
Dark screen edges ||| 屏幕暗边
off removes the dark gradient at the top and bottom of the screen. It is strongest at night. ||| 关闭后移除屏幕顶部和底部的暗色渐变。这一效果在夜间最明显。
Vignette ||| 暗角
off removes the darker corners. ||| 关闭后移除画面四角的暗角。
Heat haze ||| 热浪
off removes heat shimmer. The sky and haze stay. ||| 关闭后移除热浪造成的画面扭曲，保留天空和雾霭。
Native DualSense input ||| DualSense 原生输入
To play with a DualSense: connect it to the Mac (USB cable, or pair it in System Settings → Bluetooth) and set this to on. That is all: on also sets Play with to whatever I used last, so the game sees the controller. You get the DualSense's own vibration, adaptive triggers, light bar and touchpad. The other rows on this tab only work with this on. Off by default; applies on the next game start. ||| 要使用 DualSense 游玩，请用 USB 线连接 Mac，或在「系统设置 → 蓝牙」中配对，然后开启此项。开启后，「输入设备」会自动设为「上次使用的设备」，让游戏识别手柄。可使用 DualSense 自带的振动、自适应扳机、灯条和触摸板。此标签页的其他设置均需开启此项。默认关闭，下次启动游戏时生效。
Native feedback ||| 原生反馈
on (the default): vibration, triggers and light. input only: buttons and sticks alone. The DualSense page of the F10 menu needs it. ||| 开启（默认）后可使用振动、扳机反馈和灯条。选择「仅输入」时只启用按键和摇杆。F10 菜单中的 DualSense 页面需要开启原生反馈。
input only ||| 仅输入
Diagnostic trace ||| 诊断跟踪
on: writes controller activity summaries to the game log. ||| 开启后，将手柄活动摘要写入游戏日志。
Grip vibration ||| 握把振动
Strength of the grips' vibration, 0 to 10 (10 by default). ||| 设置握把振动强度，范围为 0 至 10，默认为 10。
Soft vibration boost ||| 轻微振动增强
Lifts faint effects while keeping silence silent and full impacts as they are. Off by default. ||| 增强轻微振动，保持无振动和满强度冲击效果。默认关闭。
light ||| 轻度
medium ||| 中度
high ||| 强
Short grip pulses ||| 握把短脉冲
on: short pulses in the grips. Off by default. ||| 开启后，握把会发出短促振动。默认关闭。
Grip routing ||| 握把振动分配
combined (the default) or split: low and high tones in separate grips when both are available. ||| 可选「合并」（默认）或「分离」。同时有低频和高频信号时，「分离」会将它们分别输出到两个握把。
combined ||| 合并
split ||| 分离
Trigger vibration ||| 扳机振动
Strength of the triggers' vibration, 0 to 10 (10 by default). Resistance takes priority during a vehicle stop. ||| 设置扳机振动强度，范围为 0 至 10，默认为 10。车辆制动时优先提供阻力反馈。
Adaptive triggers for driving ||| 驾驶自适应扳机
on: R2 gets a stop at 70 % of its travel. Off by default. The other driving rows need it. ||| 开启后，R2 在行程达到 70% 时会出现阻力点。默认关闭。其余驾驶设置需开启此项。
Brake resistance ||| 制动阻力
on: an L2 stop for the braking effects WinMac recognizes. ||| 开启后，WinMac 识别到制动效果时，L2 会出现阻力点。
Game effects ||| 游戏效果
on: the game's own light bar colors, adaptive triggers and more brake detection. ||| 开启后，使用游戏自带的灯条颜色和自适应扳机效果，并识别更多制动情况。
Early braking ||| 提前准备制动反馈
on: readies L2 after acceleration and between quick brake taps, and retries short L2 pulls. Needs Brake resistance and Game effects. ||| 开启后，在加速结束后及快速点刹的间隙预先准备 L2 反馈，并在短按 L2 时重试。需开启「制动阻力」和「游戏效果」。
Adaptive speed limiter ||| 自适应限速
allow: changes driving input. Brake or squeeze R2 to 88 % to override; F10 can pause it. Off by default. ||| 选择「允许」后会调整驾驶输入。踩刹车或将 R2 按至 88% 可暂时解除限速，也可在 F10 菜单中暂停。默认关闭。
allow ||| 允许
Vehicle resistance ||| 车辆扳机阻力
How hard R2 pushes back in a vehicle (20 % by default). ||| 设置驾驶时 R2 的回推力度，默认为 20%。
Adaptive resistance ||| 自适应阻力
The game's trigger effects outside vehicles, 0 to 10 (5 with Game effects, else 0). Needs Game effects. ||| 设置下车时游戏扳机反馈的强度，范围为 0 至 10。开启「游戏效果」时默认为 5，否则为 0。此项需开启「游戏效果」。
Touchpad ||| 触摸板
click (the default): a click sends View. map: drag and pinch the map (needs Map gestures). swipes: swipes tap the D-pad. both: map and swipes. ||| 「按下」（默认）会触发 View 键。「地图」可拖动和双指缩放地图，需开启「地图手势」。「滑动」会触发方向键。「两者」同时支持地图和滑动。
click ||| 按下
map ||| 地图
swipes ||| 滑动
both ||| 两者
Map gestures ||| 地图手势
on: map drag and pinch on the touchpad. A touchpad click always sends View. ||| 开启后，可用触摸板拖动地图及双指缩放。按下触摸板始终会触发 View 键。
Light bar ||| 灯条
system: macOS's color (the default; game with Game effects on). game: the game's colors, needs Game effects. Or a fixed color, or off. ||| 「系统」（默认）使用 macOS 的颜色，开启「游戏效果」后使用游戏配色。「游戏」使用游戏配色，需开启「游戏效果」。也可选固定颜色或关闭灯条。
system ||| 系统
game ||| 游戏
blue ||| 蓝色
red ||| 红色
amber ||| 琥珀色
white ||| 白色
USB audio observer ||| USB 音频监测
on: USB playback of the game's haptics by default. A muted or missing controller output falls back to ordinary vibration. The USB rows below need it. ||| 开启后默认通过 USB 播放游戏的触觉反馈。手柄输出静音或不可用时会改用普通振动。下方的 USB 设置需开启此项。
USB haptics ||| USB 触觉反馈
off, trace only or USB playback (the default with the USB audio observer on). One compatible wired DualSense; F10 shows what is available. ||| 可选「关闭」「仅跟踪」或「USB 播放」。开启「USB 音频监测」时默认为「USB 播放」。支持连接一个兼容的有线 DualSense。可在 F10 菜单中查看可用功能。
trace only ||| 仅跟踪
USB playback ||| USB 播放
USB strength ||| USB 振动强度
Strength of USB vibration, 0 to 10 (10 by default). 0 also mutes the controller speaker. ||| 设置 USB 振动强度，范围为 0 至 10，默认为 10。设为 0 时也会将手柄扬声器静音。
USB detail enhancement ||| USB 细节增强
Boosts quiet wired effects: standard up to 2.5×, strong (the default) up to 6×. Both keep full-scale impacts. ||| 增强有线模式下的轻微反馈。「标准」最高增强至 2.5 倍，「强」（默认）最高增强至 6 倍。两种模式均保留满强度的冲击效果。
strong ||| 强
Temporary USB volume ||| 临时调整 USB 音量
on: raises a silent controller to −12 dB for USB playback and restores the old level after. Keep headphones unplugged. ||| 开启后，USB 播放时会将静音的手柄音量调至 −12 dB，播放结束后恢复原音量。请保持耳机断开。
Controller speaker ||| 手柄扬声器
USB only. on: GPS and phone ringing play from the controller (turns on the USB audio observer and the speaker trial with it). Bluetooth keeps sound on the Mac. Off by default. ||| 仅支持 USB。开启后，GPS 导航和电话铃声由手柄播放，同时启用「USB 音频监测」和「USB 扬声器试用」。通过蓝牙连接时，声音仍从 Mac 播放。默认关闭。
USB speaker trial ||| USB 扬声器试用
on: the wired speaker controls in F10, through WinMac's speaker bridge (setup builds it). Needs the USB audio observer and USB playback. ||| 开启后，可通过 WinMac 的扬声器桥接组件使用 F10 菜单中的有线扬声器控制。该组件由安装程序构建。此项需启用「USB 音频监测」和「USB 播放」。
Police scanner ||| 警用电台
dispatch plays when the game sends it; automatic adds nearby radio when it is quiet; off mutes only the scanner. Needs the controller speaker. ||| 「调度」在游戏发出调度通讯时播放，「环境电台」还会在调度空闲时播放附近的无线电通讯，「关闭」仅将警用电台静音。需开启「手柄扬声器」。
dispatch ||| 调度
environmental radio ||| 环境电台
Speaker volume ||| 扬声器音量
Controller speaker volume, 0 to 10 (3 by default). 0 mutes only the controller speaker. ||| 设置手柄扬声器音量，范围为 0 至 10，默认为 3。设为 0 时仅将手柄扬声器静音。
# ---- 3.5.3 to 3.6.0: Wine runtime (Rosetta 2 or native ARM64), game settings
Change it in Settings ||| 可在「设置」中更改
Experimental: builds WinMac's own ARM64 Wine 12, so WinMac runs without Rosetta 2. Needs macOS 27, about 20 GB free and an hour or more of building. With Apple's Game Porting Toolkit 4.0 beta 4 .dmg in Downloads it uses Apple CrossArchitecture, else FEX. If Apple asks for a download of its own, the log says what to do; press Set up again after. ||| 实验性功能：构建 WinMac 自带的 ARM64 Wine 12，让 WinMac 无需 Rosetta 2 即可运行。需要 macOS 27、约 20 GB 可用空间，构建需一小时或更久。若“下载”文件夹中有 Apple Game Porting Toolkit 4.0 beta 4 的 .dmg，则使用 Apple CrossArchitecture，否则使用 FEX。如果 Apple 要求单独下载，日志会说明操作方法；完成后请再次点击「配置」。
F10 (fn+F10 on a Mac keyboard) opens these settings over the game too. ||| 按 F10（Mac 键盘上为 fn+F10）也可在游戏中打开这些设置。
Install native ARM64 Wine ||| 安装原生 ARM64 Wine
Install sets up Rosetta 2 only: WinMac in CrossOver Wine, the tested way. Native ARM64 is experimental; choose it before Install to set up that one instead. ||| 「安装」只会配置 Rosetta 2：在 CrossOver Wine 中运行 WinMac，这是经过测试的方式。原生 ARM64 为实验性功能；如需改为配置它，请在点击「安装」前先选择它。
Install sets up native ARM64 only: WinMac's own ARM64 Wine 12, without Rosetta. Experimental; needs macOS 27, about 20 GB free and an hour or more. With Apple's Game Porting Toolkit 4.0 beta 4 .dmg in Downloads it uses Apple CrossArchitecture, else FEX. ||| 「安装」只会配置原生 ARM64：WinMac 自带的 ARM64 Wine 12，无需 Rosetta。实验性功能；需要 macOS 27、约 20 GB 可用空间，耗时一小时或更久。若“下载”文件夹中有 Apple Game Porting Toolkit 4.0 beta 4 的 .dmg，则使用 Apple CrossArchitecture，否则使用 FEX。
Native ARM64 ||| 原生 ARM64
Native ARM64 is chosen in Wine runtime but not set up yet. Press Set up there, or choose Rosetta 2. ||| 已在「Wine 运行环境」中选择原生 ARM64，但尚未配置。请在那里点击「配置」，或改选 Rosetta 2。
Native ARM64 is not set up yet. Set up builds it (macOS 27, about 20 GB free, an hour or more); Rosetta 2 stays as it is. ||| 原生 ARM64 尚未配置。点击「配置」即可构建（需要 macOS 27、约 20 GB 可用空间，耗时一小时或更久）；Rosetta 2 保持不变。
Native ARM64: WinMac runs in its own ARM64 Wine 12, without Rosetta. Experimental; if the game does not start, choose Rosetta 2. Saves are the same for both. ||| 原生 ARM64：WinMac 在自带的 ARM64 Wine 12 中运行，无需 Rosetta。实验性功能；如果游戏无法启动，请改选 Rosetta 2。两者共用同一份存档。
Not set up yet: choose it, then press Set up. ||| 尚未配置：先选择它，再点击「配置」。
Ray tracing: launch variables ||| 光线追踪：启动变量
Rosetta 2 is chosen in Wine runtime but not set up yet. Press Set up there, or choose Native ARM64. ||| 已在「Wine 运行环境」中选择 Rosetta 2，但尚未配置。请在那里点击「配置」，或改选原生 ARM64。
Rosetta 2 is not set up yet. Set up builds it (about an hour); native ARM64 stays as it is. ||| Rosetta 2 尚未配置。点击「配置」即可构建（约需一小时）；原生 ARM64 保持不变。
Rosetta 2: WinMac runs in CrossOver Wine. Native ARM64 is experimental; choose it and press Set up to add it. ||| Rosetta 2：WinMac 在 CrossOver Wine 中运行。原生 ARM64 为实验性功能；选择它并点击「配置」即可添加。
Rosetta 2: WinMac runs in CrossOver Wine. Native ARM64 is set up too and can be chosen. Saves are the same for both. ||| Rosetta 2：WinMac 在 CrossOver Wine 中运行。原生 ARM64 也已配置，可随时选择。两者共用同一份存档。
Screen effects ||| 画面效果
Set up ||| 配置
Setting up: the log below shows each step. ||| 正在配置：下方日志会显示每一步。
System ||| 系统
Update native ARM64 Wine ||| 更新原生 ARM64 Wine
Wine runtime ||| Wine 运行环境
# ---- 3.7.0: Vodka macOS CrossArch and launch options, WinMac HDR
all pipelines before launch ||| 启动前构建全部管线
HDR (HDR10) ||| HDR（HDR10）
Off by default. On a screen with HDR headroom, such as a MacBook Pro's XDR display, highlights go brighter than white; other screens stay SDR. Not tested with frame generation: if the picture freezes at the start, turn it off. ||| 默认关闭。在具有 HDR 亮度余量的屏幕（如 MacBook Pro 的 XDR 显示屏）上，高光可亮于白色；其他屏幕保持 SDR。尚未与帧生成一起测试：如果启动时画面卡住，请关闭。
The Wine runtime chosen is not set up yet. Press Set up in Wine runtime, or choose the other one. ||| 所选的 Wine 运行环境尚未配置。请在「Wine 运行环境」中点击「配置」，或改选另一个。
Rosetta 2: Vodka macOS runs in CrossOver's Wine, the standard way. CrossArch needs macOS 27 and no CrossOver: choose it before Install, or press Set up to add it. ||| Rosetta 2：Vodka macOS 在 CrossOver 的 Wine 中运行，这是标准方式。CrossArch 需要 macOS 27，但不需要 CrossOver：请在安装前选择它，或点击「配置」添加。
CrossArch: Vodka macOS runs in MetalSharp's ARM64 Wine with Apple CrossArchitecture. If the game does not start, choose Rosetta 2. Saves are the same for both. ||| CrossArch：Vodka macOS 在 MetalSharp 的 ARM64 Wine 中通过 Apple CrossArchitecture 运行。如果游戏无法启动，请选择 Rosetta 2。两者共用存档。
Experimental: runs Vodka macOS in MetalSharp's ARM64 Wine 17 with Apple CrossArchitecture, without CrossOver. Needs macOS 27 and Homebrew. Set up downloads that Wine (1.6 GB) and LLVM-MinGW (125 MB) and builds Vodka's ARM64 host. Tested by its author on an M5 Pro; M1 and M2 are unverified. ||| 实验性：在 MetalSharp 的 ARM64 Wine 17 中通过 Apple CrossArchitecture 运行 Vodka macOS，无需 CrossOver。需要 macOS 27 和 Homebrew。配置时会下载该 Wine（1.6 GB）和 LLVM-MinGW（125 MB），并构建 Vodka 的 ARM64 宿主程序。作者在 M5 Pro 上测试过；M1 和 M2 未经验证。
Output size ||| 输出尺寸
Render scale ||| 渲染缩放
Game frame limit ||| 游戏帧数上限
Borderless full screen ||| 无边框全屏
VSync ||| 垂直同步
Frame generation at start ||| 启动时的帧生成
Memory profile ||| 内存配置
Object and grass distance ||| 物体与草地距离
The size the game's picture is scaled up to, for this launcher's starts. auto matches the main display. Larger sizes lower the frame rate. ||| 通过本启动器启动时，游戏画面放大到的尺寸。auto 与主显示器一致。尺寸越大，帧率越低。
The size the 3D picture is drawn at before it is scaled up: quality is two thirds a side, ultra quality 77 %, native the whole output size. 720p output is always native. ||| 3D 画面放大前的渲染尺寸：quality 为每边三分之二，ultra quality 为 77%，native 为完整输出尺寸。720p 输出始终为 native。
Caps the game's own frames, before generated ones. Wins over the F10 menu's cap. ||| 限制游戏自身的帧数（不含生成的帧）。优先于 F10 菜单中的上限。
CrossArch only. on starts the game full screen; Option+Return switches while it runs. ||| 仅限 CrossArch。开启后游戏以全屏启动；运行时可按 Option+Return 切换。
CrossArch only. on shows frames in step with the display. ||| 仅限 CrossArch。开启后帧与显示器同步显示。
CrossArch only. settle is WinMac's generator (experimental). MetalFX and motion vectors need Xbox Series X; off is for Series S, as Series X starts without it. ||| 仅限 CrossArch。settle 是 WinMac 的帧生成器（实验性）。MetalFX 和 motion vectors 需要 Xbox Series X；off 用于 Series S，因为 Series X 启动时本就不启用。
CrossArch with Xbox Series S only. Experimental memory budgets: auto picks one by this Mac's memory. Turns frame generation off and needs a GPU with hardware ray tracing (M3 or newer). ||| 仅限 CrossArch 搭配 Xbox Series S。实验性内存预算：auto 会按本机内存选择。会关闭帧生成，并需要支持硬件光线追踪的 GPU（M3 或更新）。
CrossArch with Xbox Series S only, in percent. Shorter is faster. Turns frame generation off. ||| 仅限 CrossArch 搭配 Xbox Series S，单位为百分比。距离越短越快。会关闭帧生成。
# Mods page
Native mods (.dll and .asi) for the runners that load them. Changes apply from the next start. A mod is a program that runs with your account's access: add only files you trust, and back up your saves first. ||| 适用于支持加载模组的运行器的原生模组（.dll 和 .asi）。更改从下次启动起生效。模组是以您的账户权限运行的程序：请只添加您信任的文件，并先备份存档。
Add mods... ||| 添加模组...
No mods yet. ||| 还没有模组。
Not installed yet. Its mods are used once it is. ||| 尚未安装。安装后即可使用其模组。
Script and gameplay mods. Mods that hook Direct3D 12 do not work with its Metal renderer. ||| 脚本和玩法模组。挂钩 Direct3D 12 的模组无法与其 Metal 渲染器配合使用。
Loads mods with Rosetta 2 and CrossArch. ||| 在 Rosetta 2 和 CrossArch 下均可加载模组。
Delete this mod from the launcher's mods folder? The file you added it from stays. ||| 要从启动器的模组文件夹中删除此模组吗？您添加时所用的原文件会保留。
Choose the mod's files (.dll, .asi and its settings files) ||| 选择模组文件（.dll、.asi 及其设置文件）
Some files were not added ||| 部分文件未添加
{0}: not a 64-bit Windows mod. ||| {0}：不是 64 位 Windows 模组。
{0}: already there, kept as it is. ||| {0}：已存在，保持不变。
How should it run? ||| 选择运行模式
Custom settings ||| 自定义设置
Recommended ||| 推荐
Needs {0} GB ||| 需要 {0} GB
Explanation ||| 说明
Show or hide the explanation panel beside the settings list ||| 显示或隐藏设置列表旁的说明面板
Reset to default ||| 恢复默认
Show advanced options ({0}) ||| 显示高级选项 ({0})
Hide advanced options ||| 隐藏高级选项
Default ||| 默认
Applies ||| 生效时机
Key ||| 变量名
The game draws ||| 游戏渲染
Upscaled to ||| 缩放输出
Your display ||| 当前显示器
{0} million pixels drawn per frame. Fewer pixels means higher FPS. ||| 每帧绘制 {0} 百万像素。像素越少，帧率越高。
In-game F10 settings override your launcher choice ||| 游戏内 F10 设置覆盖了启动器的选择
launcher ||| 启动器
Clear F10 override ||| 清除 F10 覆盖
Cleared. The game will use the launcher's choice on the next start. ||| 已清除。下次启动时游戏将使用启动器的设置。
Console profile ||| 主机配置
PS5 Pro look ||| PS5 Pro 画质
Series S (default) ||| Series S（默认）
1920×1080 (default) ||| 1920×1080（默认）
Balanced (58%) ||| 平衡 (58%)
Fit 16:9 (default) ||| 适配 16:9（默认）
On (default) ||| 开启（默认）
Off (default) ||| 关闭（默认）
Game default ||| 游戏默认
HDR brightness ||| HDR 亮度
HDR dark areas ||| HDR 暗部亮度
As they are ||| 保持原样
As they are (default) ||| 保持原样（默认）
A little brighter ||| 略微提亮
Brighter ||| 更亮
Clearly brighter ||| 明显更亮
Much brighter ||| 显著更亮
Very bright ||| 很亮
Brightest ||| 最亮
FSR 4 Lite / MetalFX (default) ||| FSR 4 Lite / MetalFX（默认）
50% (default) ||| 50%（默认）
70% (default) ||| 70%（默认）
Game as its own app ||| 作为独立应用运行
Command-Q quits at once ||| Command-Q 立即退出
Automatic (default) ||| 自动（默认）
4 (default) ||| 4（默认）
Play (default) ||| 播放（默认）
PC (default) ||| PC（默认）
Other controllers natively ||| 原生支持其他手柄
0.15 (default) ||| 0.15（默认）
USB playback (default) ||| USB 播放（默认）
Strong (default) ||| 强（默认）
0 (default) ||| 0（默认）
Standard (default) ||| 标准（默认）
Low memory mode (16 GB) ||| 低内存模式 (16 GB)
DualSense speaker ||| DualSense 扬声器
Runner default ||| 运行器默认
100% (default) ||| 100%（默认）
Game & Runners ||| 游戏与运行器
Updates, language and everyday launcher behavior. ||| 更新、语言和日常启动器行为。
Updates the launcher automatically on startup. ||| 启动时自动更新启动器。
Shows helpful reminders before starting the game. ||| 在启动游戏前显示实用提示。
Separates downloading runner source from building it, so you can inspect code first. ||| 将下载运行器源码与构建分开，方便先检查代码。
Where your game files live, automatic Mac presets and custom GitHub runners. ||| 游戏文件位置、Apple Silicon 自动预设和自定义 GitHub 运行器。
Applies each runner's recommended Apple Silicon defaults automatically. Your own choices always take priority. ||| 自动应用各运行器推荐的 Apple Silicon 默认配置。您的自定义选项始终优先。
Add up to three custom GitHub repositories. Each one gets its own page under Launch. ||| 最多添加三个自定义 GitHub 仓库。每个都会在“启动”下拥有独立页面。
Manual launch arguments and environment variables. Most players only need the settings on each runner's page. ||| 手动启动参数与环境变量。大多数玩家只需使用运行器页面上的设置即可。
Developer build options, manual launch arguments and environment variables. Most players only need the settings on each runner's page. ||| 开发者构建选项、手动启动参数与环境变量。大多数玩家只需使用运行器页面上的设置即可。
Custom folders & tools ||| 自定义文件夹与工具
modified ||| 已更改
Advanced runner settings ||| 高级运行器设置
Extra technical and diagnostic switches for this runner. ||| 此运行器的额外技术与诊断开关。
Steady frame rate ||| 稳定帧率
Generated frames multiplier ||| 帧生成倍率
Redstone on Neural Engine ||| 在神经网络引擎上运行 Redstone
M3/M4 distant tree flicker fix ||| M3/M4 远处树木闪烁修复
GPU-only culling sync ||| 仅 GPU 剔除同步
Frame generation output cap ||| 帧生成输出上限
MetalFX / Redstone (default) ||| MetalFX / Redstone（默认）
2× (default) ||| 2×（默认）
""";
}
