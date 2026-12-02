using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class ExtinguishMultiSelectFix : Fix
{
    private static ExtinguishMultiSelectFix instance;

    public override string Id => "ExtinguishMultiSelect";

    public override string Category => "VBF_CategoryJobs";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(FloatMenuOptionProvider_ExtinguishFires), "GetSingleOption", new[] { typeof(FloatMenuContext) })
                ?? throw new Exception("FloatMenuOptionProvider_ExtinguishFires.GetSingleOption not found"),
            postfix: new HarmonyMethod(typeof(ExtinguishMultiSelectFix), nameof(Postfix)));
    }

    public static void Postfix(FloatMenuOptionProvider_ExtinguishFires __instance, ref FloatMenuOption __result)
    {
        if (__result?.action == null || !instance.On)
        {
            return;
        }
        Action original = __result.action;
        FloatMenuOptionProvider provider = __instance;
        __result.action = () =>
        {
            FloatMenuOptionProvider previous = FloatMenuMakerMap.currentProvider;
            FloatMenuMakerMap.currentProvider = provider;
            try
            {
                original();
            }
            finally
            {
                FloatMenuMakerMap.currentProvider = previous;
            }
        };
    }
}
