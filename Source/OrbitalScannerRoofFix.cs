using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class OrbitalScannerRoofFix : Fix
{
    private static OrbitalScannerRoofFix instance;

    private static AccessTools.FieldRef<CompOrbitalScanner, int> locateTick;

    public override string Id => "OrbitalScannerRoof";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        locateTick = AccessTools.FieldRefAccess<CompOrbitalScanner, int>("locateSignalTick");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(CompOrbitalScanner), nameof(CompOrbitalScanner.CompTick))
                ?? throw new Exception("CompOrbitalScanner.CompTick not found"),
            prefix: new HarmonyMethod(typeof(OrbitalScannerRoofFix), nameof(Prefix)));
    }

    public static bool Prefix(CompOrbitalScanner __instance)
    {
        if (!instance.On)
        {
            return true;
        }
        ThingWithComps parent = __instance.parent;
        if (!parent.Spawned)
        {
            return true;
        }
        CompPowerTrader power = parent.GetComp<CompPowerTrader>();
        if (power == null || !power.PowerOn || !RoofUtility.IsAnyCellUnderRoof(parent))
        {
            return true;
        }
        ref int tick = ref locateTick(__instance);
        if (tick > 0)
        {
            tick++;
        }
        return false;
    }
}
