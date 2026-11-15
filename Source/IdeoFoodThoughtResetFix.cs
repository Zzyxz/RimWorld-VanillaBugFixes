using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using RimWorld;

namespace VanillaBugFixes;

public class IdeoFoodThoughtResetFix : Fix
{
    private static IdeoFoodThoughtResetFix instance;
    private static FieldInfo cacheField;

    public override string Id => "IdeoFoodThoughtReset";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        cacheField = AccessTools.Field(typeof(FoodUtility), "ideoIngestThoughtsCache")
            ?? throw new Exception("FoodUtility.ideoIngestThoughtsCache not found");
        if (cacheField.GetValue(null) is not IDictionary)
        {
            throw new Exception("FoodUtility.ideoIngestThoughtsCache has an unknown type");
        }
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Ideo), nameof(Ideo.RecachePrecepts))
                ?? throw new Exception("Ideo.RecachePrecepts not found"),
            postfix: new HarmonyMethod(typeof(IdeoFoodThoughtResetFix), nameof(Postfix)));
    }

    public static void Postfix(Ideo __instance)
    {
        if (instance.On && cacheField.GetValue(null) is IDictionary cache)
        {
            cache.Remove(__instance);
        }
    }
}
