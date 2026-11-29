using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class VacuumCacheResetFix : Fix
{
    private static VacuumCacheResetFix instance;

    private static AccessTools.FieldRef<Building_VacBarrier, VacuumComponent> barrierVacuum;

    private static AccessTools.FieldRef<Building_Vent, VacuumComponent> ventVacuum;

    public override string Id => "VacuumCacheReset";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        barrierVacuum = AccessTools.FieldRefAccess<Building_VacBarrier, VacuumComponent>("intVacuum");
        ventVacuum = AccessTools.FieldRefAccess<Building_Vent, VacuumComponent>("intVacuum");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Building_VacBarrier), "ReceiveCompSignal", new[] { typeof(string) })
                ?? throw new Exception("Building_VacBarrier.ReceiveCompSignal not found"),
            prefix: new HarmonyMethod(typeof(VacuumCacheResetFix), nameof(BarrierPrefix)));
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Building_Vent), "ReceiveCompSignal", new[] { typeof(string) })
                ?? throw new Exception("Building_Vent.ReceiveCompSignal not found"),
            prefix: new HarmonyMethod(typeof(VacuumCacheResetFix), nameof(VentPrefix)));
    }

    public static void BarrierPrefix(Building_VacBarrier __instance)
    {
        if (!instance.On)
        {
            return;
        }
        ref VacuumComponent cached = ref barrierVacuum(__instance);
        if (cached != null && cached.map != __instance.MapHeld)
        {
            cached = null;
        }
    }

    public static void VentPrefix(Building_Vent __instance)
    {
        if (!instance.On)
        {
            return;
        }
        ref VacuumComponent cached = ref ventVacuum(__instance);
        if (cached != null && cached.map != __instance.Map)
        {
            cached = null;
        }
    }
}
