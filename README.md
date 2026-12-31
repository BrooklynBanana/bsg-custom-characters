# BSG Custom Characters

Replaces newly generated crew members with your own characters: portrait, miniature, name and callsign.

Unofficial fan mod for *Battlestar Galactica: Scattered Hopes*, not affiliated with or endorsed by the developers or rights holders.

## Requirements

- Battlestar Galactica: Scattered Hopes on Windows, tested with version 1.1.3
- [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) for x64, tested with 5.4.23.5

## How characters get into the game

Set up your characters first, then start a new run. The mod reads all folders when the game starts and fills
positions at the moment the game creates a crew member. Nothing has to be replaced by hand afterwards.

There are two groups, decided by the `roles` field:

**Main roles** (`"roles": ["CAG"]`): XO, CAG and ChiefTech, the three positions filled at the start of every run.

- One matching character: always gets the position.
- Several characters for the same role: one is picked at random for each run. The others sit this run out.
- No character for a role: the game's own randomly generated crew member stays.

**Recruit pool** (no `roles`, or an empty list): everyone who joins the crew later in a run.

- Each new crew member is picked at random from the pool characters not used in this run yet.
- Each character only joins with an occupation they have images for, see [One look or several outfits](#one-look-or-several-outfits).
- Pool empty: the game's own crew member joins instead.
- Pool characters never take a main role, and main role characters never appear as recruits.

You can mix freely, for example only a custom CAG and three recruits.

### All main roles

| `roles` value | Position | Occupation |
|---|---|---|
| `XO` | Executive officer, second in command | Officer |
| `CAG` | Commander of the fighter squadrons | Pilot |
| `ChiefTech` | Chief technician | Engineer |

These are the same for every fleet you can start with. There are no other main roles that can be filled.

### All occupations

| `occupations` value | |
|---|---|
| `Cleric` | Clergy |
| `Diplomat` | Diplomacy |
| `Enforcer` | Security |
| `Engineer` | Technical crew |
| `Medic` | Medical crew |
| `Officer` | Military officer |
| `Pilot` | Fighter pilot |
| `Scientist` | Research |
| `Spy` | Intelligence |

An occupation is purely visual in this game. It decides which uniform the pixel figure wears in the rooms and which outfit the
original portrait has when the mod is missing. It has no effect on abilities. Pick the one that matches your image.

### One look or several outfits

You decide per character, and both kinds can be mixed freely:

| Images | Joins as |
|---|---|
| Only `neutral.png` directly in the character folder | Any of the nine occupations, always with this look. A neutral outfit such as trousers and a tank top works best. |
| Occupation folders, for example `Medic/` and `Pilot/` | Only these occupations, with the matching images. One is picked at random. |
| Both | Only the occupations that have a folder. The plain images are just a fallback for existing saves. |

The occupation is chosen once when the character joins and stays the same for the whole run, also after loading.

For main roles the occupation is fixed (see the table above). An XO therefore needs either plain images or an `Officer` folder.
A main role character with other occupation folders only is never cast.

**Runs already in progress:** the existing crew stays as it is. Only crew members who join from then on can be custom characters.

**Not replaced:** story characters and other people outside your own crew. The mod only changes appearance and names,
not abilities, story or balance.

## Adding a character

Create one folder per character in the game directory:

```
BepInEx/plugins/BsgCustomCharacters/characters/<id>/
  character.json
  neutral.png      required, unless there is at least one occupation folder
  anger.png        optional, falls back to neutral
  smile.png        optional
  worried.png      optional
  miniature.png    optional, square; cropped from neutral.png if missing
  Medic/           optional outfit, named like an occupation
    neutral.png    required in every outfit folder
    anger.png ...  optional, same files as above; falls back to this outfit's neutral.png
```

`<id>` may contain letters, digits, `-` and `_`. Saves refer to it, so do not rename it later.

```json
{
  "firstName": "Kira",
  "lastName": "Testpilot",
  "callsign": "Pixel",
  "pronoun": "She",
  "roles": ["CAG"],
  "skinTone": "Medium",
  "enabled": true
}
```

| Field | Meaning |
|---|---|
| `firstName`, `lastName` | Required. Stored in the save when the character is cast. |
| `callsign` | Optional. Replaces any nickname the game gives. |
| `pronoun` | Required, `He` or `She`. |
| `roles` | `XO`, `CAG`, `ChiefTech`. The character is only used for these main roles. Empty: the character joins the recruit pool. |
| `occupations` | Optional, usually not needed. Limits a character to these occupations, for example a single look that is clearly a medic. |
| `skinTone` | Light, Fair, Medium, Olive, Tan, Brown, DarkBrown, Black. Only affects the original pixel figure and the portrait shown without the mod. |
| `enabled` | `false`: no longer cast, but still shown in existing saves. |

Changes need a game restart.

## Images

- Transparent PNG, figure from about the thighs up, cut off at the bottom edge.
- The game's canvas is 1680 x 2048. Other proportions work: the image is scaled to fit and stands centred on the bottom edge.
- Use the same size and position for all expressions, otherwise the figure jumps.
- The game mirrors whoever speaks on the right, so avoid readable text on clothing.

## Behaviour

- Each character appears once per run. When no character matches, the game's own crew member stays.
- Saves also load without the mod: names stay, original portraits return, callsigns disappear.
- Problems with a character folder are listed in `BepInEx/LogOutput.log`.

## Limits

- Still images: no blinking or poses.
- Pixel figures inside the rooms stay original.
- A fallen character is not cast again until the game is restarted. After loading that save it can return as a new recruit.
- Name changes in `character.json` only apply to newly cast crew. Images and callsigns also change in existing saves.

## Development

Needs the .NET SDK and the game with BepInEx installed. If the game is not in the default Steam folder, copy
`GamePath.props.example` to `GamePath.props` and set your path. Then build, which also copies the DLL into the game:

```
dotnet build src -c Release
```

`examples/template/` contains an empty `character.json` to start from.

## License

The code is licensed under the [MIT License](LICENSE). It contains no files of the game.
