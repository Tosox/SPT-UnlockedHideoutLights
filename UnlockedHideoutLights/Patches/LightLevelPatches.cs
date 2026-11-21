using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace Tosox.UnlockedHideoutLights.Patches
{
    internal static class LightLevels
    {
        private static readonly ELightingLevel[] Unlockable =
        {
            ELightingLevel.Candles,
            ELightingLevel.LightBulbs,
            ELightingLevel.FluorescentLamps
        };

        internal static void UnlockAll(HideoutController controller)
        {
            foreach (var level in Unlockable)
                controller.AddNewLightingLevel(level, false);
        }
    }

    internal class InitHideoutAreasPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.InitHideoutAreas));
        }

        [PatchPostfix]
        public static void Postfix(HideoutController __instance)
        {
            LightLevels.UnlockAll(__instance);
        }
    }

    internal class RefreshLightLevelsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.RefreshLightLevels));
        }

        [PatchPostfix]
        public static void Postfix(HideoutController __instance)
        {
            LightLevels.UnlockAll(__instance);
        }
    }
}
