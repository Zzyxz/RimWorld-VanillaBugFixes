using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class AutofeedNextBabyFix : Fix
{
    private static AutofeedNextBabyFix instance;
    private static readonly List<Pawn> babies = new List<Pawn>();

    public override string Id => "AutofeedNextBaby";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(ChildcareUtility), nameof(ChildcareUtility.FindAutofeedBaby), new[] { typeof(Pawn), typeof(AutofeedMode), typeof(Thing).MakeByRefType() })
                ?? throw new Exception("ChildcareUtility.FindAutofeedBaby not found"),
            prefix: new HarmonyMethod(typeof(AutofeedNextBabyFix), nameof(Prefix)));
    }

    public static bool Prefix(Pawn mom, AutofeedMode priorityLevel, out Thing food, ref Pawn __result)
    {
        if (!instance.On || priorityLevel == AutofeedMode.Never)
        {
            food = null;
            return true;
        }
        bool momCanBreastfeed = ChildcareUtility.CanBreastfeedNow(mom, out ChildcareUtility.BreastfeedFailReason? reason);
        babies.Clear();
        babies.AddRange(mom.MapHeld.mapPawns.FreeHumanlikesOfFaction(mom.Faction));
        for (int i = 0; i < babies.Count; i++)
        {
            Pawn baby = babies[i];
            if (baby.Suspended || !ChildcareUtility.WantsSuckle(baby, out reason) || baby.mindState.AutofeedSetting(mom) != priorityLevel
                || !ChildcareUtility.CanFeedBaby(mom, baby, out reason) || !ChildcareUtility.CanHaulBabyToMomNow(mom, mom, baby, ignoreOtherReservations: false, out reason))
            {
                continue;
            }
            Thing found;
            if (momCanBreastfeed)
            {
                found = mom;
            }
            else
            {
                found = ChildcareUtility.FindBabyFoodForBaby(mom, baby);
                if (found == null && ChildcareUtility.ImmobileBreastfeederAvailable(mom, baby, forced: false, out _, out reason)
                    && ChildcareUtility.ImmobileBreastfeederAvailable(mom, baby, forced: false, out Pawn feeder, out reason))
                {
                    found = feeder;
                }
            }
            if (found == null)
            {
                continue;
            }
            babies.Clear();
            food = found;
            __result = baby;
            return false;
        }
        babies.Clear();
        food = null;
        __result = null;
        return false;
    }
}
