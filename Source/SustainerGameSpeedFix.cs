using System;
using HarmonyLib;
using Verse;
using Verse.Sound;

namespace VanillaBugFixes;

public class SustainerGameSpeedFix : Fix
{
    private static SustainerGameSpeedFix instance;

    public override string Id => "SustainerGameSpeed";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredPropertyGetter(typeof(SampleSustainer), "Volume")
                ?? throw new Exception("SampleSustainer.Volume getter not found"),
            postfix: new HarmonyMethod(typeof(SustainerGameSpeedFix), nameof(Postfix)));
    }

    public static void Postfix(SampleSustainer __instance, ref float __result)
    {
        if (__result == 0f || !instance.On || Current.Game == null)
        {
            return;
        }
        SubSoundDef subDef = __instance.subDef;
        if (subDef == null || __instance.Info.testPlay)
        {
            return;
        }
        TickManager tickManager = Find.TickManager;
        if (tickManager == null)
        {
            return;
        }
        int speed = (int)tickManager.CurTimeSpeed;
        IntRange range = subDef.gameSpeedRange;
        if (speed < range.min || speed > range.max)
        {
            __result = 0f;
        }
    }
}
