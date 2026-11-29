using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class WaterBodySplitLoadFix : Fix
{
    private static WaterBodySplitLoadFix instance;

    private static AccessTools.FieldRef<WaterBodyTracker, List<WaterBody>> bodiesField;

    private static AccessTools.FieldRef<WaterBodyTracker, bool> anyFishField;

    private static readonly HashSet<WaterBody> existing = new HashSet<WaterBody>(ReferenceEqualityComparer.Instance);

    public override string Id => "WaterBodySplitLoad";

    public override string Category => "VBF_CategoryMapGeneration";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        bodiesField = AccessTools.FieldRefAccess<WaterBodyTracker, List<WaterBody>>("bodies");
        anyFishField = AccessTools.FieldRefAccess<WaterBodyTracker, bool>("anyBodyContainsFish");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(WaterBodyTracker), nameof(WaterBodyTracker.ConstructBodies))
                ?? throw new Exception("WaterBodyTracker.ConstructBodies not found"),
            prefix: new HarmonyMethod(typeof(WaterBodySplitLoadFix), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(WaterBodySplitLoadFix), nameof(Postfix)));
    }

    public static void Prefix(WaterBodyTracker __instance, out bool __state)
    {
        __state = false;
        if (!instance.On)
        {
            return;
        }
        List<WaterBody> bodies = bodiesField(__instance);
        if (bodies == null)
        {
            return;
        }
        existing.Clear();
        for (int i = 0; i < bodies.Count; i++)
        {
            existing.Add(bodies[i]);
        }
        __state = true;
    }

    public static void Postfix(WaterBodyTracker __instance, bool __state)
    {
        if (!__state)
        {
            return;
        }
        List<WaterBody> bodies = bodiesField(__instance);
        if (bodies != null)
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                WaterBody body = bodies[i];
                if (body == null || existing.Contains(body))
                {
                    continue;
                }
                body.Initialize();
                if (body.HasFish)
                {
                    anyFishField(__instance) = true;
                }
            }
        }
        existing.Clear();
    }
}
