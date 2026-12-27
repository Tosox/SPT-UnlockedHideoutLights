using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Tosox.UnlockedHideoutLights.Patches
{
    internal class AmbianceEnergyPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AmbianceController), nameof(AmbianceController.EnergySupplyChanged));
        }

        [PatchPrefix]
        public static void Prefix(ref bool isOn)
        {
            isOn = true;
        }
    }
}
