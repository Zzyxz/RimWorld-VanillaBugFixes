using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace VanillaBugFixes;

public class RescueNearbyBedFix : Fix
{
    private static RescueNearbyBedFix instance;
    private static AccessTools.FieldRef<JobGiver_RescueNearby, float> radiusField;

    public override string Id => "RescueNearbyBed";

    public override string Category => "VBF_CategoryAnimals";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        radiusField = AccessTools.FieldRefAccess<JobGiver_RescueNearby, float>("radius");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(JobGiver_RescueNearby), "TryGiveJob", new[] { typeof(Pawn) })
                ?? throw new Exception("JobGiver_RescueNearby.TryGiveJob not found"),
            prefix: new HarmonyMethod(typeof(RescueNearbyBedFix), nameof(Prefix)));
    }

    public static bool Prefix(JobGiver_RescueNearby __instance, Pawn pawn, ref Job __result)
    {
        if (!instance.On)
        {
            return true;
        }
        Pawn victim = (Pawn)GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.OnCell, TraverseParms.For(pawn), radiusField(__instance), Validator);
        __result = null;
        if (victim == null)
        {
            return false;
        }
        Building_Bed bed = FindUsableBed(pawn, victim);
        if (bed == null)
        {
            return false;
        }
        Job job = JobMaker.MakeJob(JobDefOf.Rescue, victim, bed);
        job.count = 1;
        __result = job;
        return false;

        bool Validator(Thing t)
        {
            Pawn patient = (Pawn)t;
            return HealthAIUtility.CanRescueNow(pawn, patient) && FindUsableBed(pawn, patient) != null;
        }
    }

    private static Building_Bed FindUsableBed(Pawn rescuer, Pawn victim)
    {
        Building_Bed bed = RestUtility.FindBedFor(victim, rescuer, checkSocialProperness: false, ignoreOtherReservations: false, victim.GuestStatus);
        if (bed == null || !victim.CanReserve(bed))
        {
            return null;
        }
        return bed;
    }
}
