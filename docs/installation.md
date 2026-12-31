# Installation

[← Back to the README](../README.md)

This page takes you from an unmodded game to a working mod. No modding experience needed.

**Contents:** [Before you start](#before-you-start) · [1. Find the game folder](#1-find-your-game-folder) · [2. Install BepInEx](#2-install-bepinex-5-x64) · [3. Install the mod](#3-install-the-mod) · [4. Check that it works](#4-check-that-it-works) · [Update](#updating) · [Uninstall](#uninstalling) · [Build from source](#build-from-source)

---

## Before you start

| You need | Details |
|---|---|
| The game | *Battlestar Galactica: Scattered Hopes* on Windows. Tested with version **1.1.3**. |
| BepInEx | Version **5**, **x64** build. Tested with **5.4.23.5**. |
| A text editor | Notepad is enough. |

> [!NOTE]
> **BepInEx** is a widely used mod loader for Unity games. It starts together with the game and loads mods from a folder. This mod is one of those.

Close the game before you change anything in its folder.

## 1. Find your game folder

1. Open Steam and go to your **Library**.
2. Right-click the game.
3. Choose **Manage → Browse local files**.

A window opens. This is the **game folder**. You can tell you are in the right place when you see `BattlestarGalacticaScatteredHopes.exe`.

The default location is:

```
C:\Program Files (x86)\Steam\steamapps\common\BattlestarGalacticaScatteredHopes
```

Keep this window open.

## 2. Install BepInEx 5 (x64)

### Download

1. Open the [BepInEx 5.4.23.5 release page](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5).
2. Scroll to **Assets** and expand it if needed.
3. Download **`BepInEx_win_x64_5.4.23.5.zip`**.

> [!IMPORTANT]
> - Take **x64**, not x86.
> - Take **BepInEx 5**, not BepInEx 6. Version 6 is a pre-release, and this mod is not built for it.
> - Newer 5.4.x releases may exist on the [releases page](https://github.com/BepInEx/BepInEx/releases). This mod has only been tested with 5.4.23.5.

### Extract

Extract the **contents** of the ZIP directly into the game folder.

> [!WARNING]
> Windows' **Extract All** suggests a new subfolder named after the ZIP. That does not work. Change the destination to the game folder itself, or open the ZIP and drag its contents into the game folder.

Afterwards the game folder looks like this (other game files not shown):

```
BattlestarGalacticaScatteredHopes/
├── BattlestarGalacticaScatteredHopes.exe
├── BepInEx/              ← new
├── winhttp.dll           ← new
├── doorstop_config.ini   ← new
├── .doorstop_version     ← new
└── changelog.txt         ← new (BepInEx's changelog)
```

### Start the game once

1. Start the game.
2. Wait for the main menu.
3. Quit the game.

BepInEx has now created its files. Check that these exist:

- `BepInEx\config\BepInEx.cfg`
- `BepInEx\LogOutput.log`

If they are missing, BepInEx did not start. See [BepInEx does not start](troubleshooting.md#bepinex-does-not-start).

The official instructions are in the [BepInEx installation guide](https://docs.bepinex.dev/articles/user_guide/installation/index.html).

## 3. Install the mod

> [!NOTE]
> **[PLACEHOLDER: download link]** There is no public download yet. Until then, [build the mod from source](#build-from-source), which also copies it to the right place.

Extract the contents of `BsgCustomCharacters-<version>.zip` into the game folder, just like BepInEx. If Windows asks, merge the `BepInEx` folders. The result:

```
BepInEx/
└── plugins/
    └── BsgCustomCharacters/
        ├── BsgCustomCharacters.dll
        └── LICENSE.txt
```

The mod creates a `characters` folder **next to the DLL** the first time it runs. That is where your characters go.

## 4. Check that it works

1. Start the game, wait for the main menu, quit.
2. Open `BepInEx\LogOutput.log` in Notepad.
3. Search (<kbd>Ctrl</kbd>+<kbd>F</kbd>) for `BSG Custom Characters`.

You should see lines like these:

```
[Info   :   BepInEx] Loading [BSG Custom Characters 0.1.0]
[Info   :BSG Custom Characters] 0 custom characters loaded from ...\BepInEx\plugins\BsgCustomCharacters\characters
```

`0 custom characters` is correct at this point: you have not added any.

✅ **Done.** Continue with [your first character](first-character.md).

> [!TIP]
> To watch the log live, open `BepInEx\config\BepInEx.cfg`, find the section `[Logging.Console]`, set `Enabled = true` and save. A console window then opens together with the game.

### Linux and Steam Deck

The mod has only been tested on Windows. BepInEx itself needs one extra setting under Proton (a `winhttp` library override), described in the [BepInEx Proton/Wine guide](https://docs.bepinex.dev/articles/advanced/proton_wine.html).

---

## Updating

**The mod:** close the game, extract the new ZIP into the game folder and replace the existing files. Your `characters` folder stays as it is.

**The game:** after a game update, BepInEx stays installed, but the mod may stop working. Check `LogOutput.log` for errors. You can always [remove the mod](#uninstalling) without losing your saves.

## Uninstalling

> [!IMPORTANT]
> Your characters live **inside** the mod folder. Copy `BepInEx\plugins\BsgCustomCharacters\characters` somewhere safe first if you want to keep them.

**Only this mod:** delete the folder `BepInEx\plugins\BsgCustomCharacters`.

**BepInEx and all mods:** delete these from the game folder:

- the `BepInEx` folder
- `winhttp.dll`
- `doorstop_config.ini`
- `.doorstop_version`
- `changelog.txt`

Your saves still load without the mod:

- Crew members keep the names your characters gave them.
- They show one of the game's original portraits again.
- Callsigns disappear.

---

## Build from source

This is for you if there is no download yet, or if you want to change the code.

1. Install [BepInEx](#2-install-bepinex-5-x64) and start the game once. The build uses files from the game folder.
2. Install the [.NET SDK](https://dotnet.microsoft.com/download) (the SDK, not only the runtime). Version 10 is what the mod was built with.
3. Get the source code. **[PLACEHOLDER: repository link]**
4. **Only if the game is not in the default Steam folder:** copy `GamePath.props.example` to `GamePath.props` and put your game folder between the `<GamePath>` tags.
5. Open a terminal in the source folder (the one containing `README.md`) and run:

```powershell
dotnet build src -c Release
```

The build compiles `src\bin\Release\BsgCustomCharacters.dll` and copies it to `BepInEx\plugins\BsgCustomCharacters` in your game folder. Now [check that it works](#4-check-that-it-works).

To also create the ZIP for sharing in the `release` folder, add `-t:PackRelease` to the command.

If the build says `No game with BepInEx found`, the game path is wrong or BepInEx is not installed there.
