using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Calcium.Client.Patches;

namespace Calcium.Client;

[BepInPlugin("com.hazeofdream.calcium", "Calcium", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource LogSource;
    internal static ConfigEntry<float> Volume;

    public override void Load()
    {
        LogSource = Log;
        Volume = Config.Bind("General", "Volume", 1f,
            new ConfigDescription("Volume of the drinking sound.", new AcceptableValueRange<float>(0f, 1f)));

        new RaidDrinkStartedPatch().Enable();
        new RaidDrinkFinishedPatch().Enable();
        new MenuDrinkPatch().Enable();
    }
}
