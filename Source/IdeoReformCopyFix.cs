using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;

namespace VanillaBugFixes;

public class IdeoReformCopyFix : Fix
{
    private static IdeoReformCopyFix instance;

    public override string Id => "IdeoReformCopy";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Precept_Ritual), nameof(Precept_Ritual.CopyTo), new[] { typeof(Precept) })
                ?? throw new Exception("Precept_Ritual.CopyTo not found"),
            postfix: new HarmonyMethod(typeof(IdeoReformCopyFix), nameof(RitualPostfix)));
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Ideo), nameof(Ideo.CopyTo), new[] { typeof(Ideo) })
                ?? throw new Exception("Ideo.CopyTo not found"),
            postfix: new HarmonyMethod(typeof(IdeoReformCopyFix), nameof(IdeoPostfix)));
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Precept_Ritual), nameof(Precept_Ritual.RemoveObligation))
                ?? throw new Exception("Precept_Ritual.RemoveObligation not found"),
            prefix: new HarmonyMethod(typeof(IdeoReformCopyFix), nameof(RemoveObligationPrefix)));
    }

    public static void RemoveObligationPrefix(Precept_Ritual __instance, bool completed)
    {
        if (instance.On && completed && __instance.completedObligations == null)
        {
            __instance.completedObligations = new List<RitualObligation>();
        }
    }

    public static void RitualPostfix(Precept_Ritual __instance, Precept other)
    {
        if (!instance.On || other is not Precept_Ritual target || ReferenceEquals(target, __instance))
        {
            return;
        }
        if (__instance.completedObligations != null)
        {
            target.completedObligations = new List<RitualObligation>();
            foreach (RitualObligation obligation in __instance.completedObligations)
            {
                if (obligation != null)
                {
                    RitualObligation copy = new RitualObligation();
                    obligation.CopyTo(copy);
                    target.completedObligations.Add(copy);
                }
            }
        }
        else if (target.activeObligations != null && target.completedObligations == null)
        {
            target.completedObligations = new List<RitualObligation>();
        }
        target.layerWhitelist = __instance.layerWhitelist;
        target.layerBlacklist = __instance.layerBlacklist;
        target.allowOtherInstances = __instance.allowOtherInstances;
        target.ignoreExtremeTemperatures = __instance.ignoreExtremeTemperatures;
        target.showIdeoIconsInDialog = __instance.showIdeoIconsInDialog;
        target.cancelIconPathOverride = __instance.cancelIconPathOverride;
    }

    public static void IdeoPostfix(Ideo __instance, Ideo ideo)
    {
        if (!instance.On || ideo == null || ReferenceEquals(ideo, __instance))
        {
            return;
        }
        ideo.usedSymbols.Clear();
        ideo.usedSymbols.AddRange(__instance.usedSymbols);
        ideo.MakeMemeberNamePluralDirty();
        ideo.RecachePossibleBuildables();
    }
}
