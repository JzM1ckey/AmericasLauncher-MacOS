// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| French text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string FrData = """
# ---- sidebar and window
Github Page ||| Page GitHub
Home ||| Accueil
Launch ||| Lancer
Save ||| Sauvegardes
Mods ||| Mods
Soon ||| Bientôt
Coming soon: no Apple Silicon runner loads mods yet ||| Bientôt : aucun runner Apple Silicon ne charge encore de mods
Port Status ||| État du portage
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une mise à jour du launcher est disponible
Questions & Requests?\nClick here ||| Questions et demandes ?\nCliquez ici
# ---- home
Welcome to Americas Launcher ||| Bienvenue dans Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installez un runner, choisissez vos paramètres et lancez votre propre copie du jeu. Le launcher est gratuit et le restera toujours.
Quick Play ||| Jeu rapide
Change Settings, New Setup, Delete Setup ||| Modifier les paramètres, nouvelle configuration, supprimer la configuration
Change Settings ||| Modifier les paramètres
New Setup ||| Nouvelle configuration
Delete Setup ||| Supprimer la configuration
Set Up ||| Configurer
Check Update ||| Vérifier la mise à jour
Build ||| Compiler
▶  Play ||| ▶  Jouer
Planned / Future Updates ||| Mises à jour prévues
•  More Apple Silicon runners as they become playable on a Mac. ||| •  D'autres runners Apple Silicon dès qu'ils seront jouables sur Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Les mods, dès qu'un runner Apple Silicon pourra les charger.
Release Notes ||| Notes de version
Setup saved. Press Check Update. ||| Configuration enregistrée. Appuyez sur Vérifier la mise à jour.
Checking... ||| Vérification...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ce runner personnalisé n'a pas encore d'URL GitHub. Utilisez l'engrenage > Modifier les paramètres.
Up to date. ||| À jour.
A new version is available. Press Update. ||| Une nouvelle version est disponible. Appuyez sur Mettre à jour.
Not installed yet. Press Update to download it, then Build. ||| Pas encore installé. Appuyez sur Mettre à jour pour le télécharger, puis sur Compiler.
Could not check (offline or git missing). ||| Vérification impossible (hors ligne ou git absent).
Could not check: {0} ||| Vérification impossible : {0}
Runner: {0}. Check Update, Build, then Play. ||| Runner : {0}. Vérifier la mise à jour, Compiler, puis Jouer.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Configurez une seule fois : choisissez un runner (MacBox GDK est recommandé) et ses paramètres. Ensuite, il suffit de Vérifier la mise à jour, Compiler et Jouer.
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| Ce runner a été retiré : son dépôt GitHub a été supprimé. Configurez Jeu rapide avec un autre runner.
Update ||| Mettre à jour
Save and finish setup ||| Enregistrer et terminer la configuration
Save and close ||| Enregistrer et fermer
# ---- launch
Before you launch ||| Avant de lancer
Before the game starts: ||| Avant le démarrage du jeu :
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Attention : sur un Mac de 16 Go, BareMetalVI ne fait pas encore tenir le monde ouvert en mémoire. Le GPU manque de mémoire pendant le chargement du monde, et macOS peut redémarrer tout le Mac (kernel panic). Enregistrez d'abord votre travail dans les autres apps.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • Le premier démarrage compile les shaders du jeu et peut prendre plusieurs minutes. Les suivants sont plus rapides.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'option Xbox Series S / X ne fonctionne pas avec certains runners. En cas d'écran noir ou de plantage, essayez l'autre version Xbox Series.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Les réglages recommandés de chaque runner sont conseillés. Vous les voyez, avec leur effet, dans Réglages.
Start the game now? ||| Lancer le jeu maintenant ?
Launch options for this runner ||| Options de lancement de ce runner
Rename this Custom Runner ||| Renommer ce runner personnalisé
Runner Status ||| État du runner
Please select a runner ||| Veuillez choisir un runner
Runner Settings ||| Paramètres du runner
Upscaler: Game ||| Upscaler : jeu
↻  Update Source ||| ↻  Mettre à jour la source
Download or update the runner's source with git. Nothing is built or run. ||| Télécharger ou mettre à jour la source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
▶  Launch Game ||| ▶  Lancer le jeu
■  Stop Game ||| ■  Arrêter le jeu
⏱  Benchmark ||| ⏱  Benchmark
⚙  Build ||| ⚙  Compiler
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Lance le benchmark du runner : le jeu passe ses menus tout seul, reste immobile, mesure 120 images du monde après 60 images de préchauffage puis se ferme. Environ 7 minutes sur un M1 Pro de 16 Go. Les résultats sont enregistrés dans Application Support/AmericasLauncher/bench.
Emulator version: - ||| Version de l'émulateur : -
Emulator version: not installed ||| Version de l'émulateur : non installé
Emulator version: {0} ||| Version de l'émulateur : {0}
Source: {0} · not built yet ||| Source : {0} · pas encore compilée
Source: {0} · built: {1} ||| Source : {0} · compilée : {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Le dossier du jeu et l'exe du jeu ne sont pas choisis. Choisissez-les dans les Paramètres.
Click 'Update Source', then 'Build' first. ||| Cliquez d'abord sur « Mettre à jour la source », puis sur « Compiler ».
Click 'Install / Update' first. ||| Cliquez d'abord sur « Installer / Mettre à jour ».
Send ||| Envoyer
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et OFF pour ce runner.
This runner has no console selection. ||| Ce runner n'a pas de choix de console.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Cliquez pour passer entre les upscalers de ce runner : celui du jeu, AMD FSR ou Off. Aucun runner Mac ne propose encore MetalFX.
This runner has no upscaler choice. ||| Ce runner n'a pas de choix d'upscaler.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Jaune : nouvelle source disponible (Mettre à jour la source), ou téléchargée mais pas encore compilée (Compiler).
Yellow: Runner is installed, but an update is available. ||| Jaune : le runner est installé, mais une mise à jour est disponible.
Black: Runner is not built yet. ||| Noir : le runner n'est pas encore compilé.
Black: Runner is not installed yet. ||| Noir : le runner n'est pas encore installé.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| Seuls les runners basés sur VIctory prennent en charge cette page (les runners personnalisés construits à partir de VIctory).
Save folder ||| Dossier des sauvegardes
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Trouvé automatiquement dans le préfixe Wine du runner : drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Chaque runner garde ses propres sauvegardes. Le dossier ne peut pas être changé ici.
Open save folder ||| Ouvrir le dossier des sauvegardes
Refresh ||| Actualiser
Runner: none installed yet. ||| Runner : aucun installé pour l'instant.
Runner: {0} ||| Runner : {0}
Could not open the folder: {0} ||| Impossible d'ouvrir le dossier : {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Installez un runner basé sur VIctory et lancez le jeu une fois ; le dossier est créé automatiquement.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Jouez avec ce runner et sauvegardez une fois ; le dossier est créé automatiquement.
# ---- port status
Data:  ||| Données : 
, else  |||, sinon 
Loading... ||| Chargement...
Overall progress · closest effort to playable ||| Progression globale · le projet le plus proche d'être jouable
Top 3 avg: --% ||| Moy. top 3 : --%
Top 3 avg: {0}% · Reached: {1} ||| Moy. top 3 : {0}% · Atteint : {1}
✓ Reached ||| ✓ Atteint
Pending ||| En attente
Story progress ||| Progression de l'histoire
Rendering ||| Rendu
Performance ||| Performances
Stability ||| Stabilité
Mac runners ||| Runners Mac
What changed ||| Ce qui a changé
Click any runner to open its GitHub repository in your browser. ||| Cliquez sur un runner pour ouvrir son dépôt GitHub dans votre navigateur.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Dépôt bloqué (DMCA) : une copie installée se lance, les mises à jour échouent
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Les runners peuvent être retirés de GitHub à tout moment (par exemple par des demandes DMCA), et beaucoup l'ont déjà été. Un runner de cette liste peut cesser de se télécharger ou de se mettre à jour sans prévenir ; gardez une copie de celui qui fonctionne pour vous.
Open GitHub ↗ ||| Ouvrir GitHub ↗
Failed to load: {0} ||| Échec du chargement : {0}
Updated ||| Mis à jour
Updated: {0} ||| Mis à jour : {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configurez le dossier du jeu, le chemin de l'exécutable, le stockage et les mises à jour du launcher.
Check for Updates ||| Rechercher des mises à jour
Auto Update: OFF ||| Mise à jour auto : OFF
Auto Update: ON ||| Mise à jour auto : ON
On: a new version is installed as soon as the launcher opens. ||| Activé : une nouvelle version est installée dès l'ouverture du launcher.
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Open Release ||| Ouvrir la version
Checking for updates... ||| Recherche de mises à jour...
You are up to date (v{0}). ||| Vous êtes à jour (v{0}).
Update available: {0} (current: v{1}). ||| Mise à jour disponible : {0} (actuelle : v{1}).
Could not check for updates: {0} ||| Impossible de rechercher les mises à jour : {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Mise à jour {0} trouvée, mais le launcher ne tourne pas depuis son application, il ne peut donc pas se remplacer.
Update {0} found, but its download is not ready yet. ||| Mise à jour {0} trouvée, mais son téléchargement n'est pas encore prêt.
Updating to {0}... the launcher restarts by itself. ||| Mise à jour vers {0}... le launcher redémarre tout seul.
Updating to {0}: {1} ||| Mise à jour vers {0} : {1}
Update failed: {0} ||| Échec de la mise à jour : {0}
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
Custom Runners ||| Runners personnalisés
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trois emplacements pour vos propres runners. Saisissez l'URL du dépôt GitHub sans .git à la fin. Exemple : https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Runner personnalisé 1
2. Custom Runner 2 ||| 2. Runner personnalisé 2
3. Custom Runner 3 ||| 3. Runner personnalisé 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Effacé. Les boutons de ce runner personnalisé sont désactivés tant qu'aucune URL GitHub n'est définie.
Saved: {0} ||| Enregistré : {0}
Recommended Settings ||| Paramètres recommandés
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| Le projet de chaque runner recommande des paramètres pour lancer le jeu. Ils sont appliqués à chaque lancement. Vos propres options de lancement ci-dessous l'emportent sur eux. Sur Apple Silicon, les recommandations générales du runner sont utilisées.
Recommended settings: ON ||| Paramètres recommandés : ON
Recommended settings: OFF ||| Paramètres recommandés : OFF
Experimental Patches ||| Patchs expérimentaux
Changes to the runner's own code for testing, off by default: runners run as published. A patch is put on the runner's source when you turn it on and taken off when you turn it off; press Build on the Launch page afterwards. While a patch is on, its variables are passed at launch; your own Launch Options below win over them. ||| Des modifications du code du runner pour les tests, désactivées par défaut : les runners tournent tels qu'ils sont publiés. Un patch est appliqué au code du runner quand vous l'activez et retiré quand vous le désactivez ; appuyez ensuite sur Compiler dans la page Lancement. Tant qu'un patch est activé, ses variables sont passées au lancement ; vos propres options de lancement ci-dessous l'emportent sur elles.
This runner has no experimental patches. ||| Ce runner n'a pas de patchs expérimentaux.
Patch: ON ||| Patch : ACTIVÉ
Patch: OFF ||| Patch : DÉSACTIVÉ
Game Settings (F10 menu) ||| Réglages du jeu (menu F10)
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. ||| Les options du menu de réglages du runner par-dessus le jeu (F10, ou fn+F10 sur un clavier Mac). Elles sont enregistrées dans le même settings.ini que le menu : ce que vous choisissez ici est ce avec quoi le jeu démarre, et un changement fait dans le menu apparaît ici la fois suivante. « default » laisse le choix du runner.
This runner has no settings menu. ||| Ce runner n'a pas de menu de réglages.
Memory profile (GB) ||| Profil mémoire (Go)
auto picks by this Mac's memory. 16 squeezes the most (smaller stream budget, top texture levels left out); 18 and 24 give the game more. ||| auto choisit selon la mémoire de ce Mac. 16 serre le plus (budget de streaming plus petit, niveaux de texture les plus fins omis) ; 18 et 24 donnent plus au jeu.
Resolution ||| Résolution
Frame-rate cap ||| Limite d'images
Upscaler mode ||| Mode de mise à l'échelle
Upscaler (MetalFX) ||| Mise à l'échelle (MetalFX)
Frame generation ||| Génération d'images
FG motion clean-up ||| Nettoyage du mouvement (FG)
Window scaling ||| Mise à l'échelle de la fenêtre
Frame-rate counter ||| Compteur d'images
What it does: ||| Ce qu'il fait :
When to turn it on: ||| Quand l'activer :
Variables passed while it is on: ||| Variables passées tant qu'il est activé :
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| Les render targets sont créés sur la mémoire du jeu lui-même, comme sur la console, au lieu d'une mémoire à eux.
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| Laisse hors de la mémoire GPU les 3 niveaux les plus fins des grandes textures échantillonnées (jusqu'à 4). Chaque niveau laissé de côté économise environ 3/4 d'une telle texture ; les textures vues de près sont plus floues.
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| Le plus petit côté de texture (en pixels) auquel MACBOX_TEXTURE_DROP_TOP_MIP s'applique ; sans elle, 1024.
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| Les textures privées reçoivent une mémoire de leur taille exacte au lieu de tas partagés, et les tas intermédiaires font 64 Mo : aucun tas à moitié vide ne retient de mémoire.
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| Les render targets que le jeu assemble à partir de morceaux de 64 Ko dispersés vont aussi sur sa mémoire, disposés linéairement.
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| Réunit les morceaux voisins de 64 Ko de la mémoire du jeu pour que plus de render targets y tiennent (environ 220 Mo). Si le jeu plante toujours au même endroit, mettez 0.
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| Les copies de calcul des tampons de profondeur vont aussi sur la mémoire du jeu (environ 77 Mo).
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| Le budget du jeu pour les textures et la géométrie en streaming, en Mo (3977 sur la console). Moins économise de la mémoire, mais murs et détails peuvent arriver tard ou pas du tout ; en dessous d'environ 1600 le monde ne se charge pas.
The size the game renders its frame at. ||| La taille à laquelle le jeu rend son image.
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| Garde au plus 32 Mo de textures que rien n'utilise pour les réutiliser, et les libère après 30 images.
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| Garde les conteneurs de shaders du jeu sur le disque jusqu'à ce qu'ils servent, pour que la mémoire du runner reste stable au lieu de grossir.
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| Les shaders marquent les textures qu'ils lisent, pour que les textures vides jusqu'à leur première utilisation soient créées. Sans cela, l'écran peut devenir blanc et les cinématiques s'arrêter.
Shaders mark the memory pages they write, so their results go back to the game. ||| Les shaders marquent les pages de mémoire où ils écrivent, pour que leurs résultats reviennent au jeu.
Fits the game into a 16 GB Mac: render targets and depth copies over the game's own memory as on the console, a smaller stream pool, 1280x720 rendering, the finest levels of large textures left out, a cap on unused textures and exact-size texture heaps. GPU memory the game has not touched for a while is let go in 32 MB pieces so macOS can compress it (about 1.5 GB less wired memory). Each part is set by its variable below. Made for MacBox 5558f45 (December 5, 2026); a newer MacBox may not take it. ||| Fait tenir le jeu sur un Mac de 16 Go : render targets et copies de profondeur sur la mémoire du jeu lui-même, comme sur la console, un pool de streaming plus petit, un rendu en 1280x720, sans les niveaux les plus fins des grandes textures, un plafond pour les textures inutilisées et des tas de textures à la taille exacte. La mémoire GPU que le jeu n'a pas touchée depuis un moment est rendue par morceaux de 32 Mo pour que macOS puisse la compresser (environ 1,5 Go de mémoire verrouillée en moins). Chaque partie est réglée par sa variable ci-dessous. Fait pour MacBox 5558f45 (5 décembre 2026) ; un MacBox plus récent peut ne pas l'accepter.
On a 16 GB Mac, when the game runs out of GPU memory ("Insufficient Memory" in the log) or macOS slows down and freezes as the world loads. A 16 GB M1 Pro played about 23 minutes with a 2500 MB stream budget, other apps closed and macOS's wired memory limits raised (see the README); with apps open, set MACBOX_STREAM_BUDGET_MB to 2000-2200. On 18 GB or more use the 18 GB memory patch instead: this one writes render targets over the game's own memory, which can corrupt it in dense scenes. Not needed on 32 GB or more. ||| Sur un Mac de 16 Go, quand le jeu manque de mémoire GPU (« Insufficient Memory » dans le journal) ou que macOS ralentit et se fige au chargement du monde. Un M1 Pro de 16 Go a joué environ 23 minutes avec un budget de streaming de 2500 Mo, les autres apps fermées et les limites de mémoire verrouillée de macOS relevées (voir le README) ; avec des apps ouvertes, mettez MACBOX_STREAM_BUDGET_MB à 2000-2200. Avec 18 Go ou plus, utilisez plutôt le patch 18 Go : celui-ci écrit les render targets par-dessus la mémoire du jeu, ce qui peut la corrompre dans les scènes chargées. Inutile à partir de 32 Go.
16 GB memory ||| Mémoire 16 Go
M1 flat colours fix ||| Correctif des couleurs unies sur M1
Turns off two of Apple's Metal Shader Converter compatibility flags (8, LOD bias, and 0x100) on Apple 7 GPUs (M1, M1 Pro, Max and Ultra), as MacBox already does for 0x100 on Apple 8 and 9. With them an M1 Pro drew the picture as flat colours. The shader cache is kept apart for the new flags, so the first start compiles shaders again. ||| Désactive deux options de compatibilité du Metal Shader Converter d'Apple (8, LOD bias, et 0x100) sur les GPU Apple 7 (M1, M1 Pro, Max et Ultra), comme MacBox le fait déjà pour 0x100 sur Apple 8 et 9. Avec elles, un M1 Pro dessinait l'image en couleurs unies. Le cache de shaders est séparé pour les nouvelles options, donc le premier lancement recompile les shaders.
On an M1 Mac when the picture is only flat coloured areas. Newer Macs are not changed by it. Set MACBOX_METAL_EXTRA_FLAGS=1 in Launch Options to get the flags back without taking the patch off. ||| Sur un Mac M1 quand l'image n'est faite que de zones de couleurs unies. Les Mac plus récents ne sont pas modifiés. Mettez MACBOX_METAL_EXTRA_FLAGS=1 dans les options de lancement pour retrouver les options sans retirer le patch.
This runner has no recommended settings. ||| Ce runner n'a pas de paramètres recommandés.
Launch Options ||| Options de lancement
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Paramètres supplémentaires pour chaque runner. Utilisés à chaque démarrage. Enregistrés automatiquement.
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTS SUPPLÉMENTAIRES
Added after the runner's own arguments, e.g. --console series-s ||| Ajoutés après les arguments du runner, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES D'ENVIRONNEMENT
Name ||| Nom
Value ||| Valeur
Remove ||| Retirer
None yet. Add one, or paste a list of NAME=value lines. ||| Aucune pour l'instant. Ajoutez-en une, ou collez une liste de lignes NOM=valeur.
+ Add ||| + Ajouter
Add a variable ||| Ajouter une variable
Paste list ||| Coller la liste
Add NAME=value lines from the clipboard ||| Ajouter des lignes NOM=valeur depuis le presse-papiers
Copy list ||| Copier la liste
Copy these variables as NAME=value lines ||| Copier ces variables en lignes NOM=valeur
Remove all ||| Tout retirer
Remove every variable for this runner ||| Retirer toutes les variables de ce runner
Storage & Cache ||| Stockage et cache
Cool Start (Reset) ||| Cool Start (réinitialiser)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Supprimer tous les runners, le cache et les fichiers locaux d'Americas Launcher pour repartir de zéro
Clear All Caches ||| Vider tous les caches
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Supprimer le cache de shaders et de pipelines de tous les runners. Les runners, le titre traduit et les sauvegardes sont conservés
There are no caches to clear. ||| Il n'y a aucun cache à vider.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| Supprimer {0} de caches ?\n\n{1}\n\nFermez d'abord le jeu. Les runners, le titre traduit et les sauvegardes sont conservés. Au prochain lancement, les shaders seront recompilés : le jeu sera lent pendant un moment.
Cleared {0} of caches. Could not delete:\n{1} ||| {0} de caches supprimés. Impossible de supprimer :\n{1}
Cleared {0} of caches. ||| {0} de caches supprimés.
Refresh Sizes ||| Actualiser les tailles
Custom Directories ||| Dossiers personnalisés
Runners Folder ||| Dossier des runners
Browse... ||| Parcourir...
Reset ||| Réinitialiser
Pipeline Cache ||| Cache de pipelines
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| Le dossier contenant amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| Le .dmg Game Porting Toolkit d'Apple, nécessaire à la première installation d'un runner Mac
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Supprimer le cache
Installed Runners ||| Runners installés
Delete ||| Supprimer
Review Before Build: OFF ||| Vérifier avant de compiler : OFF
Review Before Build: ON ||| Vérifier avant de compiler : ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Sépare Installer / Mettre à jour en Mettre à jour la source (télécharge le runner avec git, ne compile et ne lance rien) et Compiler (compile la source téléchargée sans la mettre à jour), pour vérifier le nouveau code d'un runner avant de le compiler.
# ---- dialogs
No ||| Non
OK ||| OK
Yes ||| Oui
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| Mise à jour disponible
Folders ||| Dossiers
New ||| Nouveau
Buy me a coffee ||| Offrez-moi un café
Quit ||| Quitter
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| Le dossier où chaque runner est téléchargé et compilé. Ajouter un dossier local utilise une copie que vous avez déjà (git checkout) ; Déplacer le dossier déplace le runner ailleurs, par exemple sur un autre disque. Les chemins ne peuvent pas contenir d'espaces : la compilation de Wine échoue avec eux.
Folder: {0} ||| Dossier : {0}
Folder not found ||| Dossier introuvable
Local folder (linked from the runners folder) ||| Dossier local (lié depuis le dossier des runners)
Not installed ||| Non installé
Downloaded, not built ||| Téléchargé, non compilé
Build: {0} ||| Build : {0}
Add local folder ||| Ajouter un dossier local
Move folder ||| Déplacer le dossier
Open folder ||| Ouvrir le dossier
A folder is being moved. ||| Un dossier est en cours de déplacement.
Wait until the install or update ends. ||| Attendez la fin de l'installation ou de la mise à jour.
Stop the game first. ||| Arrêtez d'abord le jeu.
Choose the folder with {0} ||| Choisissez le dossier de {0}
Choose where to move {0} ||| Choisissez où déplacer {0}
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| Le chemin contient un espace. La compilation de Wine échoue avec des espaces : choisissez ou renommez un dossier sans espace.
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| Ce dossier n'est pas un git checkout, la mise à jour ne pourra donc pas le vérifier. L'utiliser quand même ?
The runner's current folder is kept, renamed to {0}. Continue? ||| Le dossier actuel du runner est conservé, renommé en {0}. Continuer ?
Could not use the folder: {0} ||| Impossible d'utiliser le dossier : {0}
{0} already exists. Remove it or pick another folder. ||| {0} existe déjà. Supprimez-le ou choisissez un autre dossier.
Could not move the folder: {0} ||| Impossible de déplacer le dossier : {0}
Launcher Language ||| Langue du lanceur
Show Pre-launch Tips: ON ||| Conseils avant lancement : ACTIVÉ
Show Pre-launch Tips: OFF ||| Conseils avant lancement : DÉSACTIVÉ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Affiche les conseils avant le lancement du jeu. Désactivez-le pour passer cette fenêtre ; vous pouvez le réactiver ici à tout moment.
18 GB memory (stable) ||| Mémoire 18 Go (stable)
The 16 GB memory patch without the parts that write over the game's own memory: render targets and depth copies get memory of their own, nothing is joined, and memory the game has not touched stays in place. It keeps the smaller stream pool, 1280x720 rendering, the texture savings and the shaders' marks. It needs about 1-1.5 GB more memory than the 16 GB patch. The two memory patches are the same code, so only one of them can be on. ||| Le patch 16 Go sans les parties qui écrivent par-dessus la mémoire du jeu : les render targets et les copies de profondeur ont leur propre mémoire, rien n'est joint, et la mémoire que le jeu n'a pas touchée depuis un moment reste en place. Il garde le pool de streaming réduit, le rendu en 1280x720, les économies de textures et les marques des shaders. Il demande environ 1 à 1,5 Go de mémoire de plus que le patch 16 Go. Les deux patchs mémoire sont le même code : un seul peut être activé.
On a Mac with 18 GB or more, when the 16 GB patch freezes or crashes in dense scenes (a GPU page fault in the log). An 18 GB M3 Pro went through the dense prison scene with these settings: about 24,000 frames, no GPU errors, 10-30 fps. On a 16 GB Mac it runs out of GPU memory within minutes at a 2200 MB stream budget: use the 16 GB patch there. ||| Sur un Mac de 18 Go ou plus, quand le patch 16 Go fige ou plante le jeu dans les scènes chargées (un GPU page fault dans le journal). Un M3 Pro de 18 Go a passé la scène chargée de la prison avec ces réglages : environ 24 000 images, aucune erreur GPU, 10-30 fps. Sur un Mac de 16 Go, avec un budget de streaming de 2200 Mo, il manque de mémoire GPU en quelques minutes : utilisez-y le patch 16 Go.
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| Les render targets ont leur propre mémoire au lieu de celle du jeu (environ 1 Go de mémoire en plus).
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| Les render targets ne sont pas posés sur des morceaux épars de la mémoire du jeu : lors des tests, cela écrasait les données du jeu.
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| Les morceaux de mémoire du jeu ne sont pas joints pour les render targets : lors des tests, le jeu lisait alors des données invalides et plantait.
The compute copies of depth buffers get memory of their own. ||| Les copies de calcul des tampons de profondeur ont leur propre mémoire.
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| La mémoire GPU que le jeu n'a pas touchée depuis un moment reste en place, comme lors du test réussi.
""";
}
