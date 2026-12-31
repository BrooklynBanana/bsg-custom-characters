# Troubleshooting

[← Back to the README](../README.md) · [FAQ](faq.md)

Almost every problem shows up in **`BepInEx\LogOutput.log`**. It is written fresh on each game start. Open it in Notepad and search for `BSG Custom Characters`.

**Jump to:** [BepInEx does not start](#bepinex-does-not-start) · [Mod does not load](#the-mod-does-not-load) · [Log messages](#log-messages) · [Character never appears](#my-character-never-appears) · [Portraits look wrong](#the-portrait-looks-wrong) · [After a game update](#after-a-game-update)

## BepInEx does not start

**Sign:** no `LogOutput.log` in the `BepInEx` folder, or it is not updated when you start the game.

| Check | Fix |
|---|---|
| Are `winhttp.dll` and `BepInEx` next to the `.exe`? | If they are in a subfolder such as `BepInEx_win_x64_...`, move the contents up. |
| Did you download the x64 build? | Use `BepInEx_win_x64_5.4.23.5.zip`. |
| Did your antivirus remove `winhttp.dll`? | Check its quarantine. Extract again after you have made sure the file came from the official release page. |
| Linux or Steam Deck? | Proton needs a [`winhttp` override](https://docs.bepinex.dev/articles/advanced/proton_wine.html). |

More in the [BepInEx troubleshooting guide](https://docs.bepinex.dev/articles/user_guide/troubleshooting.html).

## The mod does not load

**Sign:** the log exists but has no `Loading [BSG Custom Characters ...]`.

- The file must be at `BepInEx\plugins\BsgCustomCharacters\BsgCustomCharacters.dll`.
- You need BepInEx **5**, not 6.
- A source code download is not a mod: you need the `.dll`, see [Build from source](installation.md#build-from-source).

**Sign:** `0 custom characters loaded`, although you added some.

- The path in that log line is where the mod looks. Are your folders there?
- Each character folder must be **directly** inside `characters`. `characters\pack\kira\` does not work, move `kira` up.

## Log messages

A line starting with `Skipped character '<id>':` means this character was not loaded. The rest of the line says why.

| Message contains | Cause | Fix |
|---|---|---|
| `folder names may only contain letters, digits, '-' and '_'` | Space, accent or other character in the folder name | Rename the folder, for example `kira-vance` |
| `Could not find file` … `character.json` | No `character.json`, or it is called `character.json.txt` | [Show file extensions](first-character.md#step-1-show-file-name-extensions) and rename |
| `firstName and lastName are required` | A name is missing or misspelled as a field | Add both |
| `pronoun must be He or She` | `pronoun` missing | Add `"pronoun": "He"` or `"She"` |
| `Error converting value` | A value is not allowed or has the wrong shape, such as `"roles": "CAG"` without brackets | Compare with the [allowed values](reference.md#allowed-values) |
| Any other message with `line` and `position` | The JSON is broken: often a missing quote, comma or bracket, or curly quotes “ ” instead of straight ones " | Check that line, or paste the file into [JSONLint](https://jsonlint.com/) |
| `neutral.png is required` | No `neutral.png`, or it is called `neutral.png.png` | Add it to the character folder or to an outfit folder |
| `none of the listed occupations has images` | `occupations` and outfit folders do not overlap | Fix either one, see [Mixed cases](outfits.md#mixed-cases-at-a-glance) |

Other messages:

| Message contains | Meaning |
|---|---|
| `unknown role` | Only `XO`, `CAG` and `ChiefTech` exist. |
| `will never be cast as` | The images or `occupations` do not cover the occupation this main role needs. |
| `the game has no figures for skinTone` | The value is ignored and the game picks one. Use `Fair`, `Medium`, `Tan`, `Brown` or `Black`. |
| `is not an occupation and is ignored` | A subfolder is misnamed. Use one of the [nine occupations](outfits.md#the-nine-occupations). |
| `has no neutral.png and is ignored` | This outfit folder needs a `neutral.png`. |
| `is not a readable PNG` | The file is damaged or not really a PNG. Export it again as PNG. |
| `Casting failed, keeping the original crew member` | Unexpected error. Please report it with the log. |
| `Material DefaultUIGrayscale not found` | Greyed-out portraits stay in color. Harmless, probably caused by a game update. |

A successful pick looks like this:

```
[Info   :BSG Custom Characters] Cast 'kira-vance' as ... (Pilot).
```

## My character never appears

Go through this list:

1. **Did you restart the game** after your last change?
2. **Is it in the loaded count**, with no `Skipped character` line?
3. **Did you start a new run?** Existing crew is never replaced.
4. **`roles` spelled right?** Only `XO`, `CAG`, `ChiefTech`. The log warns about typos: `unknown role`.
5. **Main role:** do the images cover the role's occupation? `XO` needs plain images or `Officer/`, `CAG` plain or `Pilot/`, `ChiefTech` plain or `Engineer/`. Also check `occupations`. The log warns if they do not: `will never be cast as`.
6. **Recruit:** recruits only appear when the game creates a new crew member after the start of the run. A character with `roles` is never a recruit.
7. **Competition:** with several characters for one role, only one is picked per run.
8. **`enabled`** is not `false`.
9. **Already used:** each character joins only once per run, even after dying or leaving. Characters offered in the current shop are also taken.

## The portrait looks wrong

| Problem | Cause and fix |
|---|---|
| Solid box around the figure | The background is not transparent. See [format](creating-images.md#format). |
| Figure floats above the bottom | Empty space below it. Crop the image so the figure touches the bottom edge. |
| Figure is too small | Large empty margins. Crop them. |
| Figure jumps when the face changes | Expressions are not aligned. See [expressions](creating-images.md#expressions). |
| Expression never changes | The file is missing or misnamed, so `neutral.png` is used. |
| Miniature shows the wrong part | Something sits above the head or the background is opaque. Add a [`miniature.png`](creating-images.md#miniature). |
| Text on clothing is backwards | The game mirrors the speaker on the right. Avoid text. |
| Pixel figure in the rooms looks like someone else | Expected. Those stay original. Set [`skinTone`](reference.md#skintone) to get a closer match. |
| Old name still shown after editing | Expected. Names apply to newly picked crew only, see [effect on saves](reference.md#what-changes-affect-existing-saves). |

## After a game update

The mod hooks into the game's internals, so an update can break it. If you see errors in the log after an update, check for a newer mod version, or [remove the mod](installation.md#uninstalling). Your saves keep loading without it.

## Reporting a problem

Open an [issue on GitHub](https://github.com/BrooklynBanana/bsg-custom-characters/issues).

Include the game version, the BepInEx version, `BepInEx\LogOutput.log` and the `character.json` concerned. Note that the log contains folder paths from your PC: remove anything you do not want to share.
