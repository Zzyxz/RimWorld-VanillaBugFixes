using System;
using HarmonyLib;
using RimWorld;

namespace VanillaBugFixes;

public class RaidArriveModeKeepFix : Fix
{
    private static RaidArriveModeKeepFix instance;

    public override string Id => "RaidArriveModeKeep";

    public override string Category => "VBF_CategoryCombat";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(IncidentWorker_Raid), nameof(IncidentWorker_Raid.ResolveRaidArriveMode))
                ?? throw new Exception("IncidentWorker_Raid.ResolveRaidArriveMode not found"),
            prefix: new HarmonyMethod(typeof(RaidArriveModeKeepFix), nameof(ResolvePrefix)));
    }

    public static bool ResolvePrefix(IncidentParms parms)
    {
        return !instance.On || parms.raidArrivalMode == null;
    }
}
