using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MoreMedicalInformation;

public static class HediffSetExtensions
{
    /// <summary>
    /// Calculates the total pain based on the provided <see cref="HediffSet"/> without capping the resulting factor.
    /// This is adapted from <see cref="HediffSet.CalculatePain"/> to include uncapped pain calculations.
    /// </summary>
    /// <param name="hediffSet">The set of health conditions for the pawn for which pain is being calculated.</param>
    /// <returns>The total uncapped pain level as a float value.</returns>
    public static float CalculatePainUncapped(this HediffSet hediffSet)
    {
        if (!hediffSet.pawn.RaceProps.IsFlesh || hediffSet.pawn.Dead)
            return 0.0f;
        float num = 0.0f;
        foreach (Hediff hediff in hediffSet.hediffs)
            num += hediff.PainOffset;

        if (hediffSet.pawn.genes != null)
            num += hediffSet.pawn.genes.PainOffset;
        if (hediffSet.pawn.story?.traits != null)
        {
            List<Trait> allTraits = hediffSet.pawn.story.traits.allTraits;
            foreach (Trait trait in allTraits)
                num += trait.CurrentData.painOffset;
        }

        foreach (Hediff hediff in hediffSet.hediffs)
            num *= hediff.PainFactor;

        if (hediffSet.pawn.genes != null)
            num *= hediffSet.pawn.genes.PainFactor;
        if (hediffSet.pawn.story?.traits != null)
        {
            List<Trait> allTraits = hediffSet.pawn.story.traits.allTraits;
            foreach (Trait trait in allTraits)
                num *= trait.CurrentData.painFactor;
        }

        return num;
    }
}