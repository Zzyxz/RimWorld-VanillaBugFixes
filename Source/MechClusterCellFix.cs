using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MechClusterCellFix : Fix
{
    private static MechClusterCellFix instance;

    public override string Id => "MechClusterCell";

    public override string Category => "VBF_CategoryMapGeneration";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(MechClusterUtility), nameof(MechClusterUtility.FindClusterPosition))
                ?? throw new Exception("MechClusterUtility.FindClusterPosition not found"),
            transpiler: new HarmonyMethod(typeof(MechClusterCellFix), nameof(Transpiler)));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);
        int randomCall = SingleMatch(codes, i => codes[i].operand is MethodInfo m && m.Name == "RandomCellWith" && m.DeclaringType == typeof(CellFinderLoose), "random cell lookup");
        int siegeCall = SingleMatch(codes, i => codes[i].operand is MethodInfo m && m.Name == nameof(RCellFinder.FindSiegePositionFrom) && m.DeclaringType == typeof(RCellFinder), "siege position lookup");
        int cellLocal = codes[randomCall + 1].LocalIndex();
        int siegeLocal = codes[siegeCall + 1].LocalIndex();
        int at = SingleMatch(codes, i => i + 1 < codes.Count && codes[i].IsLdloc() && codes[i].LocalIndex() == cellLocal && codes[i + 1].IsStloc(), "cluster cell store");
        CodeInstruction original = codes[at];
        codes[at] = new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MechClusterCellFix), nameof(Pick)));
        codes.Insert(at, CodeInstruction.LoadLocal(siegeLocal));
        codes.Insert(at, original);
        return codes;
    }

    public static IntVec3 Pick(IntVec3 randomCell, IntVec3 siegeCell)
    {
        return instance.On ? siegeCell : randomCell;
    }
}
