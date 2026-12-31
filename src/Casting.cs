using System;
using System.Collections.Generic;
using System.Linq;
using AltShift.Collections;
using AltShift.Exodus.Config;
using AltShift.Exodus.GameStates;
using AltShift.Exodus.Shops;
using AltShift.Exodus.Tools;
using AltShift.Exodus.VIP;
using UnityEngine;

namespace BsgCustomCharacters
{
    /// <summary>Decides which custom character a newly generated crew member becomes.</summary>
    internal static class Casting
    {
        /// <summary>
        /// Prefix of the run variables that remember everyone who ever joined the crew, so nobody returns after
        /// dying or leaving. The game saves these variables and ignores unknown ones, also without this mod.
        /// </summary>
        private const string JoinedPrefix = "bsgcustomcharacters/";

        // New recruits only show up in the crew or shop lists after they were created, so remember this frame's picks.
        private static readonly HashSet<string> castThisFrame = new HashSet<string>();
        private static int castFrame = -1;

        public static CustomCharacter Pick(VIPState vip, int seed)
        {
            HashSet<string> taken = TakenCharacters();
            string role = null;
            vip.Definition?.TryGetStringTagValue("role", out role);
            VipOccupation possible = PossibleOccupations(vip);

            List<CustomCharacter> candidates = CharacterLibrary.All
                .Where(c => c.Enabled && !taken.Contains(c.Id))
                .Where(c => vip.Pronoun == VipPronoun.Undefined || vip.Pronoun == c.Pronoun)
                .Where(c => (c.AllowedOccupations & possible) != 0)
                .ToList();

            // Main roles and the recruit pool are separate: a main role without its own character stays original.
            List<CustomCharacter> matching = string.IsNullOrEmpty(role)
                ? candidates.Where(c => c.Roles.Count == 0).ToList()
                : candidates.Where(c => c.Roles.Contains(role, StringComparer.OrdinalIgnoreCase)).ToList();
            if (matching.Count == 0)
            {
                return null;
            }

            // Own randomizer: drawing from the game's one would change the rest of the seeded run.
            CustomCharacter character = matching[new System.Random(seed).Next(matching.Count)];
            castThisFrame.Add(character.Id);
            return character;
        }

        /// <summary>Narrows the crew member's occupation to what the character allows. The game picks one of the rest.</summary>
        public static VipOccupation RestrictOccupation(VIPState vip, CustomCharacter character)
        {
            return character.AllowedOccupations & PossibleOccupations(vip);
        }

        public static void MarkJoined(RunState run, VIPState vip)
        {
            CustomCharacter character = CharacterLibrary.Find(vip?.PortraitState);
            if (character != null)
            {
                run.contextVariables.ModifyVariable(VariableModifierOperator.Set, JoinedPrefix + character.Id, true);
            }
        }

        private static VipOccupation PossibleOccupations(VIPState vip)
        {
            return vip.Occupation != VipOccupation.None
                ? vip.Occupation
                : SpineConfiguration.Me.GetEligibleOccupationForGroup(vip.Group);
        }

        private static HashSet<string> TakenCharacters()
        {
            if (castFrame != Time.frameCount)
            {
                castFrame = Time.frameCount;
                castThisFrame.Clear();
            }

            var taken = new HashSet<string>(castThisFrame);
            RunState run = RunState.Current;
            if (run == null)
            {
                return taken;
            }

            foreach (KeyValuePair<string, SerializableUnion> variable in run.contextVariables)
            {
                if (variable.Key.StartsWith(JoinedPrefix, StringComparison.Ordinal) && variable.Value.BoolValue)
                {
                    taken.Add(variable.Key.Substring(JoinedPrefix.Length));
                }
            }
            if (run.VIPStateList != null)
            {
                foreach (VIPState vip in run.VIPStateList)
                {
                    AddTaken(taken, vip);
                }
            }
            if (run.CurrentShop != null)
            {
                foreach (ShopItem item in run.CurrentShop.PurchasableItems)
                {
                    AddTaken(taken, item?.vipState);
                }
            }
            return taken;
        }

        private static void AddTaken(HashSet<string> taken, VIPState vip)
        {
            CustomCharacter character = CharacterLibrary.Find(vip?.PortraitState);
            if (character != null)
            {
                taken.Add(character.Id);
            }
        }
    }
}
