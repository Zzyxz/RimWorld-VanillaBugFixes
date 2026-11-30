using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class GrowthLetterNoTraitFix : Fix
{
    private static GrowthLetterNoTraitFix instance;

    public override string Id => "GrowthLetterNoTrait";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(ChoiceLetter_GrowthMoment), nameof(ChoiceLetter_GrowthMoment.MakeChoices))
                ?? throw new Exception("ChoiceLetter_GrowthMoment.MakeChoices not found"),
            postfix: new HarmonyMethod(typeof(GrowthLetterNoTraitFix), nameof(Postfix)));
    }

    public static void Postfix(ChoiceLetter_GrowthMoment __instance)
    {
        if (instance.On && __instance.chosenTrait == ChoiceLetter_GrowthMoment.NoTrait)
        {
            __instance.chosenTrait = null;
        }
    }
}
