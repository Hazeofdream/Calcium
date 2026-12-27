namespace Calcium;

internal static class Milk
{
    public const string TemplateId = "575146b724597720a27126d5";

    // Effect class names, which are also the keys the profile saves them under.
    // Effects driven by weight, stamina, energy or hydration are left to the game.
    public static readonly HashSet<string> CuredEffects =
    [
        "LightBleeding", "HeavyBleeding", "Wound", "Fracture", "Pain",
        "Contusion", "Disorientation", "Stun", "Flash", "SandingScreen",
        "Tremor", "TunnelVision", "PanicEffect",
        "Intoxication", "LethalIntoxication", "RadExposure", "ZombieInfection",
        "TearGasWeak", "TearGasStrong", "Frostbite",
        "MildMusclePain", "SevereMusclePain"
    ];
}
