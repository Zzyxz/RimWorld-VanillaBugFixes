using System;
using HarmonyLib;
using RimWorld;

namespace VanillaBugFixes;

public class HateChantThresholdFix : Fix
{
    private static HateChantThresholdFix instance;
    private static AccessTools.FieldRef<LordJob_HateChant, int> thresholdField;
    private static AccessTools.FieldRef<LordJob_HateChant, bool> startedField;

    public override string Id => "HateChantThreshold";

    public override string Category => "VBF_CategorySaves";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        thresholdField = AccessTools.FieldRefAccess<LordJob_HateChant, int>("assaultLossThreshold");
        startedField = AccessTools.FieldRefAccess<LordJob_HateChant, bool>("spawningStarted");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(LordJob_HateChant), nameof(LordJob_HateChant.CreateGraph))
                ?? throw new Exception("LordJob_HateChant.CreateGraph not found"),
            prefix: new HarmonyMethod(typeof(HateChantThresholdFix), nameof(GraphPrefix)),
            postfix: new HarmonyMethod(typeof(HateChantThresholdFix), nameof(GraphPostfix)));
    }

    public static void GraphPrefix(LordJob_HateChant __instance, out int __state)
    {
        __state = -1;
        if (instance.On && startedField(__instance))
        {
            __state = thresholdField(__instance);
        }
    }

    public static void GraphPostfix(LordJob_HateChant __instance, int __state)
    {
        if (__state > 0)
        {
            thresholdField(__instance) = __state;
        }
    }
}
