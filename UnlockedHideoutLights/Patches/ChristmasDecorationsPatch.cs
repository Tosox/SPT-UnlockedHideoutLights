using EFT;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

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
                var decorations = tree.HighlightTransform;
                for (var i = 0; i < decorations.childCount; i++)
                {
                    var child = decorations.GetChild(i);
                    child.gameObject.SetActive(child.GetComponent<HideoutInteractionTrigger>() == null);
                }

                decorations.gameObject.SetActive(true);
            }

            tree.gameObject.SetActive(show);
        }
    }
}
