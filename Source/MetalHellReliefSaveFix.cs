using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MetalHellReliefSaveFix : Fix
{
    private static MetalHellReliefSaveFix instance;

    public override string Id => "MetalHellReliefSave";

    public override string Category => "VBF_CategorySaves";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(GameComponent_Anomaly), nameof(GameComponent_Anomaly.ExposeData))
                ?? throw new Exception("GameComponent_Anomaly.ExposeData not found"),
            postfix: new HarmonyMethod(typeof(MetalHellReliefSaveFix), nameof(ExposeDataPostfix)));
    }

    public static void ExposeDataPostfix(GameComponent_Anomaly __instance)
    {
        if (!instance.On)
        {
            return;
        }
        Scribe_Values.Look(ref __instance.metalHellClosedTick, "metalHellClosedTick", -99999);
    }
}
