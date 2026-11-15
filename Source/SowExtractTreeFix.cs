using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace VanillaBugFixes;

public class SowExtractTreeFix : Fix
{
    private static SowExtractTreeFix instance;

    public override string Id => "SowExtractTree";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(WorkGiver_GrowerSow), nameof(WorkGiver_GrowerSow.JobOnCell), new[] { typeof(Pawn), typeof(IntVec3), typeof(bool) })
                ?? throw new Exception("WorkGiver_GrowerSow.JobOnCell not found"),
            postfix: new HarmonyMethod(typeof(SowExtractTreeFix), nameof(Postfix)));
    }

    public static void Postfix(ref Job __result)
    {
        if (!instance.On || __result == null || __result.def != JobDefOf.CutPlant)
        {
            return;
        }
        if (__result.targetA.Thing is Plant plant && plant.MapHeld != null && PlantUtility.TreeMarkedForExtraction(plant))
        {
            __result = null;
        }
    }
}
