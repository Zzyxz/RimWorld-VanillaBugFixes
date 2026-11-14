using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class UniqueIngredientResetFix : Fix
{
    private static UniqueIngredientResetFix instance;

    public override string Id => "UniqueIngredientReset";

    public override string Category => "VBF_CategoryJobs";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(WorkGiver_DoBill), "StartOrResumeBillJob")
                ?? throw new Exception("WorkGiver_DoBill.StartOrResumeBillJob not found"),
            transpiler: new HarmonyMethod(typeof(UniqueIngredientResetFix), nameof(Transpiler)));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo missing = AccessTools.Field(typeof(WorkGiver_DoBill), "tmpMissingUniqueIngredients")
            ?? throw new Exception("tmpMissingUniqueIngredients not found");
        MethodInfo clear = AccessTools.Method(typeof(List<Thing>), nameof(List<Thing>.Clear));
        MethodInfo reset = AccessTools.Method(typeof(UniqueIngredientResetFix), nameof(Reset));
        var codes = new List<CodeInstruction>(instructions);
        int at = SingleMatch(codes, i => codes[i].LoadsField(missing) && i + 1 < codes.Count && codes[i + 1].Calls(clear), "unique ingredient clear");
        int next = at + 2;
        if (next >= codes.Count)
        {
            throw new Exception("unique ingredient clear has an unknown shape");
        }
        var load = new CodeInstruction(OpCodes.Ldsfld, missing);
        load.labels.AddRange(codes[next].labels);
        codes[next].labels.Clear();
        codes.InsertRange(next, new[] { load, new CodeInstruction(OpCodes.Call, reset) });
        return codes;
    }

    public static void Reset(List<Thing> missing)
    {
        if (instance.On)
        {
            missing.Clear();
        }
    }
}
