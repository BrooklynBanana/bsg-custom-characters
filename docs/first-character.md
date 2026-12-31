# Your first character

[← Back to the README](../README.md)

In about ten minutes you will have your own commander of the fighter squadrons (**CAG**) in a new run. The CAG is one of the three positions filled at the **start** of every run, so you see the result right away.

**You need:** the mod [installed and working](installation.md#4-check-that-it-works), and one image of a person as a PNG, ideally with a transparent background. For a first test any PNG will do. For good results see [Creating images](creating-images.md).

## Step 1: Show file name extensions

Windows hides extensions by default. That easily gives you files like `neutral.png.png` or `character.json.txt`.

- **Windows 11:** in Explorer, choose **View → Show → File name extensions**.
- **Windows 10:** in Explorer, open the **View** tab and tick **File name extensions**.

## Step 2: Create the character folder

1. Open `BepInEx\plugins\BsgCustomCharacters\characters` in your game folder.
2. Create a new folder called `kira-vance`.

The folder name is the character's **id**.

> [!IMPORTANT]
> Use only the letters `a`–`z`, digits, `-` and `_`. No spaces, no accented letters. Do not rename the folder later: saves use this name to find the character.

## Step 3: Add the image

Copy your image into the folder and name it `neutral.png`.

```
characters/
└── kira-vance/
    └── neutral.png
```

## Step 4: Create `character.json`

This small text file tells the mod who the character is.

1. Open **Notepad**.
2. Paste the following:

```json
{
  "firstName": "Kira",
  "lastName": "Vance",
  "callsign": "Pixel",
  "pronoun": "She",
  "skinTone": "Fair",
  "roles": ["CAG"]
}
```

3. Choose **File → Save as**.
4. Select the `kira-vance` folder.
5. Set **Save as type** to **All files**.
6. Enter the file name `character.json` and save.

| Line | What it does |
|---|---|
| `firstName`, `lastName` | The name shown in game. Both required. |
| `callsign` | Optional nickname. |
| `pronoun` | `He` or `She`. Required. |
| `skinTone` | Optional: `Fair`, `Medium`, `Tan`, `Brown` or `Black`. Pick the closest to your image, for the small pixel figure in the rooms. |
| `roles` | Which main role this character takes. `CAG` is the squadron commander. Leave it out to make a recruit instead. |

Mind the punctuation: quotes around texts, a comma between lines, square brackets around the role.

> [!TIP]
> You can also copy [`examples/template/character.json`](../examples/template/character.json) and edit it.

The result:

```
characters/
└── kira-vance/
    ├── character.json
    └── neutral.png
```

## Step 5: Check the log

1. Start the game and wait for the main menu.
2. Open `BepInEx\LogOutput.log`.
3. Look for:

```
[Info   :BSG Custom Characters] 1 custom characters loaded from ...
```

If it says `0`, or there is a line starting with `Skipped character`, see [Troubleshooting](troubleshooting.md#log-messages). The message says what is wrong.

## Step 6: Start a new run

> [!IMPORTANT]
> Characters are assigned when the game **creates** a crew member. Your existing run keeps its crew. Start a **new run**.

Your CAG now has Kira's face and name. The log also confirms it:

```
[Info   :BSG Custom Characters] Cast 'kira-vance' as ... (Pilot).
```

> 📸 **[SCREENSHOT PLACEHOLDER: a custom CAG in the crew view]**

🎉 That's your first character.

## Next steps

| Goal | Read |
|---|---|
| Faces for anger, joy and worry | [Creating images](creating-images.md#expressions) |
| Make a good-looking portrait | [Creating images](creating-images.md) |
| Replace XO or chief technician, add recruits | [Main roles and recruits](roles-and-recruits.md) |
| Different uniforms per occupation | [Outfits per occupation](outfits.md) |
| All settings | [Reference](reference.md) |

> [!NOTE]
> The mod reads your folders only when the game starts. After **every** change, quit the game and start it again.
