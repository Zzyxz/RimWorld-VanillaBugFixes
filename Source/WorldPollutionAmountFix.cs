using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace VanillaBugFixes;

public class WorldPollutionAmountFix : Fix
{
    private static WorldPollutionAmountFix instance;

    public override string Id => "WorldPollutionAmount";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.Method(typeof(PollutionUtility), nameof(PollutionUtility.PolluteMapToPercent))
                ?? throw new Exception("PollutionUtility.PolluteMapToPercent not found"),
            transpiler: new HarmonyMethod(typeof(WorldPollutionAmountFix), nameof(Transpiler)));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo totalPercent = AccessTools.PropertyGetter(typeof(PollutionGrid), nameof(PollutionGrid.TotalPollutionPercent));
        MethodInfo floorToInt = AccessTools.Method(typeof(Mathf), nameof(Mathf.FloorToInt), new[] { typeof(float) });
        MethodInfo share = AccessTools.Method(typeof(WorldPollutionAmountFix), nameof(ShareToAdd));
        var codes = new List<CodeInstruction>(instructions);
        int read = SingleMatch(codes, i => codes[i].Calls(totalPercent) && i + 1 < codes.Count && codes[i + 1].IsStloc(), "current pollution");
        int current = codes[read + 1].LocalIndex();
        int floor = SingleMatch(codes, i => codes[i].Calls(floorToInt), "raise budget");
        if (floor < 2 || codes[floor - 1].opcode != OpCodes.Mul || !codes[floor - 2].IsLdarg(1))
        {
            throw new Exception("raise budget has an unknown shape");
        }
        codes.InsertRange(floor - 1, new[]
        {
            CodeInstruction.LoadLocal(current),
            new CodeInstruction(OpCodes.Call, share)
        });
        return codes;
    }

    public static float ShareToAdd(float target, float current)
    {
        return instance.On ? target - current : target;
    }
}
