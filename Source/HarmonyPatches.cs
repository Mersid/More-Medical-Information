using System;
using HarmonyLib;
using JetBrains.Annotations;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreMedicalInformation;

// ReSharper disable InconsistentNaming

[HarmonyPatch]
[UsedImplicitly]
public static class HarmonyPatches
{
    [HarmonyPatch(typeof(HealthCardUtility), nameof(HealthCardUtility.GetPainTip))]
    [HarmonyPrefix]
    [UsedImplicitly]
    private static bool GetPainTip(Pawn pawn, ref string __result)
    {
        // Pain shock threshold doesn't have a translation key, it appears.

        __result = $"{"PainLevel".Translate()}: {pawn.health.hediffSet.CalculatePainUncapped() * 100:F2}%\n" +
                   $"Pain shock threshold: {pawn.GetStatValue(StatDefOf.PainShockThreshold) * 100:F2}%\n" +
                   $"Damage taken: {pawn.health.TotalDamage():F2}/{pawn.health.LethalDamageThreshold:F2}\n";

        string pawnDownCauses = pawn.health.GetReasonsPawnIsDowned();
        if (pawnDownCauses != "")
            __result += $"\n\n{$"Pawn is downed:\n{pawnDownCauses}".Colorize(HealthUtility.RedColor)}";

        // Return false to prevent the original method from running.
        return false;
    }
}
