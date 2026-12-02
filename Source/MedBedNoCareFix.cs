using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MedBedNoCareFix : Fix
{
    private static MedBedNoCareFix instance;

    public override string Id => "MedBedNoCare";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Building_Bed), nameof(Building_Bed.GetBedRestFloatMenuOption), new[] { typeof(Pawn) })
                ?? throw new Exception("Building_Bed.GetBedRestFloatMenuOption not found"),
            postfix: new HarmonyMethod(typeof(MedBedNoCareFix), nameof(Postfix)));
    }

    public static void Postfix(Building_Bed __instance, Pawn myPawn, ref FloatMenuOption __result)
    {
        if (__result?.action == null || !instance.On || !__instance.Medical || HealthAIUtility.ShouldEverReceiveMedicalCareFromPlayer(myPawn))
        {
            return;
        }
        __result = new FloatMenuOption("UseMedicalBed".Translate() + " (" + "MedicalCareDisabled".Translate() + ")", null);
    }
}
