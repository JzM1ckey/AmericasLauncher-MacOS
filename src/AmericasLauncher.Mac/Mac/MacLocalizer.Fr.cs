// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| French text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string FrData = """
# ---- sidebar and window
- New Update available ||| - Nouvelle mise à jour disponible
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
VIctory Halfwave is temporarily removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| VIctory Halfwave est temporairement retiré : son dépôt GitHub a été supprimé. Configurez Jeu rapide avec un autre runner.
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
Only VIctory based runners support this page (VIctory-macOS and Custom Runners built from VIctory). ||| Seuls les runners basés sur VIctory prennent en charge cette page (VIctory-macOS et les runners personnalisés construits à partir de VIctory).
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
, else the  ||| , sinon le 
 by @Sentaxic, else  |||  par @Sentaxic, sinon 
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
""";
}
