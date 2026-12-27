using BepInEx;
using BepInEx.Unity.IL2CPP;
using Tosox.UnlockedHideoutLights.Patches;

namespace Tosox.UnlockedHideoutLights
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            new InitHideoutAreasPatch().Enable();
            new RefreshLightLevelsPatch().Enable();
            new ChristmasDecorationsPatch().Enable();
            new AmbianceEnergyPatch().Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
