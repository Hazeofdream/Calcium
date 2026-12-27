using System.Reflection;
using HarmonyLib;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Health;

namespace Calcium.Server;

/// <summary>Saves the cure to the profile when milk is drunk outside a raid. Raids save their own health.</summary>
public class MenuDrinkPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(HealthController), nameof(HealthController.OffRaidEat));

    [PatchPrefix]
    public static void Prefix(PmcData pmcData, OffraidEatRequestData request)
    {
        var item = pmcData.Inventory?.Items?.FirstOrDefault(i => i.Id == request.Item);
        if (item?.Template.ToString() != Milk.TemplateId)
        {
            return;
        }

        foreach (var part in pmcData.Health?.BodyParts?.Values.ToList() ?? [])
        {
            foreach (var effect in Milk.CuredEffects)
            {
                part.Effects?.Remove(effect);
            }
        }
    }
}
