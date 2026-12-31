# Main roles and recruits

[← Back to the README](../README.md)

Every character belongs to exactly one of two groups. The `roles` field in `character.json` decides which.

| | 🎖️ Main role character | 🧑‍🚀 Recruit |
|---|---|---|
| `roles` | `["XO"]`, `["CAG"]`, `["ChiefTech"]` | missing or `[]` |
| Joins | one of the listed main roles | as crew who is not a main role |
| Never | becomes a recruit | takes a main role |

> [!IMPORTANT]
> The two groups are **strictly separate**. A main role without its own character keeps the game's crew member, even if you have twenty recruits waiting.

## Main roles

These three positions are filled at the start of every run.

| `roles` value | Position | Occupation | Images needed ([why](outfits.md#main-roles-and-outfits)) |
|---|---|---|---|
| `XO` | Executive officer, second in command | Officer | plain images or an `Officer` folder |
| `CAG` | Commander of the fighter squadrons | Pilot | plain images or a `Pilot` folder |
| `ChiefTech` | Chief technician | Engineer | plain images or an `Engineer` folder |

How a main role is filled:

| Matching characters | Result |
|---|---|
| None | The game's own crew member |
| One | Always this character |
| Several | One is picked at random for each run. The others are not in this run's main roles. |

### Several roles for one character

```json
{
  "firstName": "Jon",
  "lastName": "Reyes",
  "pronoun": "He",
  "roles": ["XO", "CAG"]
}
```

This character can take either position, but holds only one of them at a time. It needs images that fit **each** listed role: plain images, or an `Officer` and a `Pilot` folder.

> [!CAUTION]
> Spell the role exactly: `XO`, `CAG`, `ChiefTech`. With a typo such as `"Chief"` the character never appears, neither as a main role nor as a recruit. `BepInEx\LogOutput.log` then contains a warning: `unknown role 'Chief' never matches`.

## Recruit pool

A character without `roles` waits in the pool. Whenever a new crew member is created for your crew after the start, the mod picks one of the pool characters that is free and fits.

```json
{
  "firstName": "Mara",
  "lastName": "Holt",
  "pronoun": "She"
}
```

A recruit is **free** if they have not been in your crew during this run, are not on offer in the current shop and are not disabled. If no recruit is free and fits, the game's own crew member is used.

Each recruit can only join with an occupation they have images for. See [Outfits per occupation](outfits.md).

> [!TIP]
> With only a few recruits, you will see the same faces early and the game's own crew afterwards. The more characters in the pool, the more variety across runs.

## Who can appear twice?

| Situation | Can the character be picked again? |
|---|---|
| Currently in your crew | No |
| Offered in the current shop | No |
| Fallen in this run | No |
| Left your crew alive (for example sold) | No |
| Offered in a shop and not taken | Yes, once that offer is gone |
| New run | Yes |

> [!NOTE]
> Each character joins your crew at most once per run. This is stored in the save, so it also holds after restarting the game.

## Existing runs

The crew you already have stays as it is. Only crew members created from now on can be your characters. For main roles that means: **start a new run**.

## Temporarily disable a character

```json
{
  "firstName": "Mara",
  "lastName": "Holt",
  "pronoun": "She",
  "enabled": false
}
```

The character is no longer picked, but crew members in existing saves keep its look. That is better than deleting the folder.

## What is not replaced

Story characters and people outside your own crew stay as they are. The mod changes appearance and names, not abilities, story or balance.

## Examples

| Your characters | What happens |
|---|---|
| One with `["CAG"]` | Custom CAG. XO, chief technician and all recruits are the game's own. |
| Three recruits, no main roles | All main roles are the game's own. Up to three recruits are yours at a time. |
| Two with `["XO"]` | Each run, one of them is XO. The other does not become a recruit. |
| One with `["XO", "CAG", "ChiefTech"]` | Takes one of the three positions. The other two are the game's own. |
