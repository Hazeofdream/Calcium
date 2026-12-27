using System.Reflection;
using EFT.HealthSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using MedEffect = EFT.HealthSystem.ActiveHealthController.MedEffect;

namespace Calcium.Client.Patches;

internal class RaidDrinkStartedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(MedEffect), nameof(MedEffect.Started));

    [PatchPostfix]
    private static void Postfix(MedEffect __instance)
    {
        if (IsOwnMilk(__instance))
        {
            DrinkSound.PlayWithAnimation(__instance.WorkStateTime);
        }
    }

    internal static bool IsOwnMilk(MedEffect effect) =>
        effect.MedItem?.StringTemplateId == Milk.TemplateId && effect.HealthController.Player.IsYourPlayer;
}

internal class RaidDrinkFinishedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(MedEffect), nameof(MedEffect.Residue));

    [PatchPostfix]
    private static void Postfix(MedEffect __instance)
    {
        if (!RaidDrinkStartedPatch.IsOwnMilk(__instance))
        {
            return;
        }

        if (__instance._wasInterrupted)
        {
            DrinkSound.Stop();
        }
        else
        {
            Cure(__instance.HealthController);
        }
    }

    private static void Cure(ActiveHealthController health)
    {
        // A heavy bleed leaves a fresh wound once it is fully removed, so finish those before curing the rest
        foreach (var bleed in FindCurable(health).Where(e => e is ActiveHealthController.HeavyBleeding))
        {
            bleed.ForceRemove();
        }

        foreach (var effect in FindCurable(health))
        {
            // Curing a fracture already ends the pain it caused
            if (effect.Existing)
            {
                effect.ForceResidue();
            }
        }
    }

    private static List<ActiveHealthController.Effect> FindCurable(ActiveHealthController health) =>
        health._effects.Where(e => e.Existing && Milk.CuredEffects.Contains(e.GetIl2CppType().Name)).ToList();
}
