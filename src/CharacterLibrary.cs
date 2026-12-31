using System;
using System.Collections.Generic;
using System.IO;
using AltShift.Exodus.VIP;

namespace BsgCustomCharacters
{
    /// <summary>
    /// All loaded characters and the link between them and the game's crew.
    /// The link is stored in the portrait's readable id, which the game saves but only uses as a pooling key.
    /// Saves therefore stay valid without this mod: the crew member just shows its original portrait.
    /// </summary>
    internal static class CharacterLibrary
    {
        private const string Marker = "|custom=";

        private static readonly Dictionary<string, CustomCharacter> characters = new Dictionary<string, CustomCharacter>();

        public static IReadOnlyCollection<CustomCharacter> All => characters.Values;

        public static void Load(string folder)
        {
            string[] folders = Directory.GetDirectories(folder);
            Array.Sort(folders, StringComparer.OrdinalIgnoreCase);
            foreach (string characterFolder in folders)
            {
                try
                {
                    CustomCharacter character = CustomCharacter.Load(characterFolder);
                    characters[character.Id] = character;
                }
                catch (Exception e)
                {
                    Plugin.Log.LogError($"Skipped character '{Path.GetFileName(characterFolder)}': {e.Message}");
                }
            }
        }

        public static string Mark(string readableId, CustomCharacter character) => readableId + Marker + character.Id;

        /// <summary>The custom character of a crew member, or null if it has none or its folder is gone.</summary>
        public static CustomCharacter Find(VipSpinePortraitState portrait)
        {
            string readableId = portrait?.HumanlyReadableId;
            int index = readableId?.LastIndexOf(Marker, StringComparison.Ordinal) ?? -1;
            if (index < 0)
            {
                return null;
            }
            characters.TryGetValue(readableId.Substring(index + Marker.Length), out CustomCharacter character);
            return character;
        }
    }
}
