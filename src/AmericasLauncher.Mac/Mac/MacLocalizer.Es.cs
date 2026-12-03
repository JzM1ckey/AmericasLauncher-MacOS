// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string EsData = """
# ---- sidebar and window
- New Update available ||| - Nueva actualización disponible
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Partidas
Mods ||| Mods
Soon ||| Pronto
Coming soon: no Apple Silicon runner loads mods yet ||| Próximamente: ningún runner para Apple Silicon carga mods todavía
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una actualización del launcher disponible
Questions & Requests?\nClick here ||| ¿Preguntas y sugerencias?\nHaz clic aquí
# ---- home
Welcome to Americas Launcher ||| Bienvenido a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratis y siempre lo será.
Quick Play ||| Juego rápido
Change Settings, New Setup, Delete Setup ||| Cambiar ajustes, nueva configuración, eliminar configuración
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Set Up ||| Configurar
Check Update ||| Buscar actualización
Build ||| Compilar
▶  Play ||| ▶  Jugar
Planned / Future Updates ||| Actualizaciones previstas
•  More Apple Silicon runners as they become playable on a Mac. ||| •  Más runners para Apple Silicon cuando se puedan jugar en un Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Mods, cuando un runner para Apple Silicon los cargue.
Release Notes ||| Notas de la versión
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
Checking... ||| Comprobando...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Up to date. ||| Al día.
A new version is available. Press Update. ||| Hay una nueva versión disponible. Pulsa Actualizar.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner (se recomienda MacBox GDK) y sus ajustes. Después solo es Buscar actualización, Compilar y Jugar.
VIctory Halfwave is temporarily removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| VIctory Halfwave se ha retirado temporalmente: su repositorio de GitHub fue eliminado. Configura Juego rápido con otro runner.
Update ||| Actualizar
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
# ---- launch
Before you launch ||| Antes de iniciar
Before the game starts: ||| Antes de que empiece el juego:
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Aviso: en un Mac de 16 GB, BareMetalVI todavía no cabe el mundo abierto en memoria. La GPU se queda sin memoria al cargar el mundo y macOS puede reiniciar todo el Mac (kernel panic). Guarda antes tu trabajo en otras apps.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • El primer inicio compila los shaders del juego y puede tardar varios minutos. Los siguientes son más rápidos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • La opción Xbox Series S / X no funciona con algunos runners. Si ves una pantalla negra o el juego se cierra, prueba la otra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Se aconsejan los ajustes recomendados de cada runner. Puedes verlos, y lo que hacen, en Ajustes.
Start the game now? ||| ¿Iniciar el juego ahora?
Launch options for this runner ||| Opciones de lanzamiento de este runner
Rename this Custom Runner ||| Renombrar este runner personalizado
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
Upscaler: Game ||| Escalador: juego
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
▶  Launch Game ||| ▶  Iniciar juego
■  Stop Game ||| ■  Detener juego
⏱  Benchmark ||| ⏱  Benchmark
⚙  Build ||| ⚙  Compilar
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Ejecuta el benchmark propio del runner: el juego pasa sus menús solo, se queda quieto, mide 120 fotogramas del mundo tras 60 de calentamiento y se cierra. Unos 7 minutos en un M1 Pro de 16 GB. Los resultados se guardan en Application Support/AmericasLauncher/bench.
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| No se han elegido la carpeta ni el exe del juego. Elígelos en Ajustes.
Click 'Update Source', then 'Build' first. ||| Primero pulsa «Actualizar código» y luego «Compilar».
Click 'Install / Update' first. ||| Primero pulsa «Instalar / Actualizar».
Send ||| Enviar
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y OFF para este runner.
This runner has no console selection. ||| Este runner no tiene selección de consola.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Haz clic para alternar el escalador de este runner: el del juego, AMD FSR u Off. Ningún runner para Mac ofrece MetalFX todavía.
This runner has no upscaler choice. ||| Este runner no tiene opción de escalador.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo (Actualizar código), o está descargado pero aún sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (VIctory-macOS and Custom Runners built from VIctory). ||| Solo los runners basados en VIctory admiten esta página (VIctory-macOS y los runners personalizados hechos a partir de VIctory).
Save folder ||| Carpeta de partidas
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Se encuentra automáticamente en el prefijo de Wine del runner: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Cada runner guarda sus propias partidas. La carpeta no se puede cambiar aquí.
Open save folder ||| Abrir carpeta de partidas
Refresh ||| Recargar
Runner: none installed yet. ||| Runner: ninguno instalado todavía.
Runner: {0} ||| Runner: {0}
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala un runner basado en VIctory y ejecuta el juego una vez; la carpeta se crea automáticamente.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Aún no hay carpeta de partidas. Juega con este runner y guarda una vez; la carpeta se crea automáticamente.
# ---- port status
Data:  ||| Datos: 
, else the  ||| , si no el 
 by @Sentaxic, else  |||  de @Sentaxic, si no 
