# Outfits per occupation

[← Back to the README](../README.md)

A character can have one look for everything, or a separate look for each occupation. You decide this **per character**, and you can mix both kinds in one game.

## The nine occupations

| Folder / `occupations` value | Meaning |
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

> [!NOTE]
> An occupation is **purely visual** as far as this mod is concerned. It decides which uniform the small pixel figure wears in the rooms, which outfit your character shows and which original portrait appears if the mod is removed. It has no effect on abilities.

## The three setups

### A) One look for everything

Only images directly in the character folder. The character can join with **any** of the nine occupations.

```
mara-holt/
├── character.json
└── neutral.png
```

A neutral outfit such as cargo trousers and a tank top works best, because it has to pass for a medic as well as a pilot.

### B) Outfit folders

One folder per occupation. The character joins **only** with these occupations, showing the matching images.

```
mara-holt/
├── character.json
├── Medic/
│   ├── neutral.png      ← required in every outfit folder
│   ├── anger.png
│   ├── smile.png
│   └── worried.png
└── Scientist/
    └── neutral.png
```

Mara joins as a medic or a scientist, never as anything else.

### C) Both

Outfit folders **plus** images directly in the character folder. The **folders decide** which occupations are possible. The plain images are only a fallback for existing saves.

```
mara-holt/
├── character.json
├── neutral.png          ← fallback only
└── Medic/
    └── neutral.png
```

This Mara joins **only as a medic**. The plain `neutral.png` does not open the other occupations.

## Mixed cases at a glance

| In the character folder | `occupations` in JSON | Result |
|---|---|---|
| `neutral.png` | – | All nine occupations |
| `neutral.png` | `["Medic"]` | Medic only |
| `Medic/`, `Pilot/` | – | Medic or Pilot |
| `Medic/`, `Pilot/` | `["Medic"]` | Medic only |
| `Medic/` | `["Pilot"]` | ❌ Skipped: no images for the listed occupation |
| `neutral.png` + `Medic/` | – | Medic only |
| `neutral.png` + `Medic/` without `neutral.png` in it | – | ⚠️ Folder ignored, so: all nine occupations with the plain images |
| `Medic/` without `neutral.png`, nothing else | – | ❌ Skipped: no image at all |

> [!WARNING]
> Watch the second to last row. If **all** outfit folders of a character are ignored (wrong name, missing `neutral.png`), the character falls back to setup A and may join with any occupation. The log has a warning for each ignored folder.

## Rules for outfit folders

- The folder name must be one of the nine occupations. Capitalization does not matter.
- It must contain `neutral.png`. Without it, the whole folder is ignored.
- It sits directly in the character folder, not deeper.
- Other folders are ignored and listed as a warning in the log.
- `miniature.png` is per outfit, see [Creating images](creating-images.md#miniature).

## Faces within an outfit

A missing expression falls back to the `neutral.png` of **the same outfit**:

| File needed | Used if missing |
|---|---|
| `Medic/anger.png` | `Medic/neutral.png` |
| `Medic/smile.png` | `Medic/neutral.png` |
| `Medic/worried.png` | `Medic/neutral.png` |

The plain `anger.png` in the character folder is **not** borrowed for an outfit.

## Main roles and outfits

Main roles have a fixed occupation, so the images must cover it:

| Role | Needs |
|---|---|
| `XO` | plain images **or** `Officer/` |
| `CAG` | plain images **or** `Pilot/` |
| `ChiefTech` | plain images **or** `Engineer/` |

A character with only a `Medic/` folder and `"roles": ["XO"]` is never picked. The log contains a warning: `will never be cast as XO`.

If a character has outfit folders, plain images do not help: `neutral.png` + `Medic/` + `"roles": ["XO"]` is never picked either.

## When is the occupation chosen?

Once, when the character joins. It then stays the same for the whole run, also after loading.

## What if I remove an outfit later?

Crew in existing saves keep their occupation. If there are no images for it anymore, the mod shows:

1. the plain images, if the character folder has a `neutral.png`,
2. otherwise the first outfit folder in alphabetical order.

That is what the plain images in setup C are for.
