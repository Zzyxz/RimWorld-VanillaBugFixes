using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class OpenCasketNullSafeFix : Fix
{
    private static OpenCasketNullSafeFix instance;

    public override string Id => "OpenCasketNullSafe";

    public override string Category => "VBF_CategoryWorld";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(SignalAction_OpenCasket), "Complete")
                ?? throw new Exception("SignalAction_OpenCasket.Complete not found"),
            prefix: new HarmonyMethod(typeof(OpenCasketNullSafeFix), nameof(Prefix)));
    }

    public static void Prefix(SignalAction_OpenCasket __instance)
    {
        if (!instance.On)
        {
            return;
        }
        var caskets = __instance.caskets;
        if (caskets == null)
        {
            return;
        }
        for (int i = caskets.Count - 1; i >= 0; i--)
        {
            if (caskets[i] == null)
            {
                caskets.RemoveAt(i);
            }
        }
    }
}
