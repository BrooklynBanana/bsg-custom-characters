# BSG Custom Characters

<p align="center">
  <img src="https://img.shields.io/badge/game-1.1.3-1f6feb" alt="Game version 1.1.3">
  <img src="https://img.shields.io/badge/BepInEx-5_x64-orange" alt="BepInEx 5 x64">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green" alt="License: MIT"></a>
</p>

**Decide who's a survivor.** A mod for *Battlestar Galactica: Scattered Hopes* that turns newly created crew members into characters you made: portrait, facial expressions, miniature, name and callsign.

No code needed. A character is a folder with a picture and a small text file.

> [!NOTE]
> Unofficial fan mod, not affiliated with or endorsed by the developers or rights holders.

**⬇️ Download the latest version:** [GitHub](https://github.com/BrooklynBanana/bsg-custom-characters/releases/latest) or [Nexus Mods](https://www.nexusmods.com/battlestargalacticascatteredhopes/mods/7)

![Two custom characters talking to each other in the game](docs/images/dialogue.jpg)

## ✨ Features

- Choose your own **XO**, **CAG** and **chief technician**
- Fill a **recruit pool** for everyone who joins later
- Four **expressions**: neutral, anger, smile, worried
- Optional **outfits** for each of the nine occupations
- Own **names and callsigns**
- Saves still load if you remove the mod

## 📋 Requirements

|  |  |
| --- | --- |
| Game | *Battlestar Galactica: Scattered Hopes* on Windows, tested with **1.1.3** |
| Mod loader | [BepInEx 5](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) **x64**, tested with **5.4.23.5** |

## 🚀 Quick start

1. **Install BepInEx:** extract `BepInEx_win_x64_5.4.23.5.zip` into the game folder, start the game once, quit.
2. **Install the mod:** extract `BsgCustomCharacters-<version>.zip`, or the version `-with-examples`, into the game folder too, start the game once, quit.
3. **Add a character:** create `characters\kira-vance\` next to the DLL with a `neutral.png` and this `character.json`:

   ```json
   {
     "firstName": "Kira",
     "lastName": "Vance",
     "callsign": "Pixel",
     "pronoun": "She",
     "roles": ["CAG"]
   }
   ```

4. **Start a new run.** Say hello to your CAG.

New to modding? Follow the detailed [installation guide](docs/installation.md), then [your first character](docs/first-character.md).

## 🎭 Example characters

The download is available with and without four ready-made recruits. With them, they can join your crew right away:

![The four example characters in the crew view](docs/images/examples.jpg)

| Character | Shows |
| --- | --- |
| Seraphina "Babygirl" Rockford | an outfit for each of the nine occupations |
| Tavius "Cannonball" Washington | only three occupations: Enforcer, Officer, Pilot |
| Haru "Chef" Aizawa | only two occupations: Medic, Scientist |
| Donald "The Clown" McRonald | one look for every occupation |

Don't want one of them? Set `"enabled": false` in its `character.json`.

## 📚 Documentation

| Guide | What is in it |
| --- | --- |
| [Installation](docs/installation.md) | BepInEx and mod, check, update, uninstall, build from source |
| [Your first character](docs/first-character.md) | Step by step from empty folder to new run |
| [Main roles and recruits](docs/roles-and-recruits.md) | Who gets which position |
| [Outfits per occupation](docs/outfits.md) | One look or several, and the mixed cases |
| [Creating images](docs/creating-images.md) | Format, expressions, poses, AI prompts |
| [Reference](docs/reference.md) | Every field and file |
| [Troubleshooting](docs/troubleshooting.md) | Log messages and common problems |
| [FAQ](docs/faq.md) | Short answers |

## 🧩 How it works

The `roles` field sorts every character into one of two **strictly separate** groups:

| Group | `roles` | Used for |
| --- | --- | --- |
| Main role | `XO`, `CAG`, `ChiefTech` | that position at the start of a run |
| Recruit pool | empty | everyone who joins later |

| Main role | Position | Occupation |
| --- | --- | --- |
| `XO` | Executive officer | Officer |
| `CAG` | Commander of the fighter squadrons | Pilot |
| `ChiefTech` | Chief technician | Engineer |

**The nine occupations:** `Cleric` · `Diplomat` · `Enforcer` · `Engineer` · `Medic` · `Officer` · `Pilot` · `Scientist` · `Spy`

A character with plain images can join with any of them. A character with outfit folders such as `Medic/` joins only with those. [More on outfits](docs/outfits.md).

If no character fits, you get the game's own crew member.

## 💡 Good to know

> [!IMPORTANT]
> Restart the game after every change to your characters. Crew you already have is not replaced.

- Portraits are still images. Unlike the original crew, custom characters have no idle animation, do not blink and do not pick up the colored lighting of a scene. Their facial expressions still change if you provide them.
- The pixel figures in the rooms stay original.
- Story characters are not replaced. Abilities, story and balance are untouched.
- Problems with a character are listed in `BepInEx\LogOutput.log`.

## 🛠️ Development

With the .NET SDK and the game with BepInEx installed:

```powershell
dotnet build src -c Release
```

This also copies the DLL into the game. Details: [Build from source](docs/installation.md#build-from-source).

## ⚠️ Disclaimer

Use this mod at your own risk. It is provided as is, without any warranty. To the extent permitted by law, the author is not liable for damaged or lost saves, crashes or any other damage caused by using it. The [license](LICENSE) has the full terms.

Back up your saves before you install or update mods. They are in this folder:

```
%USERPROFILE%\AppData\LocalLow\Alt Shift\Battlestar Galactica Scattered Hopes\Saves
```

## 📄 License

- **Code and documentation:** [MIT License](LICENSE).
- **Example characters** in `examples/characters`: [CC BY 4.0](examples/characters/LICENSE.txt), use and change them as you like, with credit to BrooklynBanana.
- **Screenshots** show the game and are not covered by these licenses. Apart from them, the repository contains no files of the game.

## 🤖 AI Disclosure

Code was written with the help of Claude Code. Documentation was drafted by Claude Code and finished by a human. Character images provided as examples were created with ChatGPT.
