using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class GeneAbilityKeepFix : Fix
{
    private static GeneAbilityKeepFix instance;

    public override string Id => "GeneAbilityKeep";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Pawn_GeneTracker), nameof(Pawn_GeneTracker.RemoveGene), new[] { typeof(Gene) })
                ?? throw new Exception("Pawn_GeneTracker.RemoveGene not found"),
            prefix: new HarmonyMethod(typeof(GeneAbilityKeepFix), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(GeneAbilityKeepFix), nameof(Postfix)));
    }

    public static void Prefix(Pawn_GeneTracker __instance, Gene gene, out List<Ability> __state)
    {
        __state = null;
        if (!instance.On || gene?.def?.abilities == null || gene.def.abilities.Count == 0)
        {
            return;
        }
        Pawn_AbilityTracker abilities = __instance.pawn?.abilities;
        List<Gene> genes = __instance.GenesListForReading;
        if (abilities == null || !genes.Contains(gene))
        {
            return;
        }
        foreach (AbilityDef abilityDef in gene.def.abilities)
        {
            if (!OtherGeneGrants(genes, gene, abilityDef))
            {
                continue;
            }
            Ability ability = abilities.abilities.Find(a => a.def == abilityDef);
            if (ability != null)
            {
                __state ??= new List<Ability>();
                __state.Add(ability);
            }
        }
    }

    public static void Postfix(Pawn_GeneTracker __instance, List<Ability> __state)
    {
        if (__state == null)
        {
            return;
        }
        Pawn_AbilityTracker abilities = __instance.pawn?.abilities;
        if (abilities == null)
        {
            return;
        }
        bool changed = false;
        foreach (Ability ability in __state)
        {
            if (!abilities.abilities.Exists(a => a.def == ability.def))
            {
                abilities.abilities.Add(ability);
                changed = true;
            }
        }
        if (changed)
        {
            abilities.Notify_TemporaryAbilitiesChanged();
        }
    }

    private static bool OtherGeneGrants(List<Gene> genes, Gene removed, AbilityDef abilityDef)
    {
        foreach (Gene other in genes)
        {
            if (other != removed && other.def.abilities != null && other.def.abilities.Contains(abilityDef))
            {
                return true;
            }
        }
        return false;
    }
}
