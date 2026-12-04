using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MealStackIngredientsFix : Fix
{
    private static MealStackIngredientsFix instance;

    public override string Id => "MealStackIngredients";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(CompIngredients), nameof(CompIngredients.PreAbsorbStack), new[] { typeof(Thing), typeof(int) })
                ?? throw new Exception("CompIngredients.PreAbsorbStack not found"),
            prefix: new HarmonyMethod(typeof(MealStackIngredientsFix), nameof(Prefix)));
    }

    public static bool Prefix(int count)
    {
        return !instance.On || count > 0;
    }
}
