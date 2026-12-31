using System.Linq;
using AltShift.Exodus.Config;
using AltShift.Exodus.VIP;
using AltShift.GameObjects;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace BsgCustomCharacters
{
    /// <summary>Large portrait: use the game's own still image prefab instead of the composed Spine figure.</summary>
    [HarmonyPatch(typeof(VipSpinePortraitState), nameof(VipSpinePortraitState.InstantiateInAsync))]
    internal static class LargePortraitPatch
    {
        private static bool Prefix(VipSpinePortraitState __instance, Transform _transform,
            ref UniTask<VIPSpinePortrait> __result)
        {
            CustomCharacter character = CharacterLibrary.Find(__instance);
            if (character == null || IsMiniatureCapture(_transform))
            {
                return true;
            }

            VIPSpinePortrait portrait = SpineConfiguration.Me.StaticPortraitPrefabDefinition
                .InstantiateInSync<VIPSpinePortrait>(_transform);
            // Keeps the figure standing centred on the bottom edge, whatever the image's proportions are.
            Members.StaticImage(portrait).preserveAspect = true;
            portrait.SetStaticPortraitSprite(character.Portrait(__instance.Occupation, __instance.expression));
            __result = UniTask.FromResult(portrait);
            return false;
        }

        // The miniature camera needs a Spine figure. Its result is kept as fallback for a removed character folder.
        private static bool IsMiniatureCapture(Transform parent)
        {
            VipSpinePortraitCaptureTool tool = AbstractSingletonBehaviour<VipSpinePortraitCaptureTool>.Instance;
            return tool != null && Members.CaptureContainer(tool) == parent;
        }
    }

    [HarmonyPatch(typeof(VipSpinePortraitState), nameof(VipSpinePortraitState.PortraitSprite), MethodType.Getter)]
    internal static class MiniaturePatch
    {
        private static bool Prefix(VipSpinePortraitState __instance, ref Sprite __result)
        {
            Sprite miniature = CharacterLibrary.Find(__instance)?.Miniature(__instance.Occupation);
            if (miniature == null)
            {
                return true;
            }
            __result = miniature;
            return false;
        }
    }

    [HarmonyPatch(typeof(VIPSpineViz), nameof(VIPSpineViz.SetExpressionTo))]
    internal static class ExpressionPatch
    {
        private static bool Prefix(VIPSpineViz __instance, VipExpression _currentExpression, VipExpression? _otherExpression)
        {
            VIPSpinePortrait portrait = Members.SpinePortrait(__instance);
            CustomCharacter character = CharacterLibrary.Find(__instance.AttachedObject?.PortraitState);
            if (character == null || portrait == null || !portrait.IsStaticPortrait)
            {
                return true;
            }
            portrait.SetStaticPortraitSprite(character.Portrait(
                __instance.AttachedObject.PortraitState.Occupation, _otherExpression ?? _currentExpression));
            return false;
        }
    }

    /// <summary>The game only greys out Spine portraits, still images need it added.</summary>
    [HarmonyPatch(typeof(VIPSpineViz))]
    internal static class GrayscalePatch
    {
        /// <summary>The material the game uses for its own grey miniatures.</summary>
        private const string GameMaterialName = "DefaultUIGrayscale";

        private static Material grayMaterial;

        [HarmonyPostfix]
        [HarmonyPatch("UpdateMaterial")]
        private static void AfterUpdateMaterial(VIPSpineViz __instance) => Apply(__instance);

        // The portrait arrives after the first UpdateMaterial call.
        [HarmonyPostfix]
        [HarmonyPatch("InitSpinePortraitAsync")]
        private static void AfterInit(VIPSpineViz __instance, ref UniTask __result)
        {
            __result = ApplyAfter(__instance, __result);
        }

        private static async UniTask ApplyAfter(VIPSpineViz viz, UniTask init)
        {
            await init;
            Apply(viz);
        }

        private static void Apply(VIPSpineViz viz)
        {
            VIPSpinePortrait portrait = Members.SpinePortrait(viz);
            if (portrait == null || CharacterLibrary.Find(viz.AttachedObject?.PortraitState) == null)
            {
                return;
            }
            // The game only ever uses fully coloured or fully grey, so one shared material is enough.
            // Changing a value on it instead would not reach the copies Unity makes for masked images.
            Members.StaticImage(portrait).material = Members.Grayscale(viz) > 0f ? GrayMaterial() : null;
        }

        private static Material GrayMaterial()
        {
            if (grayMaterial == null)
            {
                Material source = Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault(m => m.name == GameMaterialName);
                if (source == null)
                {
                    Plugin.Log.LogWarning($"Material {GameMaterialName} not found, portraits stay coloured.");
                    return null;
                }
                grayMaterial = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                grayMaterial.SetFloat("_Grayscale", 1f);
            }
            return grayMaterial;
        }
    }
}
