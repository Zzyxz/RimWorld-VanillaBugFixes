using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class RemoveHediffNoTargetFix : Fix
{
    private static RemoveHediffNoTargetFix instance;

    public override string Id => "RemoveHediffNoTarget";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Recipe_Surgery), nameof(Recipe_Surgery.CompletableEver), new[] { typeof(Pawn) })
                ?? throw new Exception("Recipe_Surgery.CompletableEver not found"),
            postfix: new HarmonyMethod(typeof(RemoveHediffNoTargetFix), nameof(Postfix)));
    }

    public static void Postfix(Recipe_Surgery __instance, Pawn surgeryTarget, ref bool __result)
    {
        if (!__result || !instance.On || __instance.GetType() != typeof(Recipe_RemoveHediff))
        {
            return;
        }
        RecipeDef recipe = __instance.recipe;
        if (recipe == null || recipe.targetsBodyPart || recipe.removesHediff == null || surgeryTarget?.health?.hediffSet == null)
        {
            return;
        }
        List<Hediff> hediffs = surgeryTarget.health.hediffSet.hediffs;
        for (int i = 0; i < hediffs.Count; i++)
        {
            if (hediffs[i].def == recipe.removesHediff && hediffs[i].Visible)
            {
                return;
            }
        }
        __result = false;
    }
}
