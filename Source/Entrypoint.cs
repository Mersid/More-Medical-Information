using HarmonyLib;
using JetBrains.Annotations;
using Verse;

namespace MoreMedicalInformation;

[StaticConstructorOnStartup]
[UsedImplicitly]
public static class Entrypoint
{
    static Entrypoint()
    {
        Harmony harmony = new Harmony("Mersid.MoreMedicalInformation");
        harmony.PatchAll();
    }
}