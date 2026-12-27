using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using MedEffect = EFT.HealthSystem.OfflineHealthController.MedEffect;

namespace Calcium.Client.Patches;

/// <summary>Outside a raid items are used up instantly, so the sound and the cure happen together.</summary>
internal class MenuDrinkPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(MedEffect), nameof(MedEffect.Started));

    [PatchPostfix]
    private static void Postfix(MedEffect __instance)
    {
        if (__instance.MedItem?.StringTemplateId != Milk.TemplateId)
        {
            return;
        }

        DrinkSound.Play();

        var curable = __instance._health._effects.Where(e => e.Existing && Milk.CuredEffects.Contains(e.GetIl2CppType().Name));
        foreach (var effect in curable.ToList())
        {
            effect.Remove();
        }
    }
}
