using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class PortraitDirtyOffscreenFix : Fix
{
    private static PortraitDirtyOffscreenFix instance;

    private static AccessTools.FieldRef<PawnRenderer, Pawn> pawnRef;

    public override string Id => "PortraitDirtyOffscreen";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        pawnRef = AccessTools.FieldRefAccess<PawnRenderer, Pawn>("pawn") ?? throw new Exception("PawnRenderer.pawn not found");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(PawnRenderer), nameof(PawnRenderer.SetAllGraphicsDirty))
                ?? throw new Exception("PawnRenderer.SetAllGraphicsDirty not found"),
            prefix: new HarmonyMethod(typeof(PortraitDirtyOffscreenFix), nameof(Prefix)));
    }

    public static void Prefix(PawnRenderer __instance)
    {
        if (!instance.On)
        {
            return;
        }
        PawnRenderer renderer = __instance;
        LongEventHandler.ExecuteWhenFinished(() =>
        {
            if (!renderer.renderTree.Resolved)
            {
                Pawn pawn = pawnRef(renderer);
                PortraitsCache.SetDirty(pawn);
                GlobalTextureAtlasManager.TryMarkPawnFrameSetDirty(pawn);
            }
        });
    }
}
