using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class StyleRequiredGeneFix : Fix
{
    private static StyleRequiredGeneFix instance;

    public override string Id => "StyleRequiredGene";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(PawnStyleItemChooser), nameof(PawnStyleItemChooser.WantsToUseStyle))
                ?? throw new Exception("PawnStyleItemChooser.WantsToUseStyle not found"),
            postfix: new HarmonyMethod(typeof(StyleRequiredGeneFix), nameof(Postfix)));
    }

    public static void Postfix(Pawn pawn, StyleItemDef styleItemDef, ref bool __result)
    {
        if (!__result || styleItemDef == null || !instance.On)
        {
            return;
        }
        if (ModsConfig.AnomalyActive && styleItemDef.requiredMutant != null && pawn.mutant?.Def != styleItemDef.requiredMutant)
        {
            __result = false;
            return;
        }
        if (ModsConfig.BiotechActive && pawn.genes != null && styleItemDef.requiredGene != null && !pawn.genes.HasActiveGene(styleItemDef.requiredGene))
        {
            __result = false;
        }
    }
}
