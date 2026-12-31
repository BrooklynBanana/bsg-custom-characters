# Reference

[← Back to the README](../README.md)

**Contents:** [Folder structure](#folder-structure) · [character.json](#characterjson) · [Values](#allowed-values) · [Images](#image-files) · [Effect on saves](#what-changes-affect-existing-saves)

## Folder structure

```
BepInEx/plugins/BsgCustomCharacters/
├── BsgCustomCharacters.dll
└── characters/                  created next to the DLL on first start
    └── <id>/
        ├── character.json       required
        ├── neutral.png          required, unless there is at least one outfit folder
        ├── anger.png            optional
        ├── smile.png            optional
        ├── worried.png          optional
        ├── miniature.png        optional
        └── Medic/               optional outfit folder, named like an occupation
            ├── neutral.png      required in every outfit folder
            ├── anger.png        optional
            ├── smile.png        optional
            ├── worried.png      optional
            └── miniature.png    optional
```

### The id

The folder name is the character's id.

- Allowed: `a`–`z`, digits, `-`, `_`. Capital letters are treated like small ones.
- Saves refer to the id. **Renaming the folder** has the same effect as deleting the character and adding a new one.

Folders are read once, **when the game starts**.

## character.json

A complete example with every field:

```json
{
  "firstName": "Kira",
  "lastName": "Vance",
  "callsign": "Pixel",
  "pronoun": "She",
  "roles": ["CAG"],
  "occupations": [],
  "skinTone": "Medium",
  "enabled": true
}
```

The smallest valid file:

```json
{
  "firstName": "Mara",
  "lastName": "Holt",
  "pronoun": "She"
}
```

| Field | Type | Required | Default | Meaning |
|---|---|---|---|---|
| `firstName` | text | ✅ | – | First name. Stored in the save when the character joins. |
| `lastName` | text | ✅ | – | Last name. Stored in the save when the character joins. |
| `pronoun` | text | ✅ | – | `He` or `She`. |
| `callsign` | text | | none | Replaces any nickname the game gives. Empty: the game's nickname behavior stays. |
| `roles` | list | | `[]` | Main roles this character is for. Empty: [recruit pool](roles-and-recruits.md#recruit-pool). |
| `occupations` | list | | `[]` | Narrows the possible occupations. Empty: everything the images allow. Usually not needed. |
| `skinTone` | text | | game decides | Affects only the small pixel figure and the portrait shown without the mod. Your images are never recolored. See [allowed values](#skintone). |
| `enabled` | `true` / `false` | | `true` | `false`: not picked anymore, still shown in existing saves. |

Unknown fields are ignored without a message, so check the spelling.

## Allowed values

### `pronoun`

`He`, `She`

### `roles`

| Value | Position | Occupation |
|---|---|---|
| `XO` | Executive officer | Officer |
| `CAG` | Commander of the fighter squadrons | Pilot |
| `ChiefTech` | Chief technician | Engineer |

> [!CAUTION]
> For other values the log contains a warning (`unknown role`). A character with only an unknown role is never picked.

### `occupations`

`Cleric`, `Diplomat`, `Enforcer`, `Engineer`, `Medic`, `Officer`, `Pilot`, `Scientist`, `Spy`

The same nine words name the [outfit folders](outfits.md). `occupations` can only narrow down: it cannot allow an occupation for which a character with outfit folders has no images.

### `skinTone`

From light to dark: `Fair`, `Medium`, `Tan`, `Brown`, `Black`

Optional, but recommended: pick the value closest to your images. It decides which original figure the game puts behind your character, which you see

- as the small pixel figure in the rooms, and
- as the portrait, if the mod is removed.

Without `skinTone` the game picks one, which may not match your images. The value is applied when a character joins. Crew you already have does not change.

> [!CAUTION]
> The game also knows the names `Light`, `Olive` and `DarkBrown`, but has no figures for them. The mod ignores them with a warning in the log. Any other word is an error, and the character is skipped.

## Image files

| File | In the character folder | In an outfit folder | If missing |
|---|---|---|---|
| `neutral.png` | required without outfits | required | without it the outfit folder is ignored |
| `anger.png` | optional | optional | `neutral.png` of the same folder |
| `smile.png` | optional | optional | `neutral.png` of the same folder |
| `worried.png` | optional | optional | `neutral.png` of the same folder |
| `miniature.png` | optional | optional | head crop from `neutral.png` of the same folder |

PNG, transparent, around 1024 × 1536; miniature square, ideally 256 × 256. Details in [Creating images](creating-images.md).

Images are loaded when they are first shown, so a broken file appears in the log only then.

## What changes affect existing saves?

All changes need a game restart.

| You change | Crew already in a save |
|---|---|
| Images | ✅ new images |
| `callsign` | ✅ new callsign. Removed: the game's own nickname behavior returns. |
| `firstName`, `lastName` | ❌ keeps the old name |
| `pronoun`, `skinTone` | ❌ unchanged |
| `roles`, `occupations` | ❌ unchanged, only new picks |
| `enabled: false` | ✅ still shows the character |
| Remove an outfit folder | shows [another outfit or the plain images](outfits.md#what-if-i-remove-an-outfit-later) |
| Delete or rename the character folder | original portrait, name stays, callsign gone |
| Remove the mod | same as above, for every character |
