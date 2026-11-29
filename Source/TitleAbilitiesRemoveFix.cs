using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class TitleAbilitiesRemoveFix : Fix
{
    private static TitleAbilitiesRemoveFix instance;
    private static AccessTools.FieldRef<Pawn_RoyaltyTracker, Pawn> ownerField;

    public override string Id => "TitleAbilitiesRemove";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        ownerField = AccessTools.FieldRefAccess<Pawn_RoyaltyTracker, Pawn>("pawn");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Pawn_RoyaltyTracker), "OnPostTitleChanged")
                ?? throw new Exception("Pawn_RoyaltyTracker.OnPostTitleChanged not found"),
            postfix: new HarmonyMethod(typeof(TitleAbilitiesRemoveFix), nameof(PostTitleChanged)));
    }

    public static void PostTitleChanged(Pawn_RoyaltyTracker __instance, RoyalTitleDef newTitle)
    {
        if (newTitle != null || !instance.On)
        {
            return;
        }
        __instance.UpdateAvailableAbilities();
        ownerField(__instance)?.abilities?.Notify_TemporaryAbilitiesChanged();
    }
}