Loading... ||| Cargando...
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cerca de ser jugable
Top 3 avg: --% ||| Media top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media top 3: {0}% · Alcanzado: {1}
✓ Reached ||| ✓ Alcanzado
Pending ||| Pendiente
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
Mac runners ||| Runners para Mac
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Repositorio bloqueado (DMCA): una copia instalada se inicia, las actualizaciones fallan
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Los runners pueden ser retirados de GitHub en cualquier momento (por ejemplo, por solicitudes DMCA), y muchos ya lo han sido. Un runner de esta lista puede dejar de descargarse o actualizarse sin aviso; guarda una copia del que te funcione.
Open GitHub ↗ ||| Abrir GitHub ↗
Failed to load: {0} ||| Error al cargar: {0}
Updated ||| Actualizado
Updated: {0} ||| Actualizado: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: OFF
Auto Update: ON ||| Actualización automática: ON
On: a new version is installed as soon as the launcher opens. ||| Activado: la nueva versión se instala en cuanto se abre el launcher.
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Open Release ||| Abrir versión
Checking for updates... ||| Buscando actualizaciones...
You are up to date (v{0}). ||| Tienes la última versión (v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudieron buscar actualizaciones: {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Se encontró la actualización {0}, pero el launcher no se ejecuta desde su app, así que no puede reemplazarse.
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Update failed: {0} ||| Error al actualizar: {0}
Game Folder ||| Carpeta del juego
Select Game Folder ||| Elegir carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Elegir exe del juego
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres espacios para tus propios runners. Escribe la URL del repositorio de GitHub sin .git al final. Ejemplo: https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Borrado. Los botones de este runner personalizado están desactivados hasta que se indique una URL de GitHub.
Saved: {0} ||| Guardado: {0}
Recommended Settings ||| Ajustes recomendados
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| El proyecto de cada runner recomienda ajustes para ejecutar el juego. Se aplican en cada lanzamiento. Tus propias opciones de lanzamiento de abajo tienen prioridad. En Apple Silicon se usan las recomendaciones generales del runner.
Recommended settings: ON ||| Ajustes recomendados: ON
Recommended settings: OFF ||| Ajustes recomendados: OFF
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Launch Options ||| Opciones de lanzamiento
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Ajustes adicionales para cada runner. Se usan cada vez que se inicia. Se guardan automáticamente.
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden tras los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Ninguna todavía. Añade una o pega una lista de líneas NOMBRE=valor.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añadir líneas NOMBRE=valor desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copiar estas variables como líneas NOMBRE=valor
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quitar todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Cool Start (Reset) ||| Cool Start (restablecer)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Eliminar todos los runners, la caché y los archivos locales de Americas Launcher para empezar de cero
Clear All Caches ||| Borrar todas las cachés
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Eliminar la caché de shaders y pipelines de todos los runners. Se conservan los runners, el título traducido y las partidas guardadas
There are no caches to clear. ||| No hay cachés que borrar.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| ¿Eliminar {0} de cachés?\n\n{1}\n\nCierra primero el juego. Se conservan los runners, el título traducido y las partidas guardadas. En el próximo inicio los shaders se compilarán de nuevo, así que irá lento durante un rato.
Cleared {0} of caches. Could not delete:\n{1} ||| Se borraron {0} de cachés. No se pudo eliminar:\n{1}
Cleared {0} of caches. ||| Se borraron {0} de cachés.
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| La carpeta con amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| El .dmg de Game Porting Toolkit de Apple, necesario para la primera instalación de un runner para Mac
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: OFF
Review Before Build: ON ||| Revisar antes de compilar: ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
# ---- dialogs
No ||| No
OK ||| OK
Yes ||| Sí
""";
}
