using System;
using HarmonyLib;
using Verse;
using Verse.Sound;

namespace VanillaBugFixes;

public class SustainerMapVoicesFix : Fix
{
    private static SustainerMapVoicesFix instance;

    public override string Id => "SustainerMapVoices";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.PropertyGetter(typeof(Sustainer), nameof(Sustainer.CameraDistanceSquared))
                ?? throw new Exception("Sustainer.CameraDistanceSquared getter not found"),
            postfix: new HarmonyMethod(typeof(SustainerMapVoicesFix), nameof(Postfix)));
    }

    public static void Postfix(Sustainer __instance, ref float __result)
    {
        if (!instance.On || __instance.info.IsOnCamera)
        {
            return;
        }
        Map currentMap = Find.CurrentMap;
        if (currentMap == null)
        {
            return;
        }
        Map makerMap = __instance.info.Maker.Map;
        if (makerMap != null && makerMap != currentMap)
        {
            __result = float.MaxValue;
        }
    }
}
