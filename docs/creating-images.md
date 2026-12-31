# Creating images

[← Back to the README](../README.md)

**Contents:** [Files](#which-images-you-need) · [Format](#format) · [Composition](#composition) · [Style](#matching-the-games-style) · [Poses](#poses) · [Expressions](#expressions) · [Miniature](#miniature) · [AI generators](#using-an-ai-image-generator) · [Editing](#cutting-out-and-aligning) · [Checklist](#checklist)

## Which images you need

| File | Needed? | If missing |
|---|---|---|
| `neutral.png` | ✅ required | – |
| `anger.png` | optional | `neutral.png` is shown |
| `smile.png` | optional | `neutral.png` is shown |
| `worried.png` | optional | `neutral.png` is shown |
| `miniature.png` | optional | cut out of `neutral.png` automatically |

One image is enough to start. With outfits, each outfit folder has its own set, see [Outfits per occupation](outfits.md).

## Format

| Property | Recommendation |
|---|---|
| File type | **PNG** with a **transparent** background |
| Orientation | Portrait |
| Size | around **1024 × 1536** pixels |
| Game canvas | 1680 × 2048. Your image is scaled to fit and stands centred on the bottom edge. |

Other sizes and proportions work. Much larger files mainly cost memory.

> [!IMPORTANT]
> "Transparent" means real transparency. A white or checkerboard-patterned background that is part of the picture shows up as a solid box in the game.

## Composition

```
┌──────────────────┐
│       ____       │  ← little empty space above the head
│      (head)      │  ← head ≈ a quarter of the image height
│     /|    |\     │
│    / |    | \    │  ← elbows completely inside the frame
│      |    |      │  ← transparent between arms and body
│      | /\ |      │
└──────┴─┴┴─┴──────┘  ← cut off at the thighs, touching the bottom edge
```

- **From head to thighs.** No feet.
- **Cut off at the bottom edge.** A gap below the figure makes it float.
- **Head about a quarter** of the image height.
- **Elbows inside the frame.**
- **Gaps are transparent too**, for example between arm and torso.
- **Little empty space around the figure.** Empty margins make it smaller in game.
- **Nothing above the head** such as raised hands or long objects. It confuses the automatic miniature.
- **No readable text or one-sided details that must not flip.** The game mirrors whoever speaks on the right.
- One person, no background, no cast shadow, no frame.

> 📸 **[IMAGE PLACEHOLDER: a good portrait next to a bad one (opaque background, floating, cropped elbows)]**

## Matching the game's style

To sit well next to the original art, aim for:

- semi-realistic digital painting,
- broad, angular, visible brush strokes,
- hard contrast between light and shadow,
- a warm key light,
- a thin bright rim light along one side,
- dark, desaturated colors.

A photo or a glossy anime style works technically, but looks out of place.

## Poses

The images are still pictures: no blinking, no changing poses. Give each character one pose that says something about them, and keep it for all four faces.

| Pose | Reads as |
|---|---|
| Arms relaxed at the sides | calm, neutral |
| Arms crossed | sceptical, tough |
| Hands behind the back | disciplined |
| One hand on the hip | confident |
| Holding a tool or a tablet in front of the chest | busy, expert |
| Thumbs hooked into the belt | laid-back |

A slight three-quarter view looks more alive than a straight front view. Keep hands below the chin.

## Expressions

The game switches faces during dialogue.

| File | Show |
|---|---|
| `neutral.png` | relaxed face, mouth closed |
| `anger.png` | brows drawn down and together, tense jaw, hard stare |
| `smile.png` | a small, warm smile; eyes involved |
| `worried.png` | inner brows raised, lips slightly parted or pressed, uneasy eyes |

> [!IMPORTANT]
> All faces must be **congruent**: same canvas size, same position, same pose, same clothes. Only the face changes. Otherwise the figure jumps when the expression switches.

Exaggerate a little. Subtle differences are hard to see at game size.

## Miniature

The small square head shot used in lists.

- **Automatic:** without `miniature.png`, the mod takes a square from the top of `neutral.png`, about 36 % of the figure's height, centred on the head. This needs a transparent background.
- **Your own:** a square `miniature.png`, ideally **256 × 256**, showing head and shoulders. Use it if the automatic crop misses, for example because of a big hairstyle or a hat.

With outfits, each outfit folder can have its own `miniature.png`. A `miniature.png` in the character folder is not used for an outfit.

## Using an AI image generator

Any generator that can **edit an existing image** works best, because that keeps the faces aligned. Results vary between tools, so expect a few attempts.

**Workflow**

1. Generate the neutral image until you like it.
2. Edit **that** image once per expression.
3. Remove the background, if the tool cannot export transparency.
4. Check the alignment, then save with the right file names.

### Base prompt

Replace the parts in `[brackets]`.

```text
Character portrait for a science fiction game, semi-realistic digital painting,
broad angular brush strokes, hard chiaroscuro, warm key light from the front left,
thin bright rim light on the right side, dark desaturated colors.

A [age] [woman/man] with [hair], [skin tone], [distinctive features],
wearing [outfit]. [Pose, e.g. arms crossed], slight three-quarter view,
neutral expression, mouth closed, looking at the viewer.

Single figure from head to mid-thigh, cut off by the bottom edge of the image,
head about one quarter of the image height, both elbows fully inside the frame,
small margin above the head. Transparent background, no scenery, no shadow,
no text, no logos, no frame. Portrait format 2:3.
```

### Expression edits

Attach your neutral image and use:

```text
Change only the facial expression to [EXPRESSION]. Keep everything else identical:
same pose, same framing, same size and position, same hair, clothing, lighting
and painting style. Do not move, scale or crop the figure.
```

| File | `[EXPRESSION]` |
|---|---|
| `anger.png` | angry: brows drawn down and together, clenched jaw, hard stare |
| `smile.png` | a small warm smile with relaxed, slightly narrowed eyes |
| `worried.png` | worried: inner eyebrows raised, lips slightly parted, uneasy eyes |

### Outfit edits

To make the same person for another occupation:

```text
Change only the clothing to [OUTFIT]. Keep the face, hair, pose, framing, size,
lighting and painting style identical.
```

Some ideas. These are suggestions, not the game's uniform designs:

| Folder | Outfit idea |
|---|---|
| `Cleric` | simple long robe or tunic with a woven sash |
| `Diplomat` | tailored high-collared civilian suit |
| `Enforcer` | padded security vest, utility belt |
| `Engineer` | oil-stained work overalls, tool loops, rolled-up sleeves |
| `Medic` | medical tunic with a small case strap, gloves tucked in the belt |
| `Officer` | formal military jacket with plain rank tabs |
| `Pilot` | flight suit with harness straps |
| `Scientist` | long lab coat over a dark sweater |
| `Spy` | unremarkable dark jacket with a turned-up collar |
| *(plain images)* | cargo trousers and a tank top |

### Miniature prompt

```text
Square head-and-shoulders crop of the same character, same face, lighting and
painting style, looking at the viewer, transparent background, no text.
```

> [!NOTE]
> Only use images you are allowed to use. Do not put art from the game or other people's art into packs you share, and think twice before using the likeness of a real person.

## Cutting out and aligning

Free tools: [Photopea](https://www.photopea.com/) in the browser or [GIMP](https://www.gimp.org/) on your PC.

**Remove a background**

1. Open the image.
2. Select the background with the magic wand (GIMP: fuzzy select).
3. In GIMP first choose **Layer → Transparency → Add Alpha Channel**.
4. Press <kbd>Delete</kbd>. Also clear the gaps between arms and body.
5. Zoom in around the hair and clean up leftover bright edges.
6. Export as **PNG**.

**Check alignment**

1. Open `neutral.png` and add another expression as a second layer.
2. Set the upper layer to 50 % opacity.
3. Shoulders and head outline should sit exactly on top of each other. If not, move or scale the upper layer.
4. Export that layer at the **same canvas size** as `neutral.png`.

## Checklist

- [ ] PNG with real transparency
- [ ] Figure from thighs up, touching the bottom edge
- [ ] Elbows in frame, gaps transparent
- [ ] All expressions line up exactly
- [ ] No text that would be mirrored
- [ ] File names exactly `neutral.png`, `anger.png`, `smile.png`, `worried.png`, `miniature.png`
