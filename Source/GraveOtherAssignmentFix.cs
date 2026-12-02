using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class GraveOtherAssignmentFix : Fix
{
    private static GraveOtherAssignmentFix instance;

    public override string Id => "GraveOtherAssignment";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Building_Grave), nameof(Building_Grave.Notify_HauledTo))
                ?? throw new Exception("Building_Grave.Notify_HauledTo not found"),
            postfix: new HarmonyMethod(typeof(GraveOtherAssignmentFix), nameof(Postfix)));
    }

    public static void Postfix(Building_Grave __instance, Thing thing)
    {
        if (!instance.On || !(thing is Corpse corpse))
        {
            return;
        }
        Pawn_Ownership ownership = corpse.InnerPawn?.ownership;
        if (ownership != null && ownership.AssignedGrave != null && ownership.AssignedGrave != __instance)
        {
            ownership.UnclaimGrave();
        }
    }
}
