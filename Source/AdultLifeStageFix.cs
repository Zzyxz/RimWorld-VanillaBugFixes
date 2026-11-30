using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace VanillaBugFixes;

public class AdultLifeStageFix : Fix
{
    private static AdultLifeStageFix instance;
    private static Action<Pawn_AgeTracker> recalculate;

    public override string Id => "AdultLifeStage";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        var recalcMethod = AccessTools.DeclaredMethod(typeof(Pawn_AgeTracker), "RecalculateLifeStageIndex")
            ?? throw new Exception("Pawn_AgeTracker.RecalculateLifeStageIndex not found");
        recalculate = AccessTools.MethodDelegate<Action<Pawn_AgeTracker>>(recalcMethod);
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Pawn_AgeTracker), "BirthdayBiological", new[] { typeof(int) })
                ?? throw new Exception("Pawn_AgeTracker.BirthdayBiological not found"),
            postfix: new HarmonyMethod(typeof(AdultLifeStageFix), nameof(Postfix)));
    }

    public static void Postfix(Pawn_AgeTracker __instance, Pawn ___pawn)
    {
        if (!instance.On || ___pawn == null || ___pawn.Dead || __instance.lockedLifeStageIndex >= 0 || !___pawn.RaceProps.Humanlike)
        {
            return;
        }
        List<LifeStageAge> stages = ___pawn.RaceProps.lifeStageAges;
        float years = __instance.AgeBiologicalYears;
        int expected = 0;
        for (int i = stages.Count - 1; i >= 0; i--)
        {
            if (stages[i].minAge <= years + 1E-06f)
            {
                expected = i;
                break;
            }
        }
        if (expected != __instance.CurLifeStageIndex)
        {
            recalculate(__instance);
        }
    }
}
