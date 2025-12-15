using System.Linq;
using System.Text;
using RimWorld;
using Verse;

namespace MoreMedicalInformation;

// ReSharper disable once InconsistentNaming
public static class Pawn_HealthTrackerExtensions
{
    /// <summary>
    /// Provides reasons why a pawn is downed based on their health conditions.
    /// </summary>
    /// <param name="healthTracker">The health tracker of the pawn being evaluated.</param>
    /// <returns>A string containing detailed information about the causes of the pawn's downed state.</returns>
    /// <seealso cref="Pawn_HealthTracker.ShouldBeDowned"/>
    public static string GetReasonsPawnIsDowned(this Pawn_HealthTracker healthTracker)
    {
        StringBuilder stringBuilder = new StringBuilder();
        if (healthTracker.InPainShock)
            stringBuilder.AppendLine($"- Pain level ({healthTracker.hediffSet.CalculatePainUncapped() * 100:F2}%) is above the pain shock threshold ({healthTracker.hediffSet.pawn.GetStatValue(StatDefOf.PainShockThreshold) * 100:F2}%)");

        if (!healthTracker.capacities.CanBeAwake)
        {
            if (healthTracker.capacities.GetLevel(PawnCapacityDefOf.Consciousness) < 0.3)
                stringBuilder.AppendLine($"- Consciousness level ({healthTracker.capacities.GetLevel(PawnCapacityDefOf.Consciousness) * 100:F2}%) is below 30%");

            if (healthTracker.hediffSet.pawn.IsDeactivated())
                stringBuilder.AppendLine("- Pawn is deactivated");
        }

        if (!healthTracker.capacities.CapableOf(PawnCapacityDefOf.Moving))
            stringBuilder.AppendLine($"- Movement capability ({healthTracker.capacities.GetLevel(PawnCapacityDefOf.Moving) * 100:F2}%) is below the minimum threshold ({PawnCapacityDefOf.Moving.minForCapable * 100:F2}%)");

        if (healthTracker.hediffSet.pawn.RaceProps.doesntMove)
            stringBuilder.AppendLine("- Pawn's race is incapable of moving");

        if (healthTracker.hediffSet.pawn.ageTracker.CurLifeStage.alwaysDowned)
            stringBuilder.AppendLine("- Pawn's life stage is always downed");

        return stringBuilder.ToString();
    }

    /// <summary>
    /// Returns the total amount of damage dealt to the pawn. This uses the same algorithm as in
    /// <see cref="Pawn_HealthTracker.ShouldBeDeadFromLethalDamageThreshold"/> for the purposes of calculating the
    /// lethal damage threshold.
    /// </summary>
    /// <param name="healthTracker">The health tracker of the pawn whose total damage is being evaluated.</param>
    /// <returns>The total damage this pawn has from injuries.</returns>
    public static float TotalDamage(this Pawn_HealthTracker healthTracker)
    {
        float totalDamage = healthTracker.hediffSet.hediffs.OfType<Hediff_Injury>().Sum(t => t.Severity);
        return totalDamage;
    }
}