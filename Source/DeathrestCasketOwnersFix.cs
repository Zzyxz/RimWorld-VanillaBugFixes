using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class DeathrestCasketOwnersFix : Fix
{
    private static DeathrestCasketOwnersFix instance;

    private static AccessTools.FieldRef<Pawn_Ownership, Pawn> ownerPawn;

    public override string Id => "DeathrestCasketOwners";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        ownerPawn = AccessTools.FieldRefAccess<Pawn_Ownership, Pawn>("pawn");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Building_Bed), "RemoveAllOwners", new[] { typeof(bool) })
                ?? throw new Exception("Building_Bed.RemoveAllOwners not found"),
            transpiler: new HarmonyMethod(typeof(DeathrestCasketOwnersFix), nameof(Transpiler)));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo unclaim = AccessTools.DeclaredMethod(typeof(Pawn_Ownership), nameof(Pawn_Ownership.UnclaimBed))
            ?? throw new Exception("Pawn_Ownership.UnclaimBed not found");
        var codes = new List<CodeInstruction>(instructions);
        int at = SingleMatch(codes, i => codes[i].Calls(unclaim), "UnclaimBed call");
        CodeInstruction original = codes[at];
        codes[at] = new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(DeathrestCasketOwnersFix), nameof(Unclaim)));
        codes.Insert(at, new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(original).MoveBlocksFrom(original));
        return codes;
    }

    public static bool Unclaim(Pawn_Ownership ownership, Building_Bed bed)
    {
        if (instance.On && bed.CompAssignableToPawn is CompAssignableToPawn_DeathrestCasket)
        {
            if (ownership.AssignedDeathrestCasket == bed)
            {
                return ownership.UnclaimDeathrestCasket();
            }
            bed.CompAssignableToPawn.ForceRemovePawn(ownerPawn(ownership));
            return true;
        }
        return ownership.UnclaimBed();
    }
}
