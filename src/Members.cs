using System;
using AltShift.Exodus.VIP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace BsgCustomCharacters
{
    /// <summary>Access to the non-public game members this mod needs. A missing one fails loudly at startup.</summary>
    internal static class Members
    {
        public static readonly Action<VIPState, string> SetFirstName = Setter<VIPState, string>(nameof(VIPState.FirstName));
        public static readonly Action<VIPState, string> SetLastName = Setter<VIPState, string>(nameof(VIPState.LastName));
        public static readonly Action<VIPState, string> SetNickname = Setter<VIPState, string>(nameof(VIPState.Nickname));
        public static readonly Action<VIPState, VipPronoun> SetPronoun = Setter<VIPState, VipPronoun>(nameof(VIPState.Pronoun));
        public static readonly Action<VIPState, VipOccupation> SetOccupation = Setter<VIPState, VipOccupation>(nameof(VIPState.Occupation));

        public static readonly Action<VipSpinePortraitState, string> SetReadableId =
            Setter<VipSpinePortraitState, string>(nameof(VipSpinePortraitState.HumanlyReadableId));

        public static readonly AccessTools.FieldRef<VIPSpineViz, VIPSpinePortrait> SpinePortrait =
            AccessTools.FieldRefAccess<VIPSpineViz, VIPSpinePortrait>("spinePortrait");

        public static readonly AccessTools.FieldRef<AbstractVipPortraitViz, float> Grayscale =
            AccessTools.FieldRefAccess<AbstractVipPortraitViz, float>("grayscale");

        public static readonly AccessTools.FieldRef<VIPSpinePortrait, Image> StaticImage =
            AccessTools.FieldRefAccess<VIPSpinePortrait, Image>("staticPortraitImage");

        public static readonly AccessTools.FieldRef<VipSpinePortraitCaptureTool, Transform> CaptureContainer =
            AccessTools.FieldRefAccess<VipSpinePortraitCaptureTool, Transform>("portraitContainer");

        private static Action<TOwner, TValue> Setter<TOwner, TValue>(string property)
        {
            return AccessTools.MethodDelegate<Action<TOwner, TValue>>(AccessTools.PropertySetter(typeof(TOwner), property));
        }
    }
}
