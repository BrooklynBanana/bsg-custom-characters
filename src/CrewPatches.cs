using System;
using AltShift.Exodus.GameStates;
using AltShift.Exodus.VIP;
using AltShift.Maths.Randomization;
using HarmonyLib;

namespace BsgCustomCharacters
{
    /// <summary>Turns newly generated crew members into custom characters.</summary>
    [HarmonyPatch(typeof(VIPState), "PrepareNewNdProperties")]
    internal static class CastNewCrewPatch
    {
        private static void Prefix(VIPState __instance, SeededRandomizer _randomizer, bool _useAuthoredName,
            ref VipSkinTone? _forcedSkinTone, out CustomCharacter __state)
        {
            __state = null;
            if (__instance.Group != VipGroup.PlayingCharacters || _useAuthoredName || __instance.PortraitState != null)
            {
                return;
            }

            try
            {
                CustomCharacter character = Casting.Pick(__instance, _randomizer.Seed);
                if (character == null)
                {
                    return;
                }
                Members.SetPronoun(__instance, character.Pronoun);
                Members.SetOccupation(__instance, Casting.RestrictOccupation(__instance, character));
                if (character.SkinTone != VipSkinTone.Undefined)
                {
                    _forcedSkinTone = character.SkinTone;
                }
                __state = character;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Casting failed, keeping the original crew member: {e}");
            }
        }

        private static void Postfix(VIPState __instance, CustomCharacter __state)
        {
            if (__state == null)
            {
                return;
            }
            Members.SetReadableId(__instance.PortraitState,
                CharacterLibrary.Mark(__instance.PortraitState.HumanlyReadableId, __state));
            Members.SetFirstName(__instance, __state.FirstName);
            Members.SetLastName(__instance, __state.LastName);
            // The tutorial forces its own portraits, which may come with the other pronoun.
            Members.SetPronoun(__instance, __state.Pronoun);
            CallsignPatch.Apply(__instance);
            Plugin.Log.LogInfo($"Cast '{__state.Id}' as {__instance.Definition?.Id} ({__instance.Occupation}).");
        }
    }

    /// <summary>
    /// Runs whenever the game sets a nickname and after loading a save. Only the shown nickname is replaced,
    /// the saved key stays original.
    /// </summary>
    [HarmonyPatch(typeof(VIPState), nameof(VIPState.SetNickNameKey))]
    internal static class CallsignPatch
    {
        private static void Postfix(VIPState __instance)
        {
            if (Apply(__instance))
            {
                __instance.RefreshTags();
            }
        }

        public static bool Apply(VIPState vip)
        {
            string callsign = CharacterLibrary.Find(vip.PortraitState)?.Callsign;
            if (string.IsNullOrWhiteSpace(callsign))
            {
                return false;
            }
            Members.SetNickname(vip, callsign);
            return true;
        }
    }

    /// <summary>Recruits that were only offered do not pass here, so they stay available.</summary>
    [HarmonyPatch(typeof(RunState), nameof(RunState.AddVIP))]
    internal static class JoinedCrewPatch
    {
        private static void Postfix(RunState __instance, VIPState _state) => Casting.MarkJoined(__instance, _state);
    }
}
