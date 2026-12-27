using EFT;
using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Tosox.UnlockedHideoutLights.Patches
{
    internal class ChristmasDecorationsPatch : ModulePatch
    {
        private const int BuiltLevel = 1;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.SetLightLevel));
        }

        [PatchPostfix]
        public static void Postfix(HideoutController __instance, ELightingLevel level)
        {
            if (!__instance.Areas.TryGetValue(EAreaType.ChristmasIllumination, out var area))
                return;

            // The player built the tree, so the game takes care of it
            var tree = area.AreaLevels[BuiltLevel];
            if (tree == area.CurrentLevel)
                return;

            var show = level == ELightingLevel.ChristmasLights;
            if (show)
            {
                // Leave out the trigger, the area can't be interacted with
                foreach (Transform child in tree.HighlightTransform)
                    child.gameObject.SetActive(child.GetComponent<HideoutInteractionTrigger>() == null);

                tree.HighlightTransform.gameObject.SetActive(true);
            }

            tree.gameObject.SetActive(show);
        }
    }
}
