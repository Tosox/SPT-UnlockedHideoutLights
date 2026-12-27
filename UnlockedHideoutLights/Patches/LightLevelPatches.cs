using EFT.Hideout;
using EFT.Utilities;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace Tosox.UnlockedHideoutLights.Patches
{
    internal static class LightLevels
    {
        private static readonly ELightingLevel[] Unlockable =
        [
            ELightingLevel.Candles,
            ELightingLevel.LightBulbs,
            ELightingLevel.FluorescentLamps,
            ELightingLevel.ChristmasLights,
            ELightingLevel.HalloweenLights
        ];

        internal static void UnlockAll(HideoutController controller, HideoutScreenOverlay overlay)
        {
            foreach (var level in Unlockable)
            {
                controller.AddNewLightingLevel(level, false);
                overlay?.AddLightingLevel(level, false);

                // The event buttons hide themselves while their event isn't active
                if (overlay != null && overlay._changeLightPanel._lightButtons[level].TryGetComponent<EventObject>(out var eventObject))
                    eventObject.enabled = false;
            }
        }
    }

    internal class InitHideoutAreasPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.InitHideoutAreas));
        }

        [PatchPostfix]
        public static void Postfix(HideoutController __instance, HideoutScreenOverlay ____hideoutScreenOverlay)
        {
            LightLevels.UnlockAll(__instance, ____hideoutScreenOverlay);
        }
    }

    internal class RefreshLightLevelsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.RefreshLightLevels));
        }

        [PatchPostfix]
        public static void Postfix(HideoutController __instance, HideoutScreenOverlay ____hideoutScreenOverlay)
        {
            LightLevels.UnlockAll(__instance, ____hideoutScreenOverlay);
        }
    }
}
