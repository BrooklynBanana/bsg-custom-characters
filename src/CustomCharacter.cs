using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AltShift.Exodus.VIP;
using Newtonsoft.Json;
using UnityEngine;

namespace BsgCustomCharacters
{
    /// <summary>One character folder: character.json plus its images. Images are loaded on first use.</summary>
    internal sealed class CustomCharacter
    {
        /// <summary>Size of the miniatures the game renders itself.</summary>
        private const float MiniatureSize = 256f;

        /// <summary>Everything the player's crew can be. Captain and Commander are reserved for other people.</summary>
        private static readonly VipOccupation[] crewOccupations =
        {
            VipOccupation.Cleric, VipOccupation.Diplomat, VipOccupation.Enforcer, VipOccupation.Engineer, VipOccupation.Medic,
            VipOccupation.Officer, VipOccupation.Pilot, VipOccupation.Scientist, VipOccupation.Spy,
        };

        /// <summary>The main roles and the only occupation the game allows for each.</summary>
        private static readonly Dictionary<string, VipOccupation> mainRoles =
            new Dictionary<string, VipOccupation>(StringComparer.OrdinalIgnoreCase)
            {
                ["XO"] = VipOccupation.Officer,
                ["CAG"] = VipOccupation.Pilot,
                ["ChiefTech"] = VipOccupation.Engineer,
            };

        /// <summary>The skin tones the game has crew figures for. With any other it picks a random figure of any pronoun.</summary>
        private static readonly VipSkinTone[] crewSkinTones =
        {
            VipSkinTone.Fair, VipSkinTone.Medium, VipSkinTone.Tan, VipSkinTone.Brown, VipSkinTone.Black,
        };

        private readonly string folder;
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Sprite> miniatures = new Dictionary<string, Sprite>();

        /// <summary>Image name prefix ("Medic/") per occupation that has its own image folder.</summary>
        private readonly Dictionary<VipOccupation, string> outfits = new Dictionary<VipOccupation, string>();

        [JsonProperty("enabled")] public bool Enabled { get; private set; } = true;
        [JsonProperty("firstName")] public string FirstName { get; private set; }
        [JsonProperty("lastName")] public string LastName { get; private set; }
        [JsonProperty("callsign")] public string Callsign { get; private set; }
        [JsonProperty("pronoun")] public VipPronoun Pronoun { get; private set; }

        /// <summary>Only affects the original pixel figure and the portrait shown without this mod.</summary>
        [JsonProperty("skinTone")] public VipSkinTone SkinTone { get; private set; }

        /// <summary>XO, CAG, ChiefTech. Empty: recruit pool.</summary>
        [JsonProperty("roles")] public List<string> Roles { get; private set; } = new List<string>();

        /// <summary>Empty: every occupation the images allow, see <see cref="AllowedOccupations"/>.</summary>
        [JsonProperty("occupations")] public List<VipOccupation> Occupations { get; private set; } = new List<VipOccupation>();

        [JsonIgnore] public string Id { get; }

        /// <summary>
        /// Occupations this character can be cast for. With outfits only those that have images,
        /// with just the plain images all of them.
        /// </summary>
        [JsonIgnore] public VipOccupation AllowedOccupations { get; private set; }

        private CustomCharacter(string id, string folder)
        {
            Id = id;
            this.folder = folder;
        }

