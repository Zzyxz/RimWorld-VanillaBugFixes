using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace VanillaBugFixes;

public class ShuttleLayerBlacklistFix : Fix
{
    private static ShuttleLayerBlacklistFix instance;

    public override string Id => "ShuttleLayerBlacklist";

    public override string Category => "VBF_CategoryWorld";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(RoyalTitlePermitWorker_CallShuttle), nameof(RoyalTitlePermitWorker.GetRoyalAidOptions))
                ?? throw new Exception("RoyalTitlePermitWorker_CallShuttle.GetRoyalAidOptions not found"),
            postfix: new HarmonyMethod(typeof(ShuttleLayerBlacklistFix), nameof(OptionsPostfix)));
        harmony.Patch(AccessTools.DeclaredMethod(typeof(RoyalTitlePermitWorker_CallShuttle), nameof(RoyalTitlePermitWorker.GetCaravanGizmos))
                ?? throw new Exception("RoyalTitlePermitWorker_CallShuttle.GetCaravanGizmos not found"),
            postfix: new HarmonyMethod(typeof(ShuttleLayerBlacklistFix), nameof(GizmosPostfix)));
    }

    private static bool Blocked(RoyalTitlePermitDef def, PlanetTile tile)
    {
        return tile.Valid && !def.layerBlacklist.NullOrEmpty() && def.layerBlacklist.Contains(tile.LayerDef);
    }

    public static void OptionsPostfix(RoyalTitlePermitWorker_CallShuttle __instance, ref IEnumerable<FloatMenuOption> __result, Map map, Faction faction)
    {
        if (!instance.On || map == null || faction.HostileTo(Faction.OfPlayer) || !Blocked(__instance.def, map.Tile))
        {
            return;
        }
        __result = new[]
        {
            new FloatMenuOption(__instance.def.LabelCap + ": " + "CommandCallRoyalAidMapUnreachable".Translate(faction.Named("FACTION")), null)
        };
    }

    public static IEnumerable<Gizmo> GizmosPostfix(IEnumerable<Gizmo> __result, RoyalTitlePermitWorker_CallShuttle __instance, Pawn pawn, Faction faction)
    {
        foreach (Gizmo gizmo in __result)
        {
            if (instance.On && gizmo is Command_Action command && !faction.HostileTo(Faction.OfPlayer) && Blocked(__instance.def, pawn.Tile))
            {
                command.Disable("CommandCallRoyalAidMapUnreachable".Translate(faction.Named("FACTION")));
            }
            yield return gizmo;
        }
    }
}
