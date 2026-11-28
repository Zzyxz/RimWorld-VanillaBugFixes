using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class OverseerRemoveBandwidthFix : Fix
{
    private static OverseerRemoveBandwidthFix instance;
    private static AccessTools.FieldRef<Pawn_RelationsTracker, Pawn> ownerField;

    public override string Id => "OverseerRemoveBandwidth";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        ownerField = AccessTools.FieldRefAccess<Pawn_RelationsTracker, Pawn>("pawn");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Pawn_RelationsTracker), nameof(Pawn_RelationsTracker.TryRemoveDirectRelation), new[] { typeof(PawnRelationDef), typeof(Pawn) })
                ?? throw new Exception("Pawn_RelationsTracker.TryRemoveDirectRelation not found"),
            postfix: new HarmonyMethod(typeof(OverseerRemoveBandwidthFix), nameof(RemovePostfix)));
    }

    public static void RemovePostfix(Pawn_RelationsTracker __instance, bool __result, PawnRelationDef def, Pawn otherPawn)
    {
        if (!__result || def != PawnRelationDefOf.Overseer || !instance.On)
        {
            return;
        }
        Pawn owner = ownerField(__instance);
        if (owner != null && MechanitorUtility.IsMechanitor(owner))
        {
            owner.mechanitor.Notify_BandwidthChanged();
        }
        else if (otherPawn != null && MechanitorUtility.IsMechanitor(otherPawn))
        {
            otherPawn.mechanitor.Notify_BandwidthChanged();
        }
    }
}