        public static CustomCharacter Load(string folder)
        {
            string id = Path.GetFileName(folder).ToLowerInvariant();
            foreach (char c in id)
            {
                if (!(c >= 'a' && c <= 'z') && !(c >= '0' && c <= '9') && c != '-' && c != '_')
                {
                    throw new FormatException("folder names may only contain letters, digits, '-' and '_'");
                }
            }

            var character = new CustomCharacter(id, folder);
            JsonConvert.PopulateObject(File.ReadAllText(Path.Combine(folder, "character.json")), character,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            if (string.IsNullOrWhiteSpace(character.FirstName) || string.IsNullOrWhiteSpace(character.LastName))
            {
                throw new FormatException("firstName and lastName are required");
            }
            if (character.Pronoun == VipPronoun.Undefined)
            {
                throw new FormatException("pronoun must be He or She");
            }
            character.FindOutfits();
            if (character.outfits.Count == 0 && !File.Exists(character.ImagePath("neutral")))
            {
                throw new FileNotFoundException("neutral.png is required, either directly in the folder or in an occupation folder");
            }

            character.AllowedOccupations = Combine(character.outfits.Count > 0 ? character.outfits.Keys : crewOccupations);
            if (character.Occupations.Count > 0)
            {
                character.AllowedOccupations &= Combine(character.Occupations);
            }
            if (character.AllowedOccupations == VipOccupation.None)
            {
                throw new FormatException("none of the listed occupations has images");
            }
            character.CheckRoles();
            character.CheckSkinTone();
            return character;
        }

        public Sprite Portrait(VipOccupation occupation, VipExpression expression)
        {
            string outfit = OutfitFor(occupation);
            return LoadSprite(outfit + expression.ToString().ToLowerInvariant()) ?? LoadSprite(outfit + "neutral");
        }

        public Sprite Miniature(VipOccupation occupation)
        {
            string outfit = OutfitFor(occupation);
            if (!miniatures.TryGetValue(outfit, out Sprite miniature))
            {
                miniature = LoadSprite(outfit + "miniature") ?? CropHead(LoadSprite(outfit + "neutral"));
                miniatures[outfit] = miniature;
            }
            return miniature;
        }

        /// <summary>Such a character would otherwise just never appear.</summary>
        private void CheckRoles()
        {
            foreach (string role in Roles)
            {
                if (role == null || !mainRoles.TryGetValue(role, out VipOccupation occupation))
                {
                    Plugin.Log.LogWarning($"{Id}: unknown role '{role}' never matches, use {string.Join(", ", mainRoles.Keys)}.");
                }
                else if ((AllowedOccupations & occupation) == 0)
                {
                    Plugin.Log.LogWarning($"{Id}: will never be cast as {role}, which needs images or an entry for {occupation}.");
                }
            }
        }

        private void CheckSkinTone()
        {
            if (SkinTone != VipSkinTone.Undefined && !crewSkinTones.Contains(SkinTone))
            {
                Plugin.Log.LogWarning($"{Id}: the game has no figures for skinTone '{SkinTone}', ignored. Use {string.Join(", ", crewSkinTones)}.");
                SkinTone = VipSkinTone.Undefined;
            }
        }

        private void FindOutfits()
        {
            foreach (string path in Directory.GetDirectories(folder))
            {
                string name = Path.GetFileName(path);
                VipOccupation occupation = crewOccupations.FirstOrDefault(
                    o => string.Equals(o.ToString(), name, StringComparison.OrdinalIgnoreCase));
                if (occupation == VipOccupation.None)
                {
                    Plugin.Log.LogWarning($"{Id}: folder '{name}' is not an occupation and is ignored.");
                }
                else if (!File.Exists(Path.Combine(path, "neutral.png")))
                {
                    Plugin.Log.LogWarning($"{Id}: outfit '{name}' has no neutral.png and is ignored.");
                }
                else
                {
                    outfits[occupation] = name + "/";
                }
            }
        }

        /// <summary>
        /// Crew in existing saves may have an occupation without images, for example after an outfit was removed.
        /// They get the plain images, or any outfit if there are none.
        /// </summary>
        private string OutfitFor(VipOccupation occupation)
        {
            if (outfits.TryGetValue(occupation, out string outfit))
            {
                return outfit;
            }
            return outfits.Count == 0 || File.Exists(ImagePath("neutral")) ? "" : outfits.OrderBy(o => o.Key).First().Value;
        }

        private static VipOccupation Combine(IEnumerable<VipOccupation> occupations)
        {
            return occupations.Aggregate(VipOccupation.None, (all, one) => all | one);
        }

        private string ImagePath(string name) => Path.Combine(folder, name + ".png");

        private Sprite LoadSprite(string name)
        {
            if (sprites.TryGetValue(name, out Sprite sprite))
            {
                return sprite;
            }

            string path = ImagePath(name);
            if (File.Exists(path))
            {
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true)
                {
                    name = $"{Id}/{name}",
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.DontUnloadUnusedAsset,
                };
                if (texture.LoadImage(File.ReadAllBytes(path)))
                {
                    sprite = CreateSprite(texture, new Rect(0, 0, texture.width, texture.height), 100f);
                }
                else
                {
                    Plugin.Log.LogError($"{path} is not a readable PNG.");
                    UnityEngine.Object.Destroy(texture);
                }
            }
            sprites[name] = sprite;
            return sprite;
        }

        private static Sprite CreateSprite(Texture2D texture, Rect rect, float pixelsPerUnit)
        {
            Sprite sprite = Sprite.Create(texture, rect, Vector2.one * 0.5f, pixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = texture.name;
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sprite;
        }

        /// <summary>Uses the topmost part of the figure as a square head shot.</summary>
        private static Sprite CropHead(Sprite portrait)
        {
            if (portrait == null)
            {
                return null;
            }

            Texture2D texture = portrait.texture;
            int width = texture.width;
            int height = texture.height;
            Color32[] pixels = texture.GetPixels32();

            int top = height - 1;
            while (top > 0 && !RowHasFigure(pixels, top, width))
            {
                top--;
            }

            int side = Mathf.Min(width, height, Mathf.RoundToInt((top + 1) * 0.36f));
            // Centre on the head only, arms and shoulders would pull the crop sideways.
            int headBottom = Mathf.Max(0, top - side / 2);
            long sum = 0;
            long count = 0;
            for (int y = headBottom; y <= top; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a > 127)
                    {
                        sum += x;
                        count++;
                    }
                }
            }
            int centre = count > 0 ? (int)(sum / count) : width / 2;
            int left = Mathf.Clamp(centre - side / 2, 0, width - side);
            int bottom = Mathf.Clamp(top + side / 20 - side, 0, height - side);
            return CreateSprite(texture, new Rect(left, bottom, side, side), 100f * side / MiniatureSize);
        }

        private static bool RowHasFigure(Color32[] pixels, int y, int width)
        {
            for (int x = 0; x < width; x++)
            {
                if (pixels[y * width + x].a > 127)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
