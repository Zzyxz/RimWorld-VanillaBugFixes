using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MineVeinFogNullFix : Fix
{
    private static MineVeinFogNullFix instance;

    public override string Id => "MineVeinFogNull";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Designator_MineVein), nameof(Designator_MineVein.DesignateSingleCell), new[] { typeof(IntVec3) })
                ?? throw new Exception("Designator_MineVein.DesignateSingleCell not found"),
            prefix: new HarmonyMethod(typeof(MineVeinFogNullFix), nameof(Prefix)));
    }

    public static bool Prefix(Designator_MineVein __instance, IntVec3 loc)
    {
        if (!instance.On)
        {
            return true;
        }
        return loc.GetEdifice(__instance.Map) != null;
    }
}
