using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class MetalhorrorStackInfectionFix : Fix
{
    private static MetalhorrorStackInfectionFix instance;

    private static AccessTools.FieldRef<CompMetalhorrorInfectible, List<Pawn>> infected;

    public override string Id => "MetalhorrorStackInfection";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        infected = AccessTools.FieldRefAccess<CompMetalhorrorInfectible, List<Pawn>>("infectedPawns");
        harmony.Patch(AccessTools.DeclaredMethod(typeof(CompMetalhorrorInfectible), nameof(CompMetalhorrorInfectible.PreAbsorbStack), new[] { typeof(Thing), typeof(int) })
                ?? throw new Exception("CompMetalhorrorInfectible.PreAbsorbStack not found"),
            prefix: new HarmonyMethod(typeof(MetalhorrorStackInfectionFix), nameof(Prefix)));
    }

    public static bool Prefix(CompMetalhorrorInfectible __instance, Thing otherStack, int count)
    {
        if (!instance.On)
        {
            return true;
        }
        if (count <= 0)
        {
            return false;
        }
        CompMetalhorrorInfectible other = otherStack.TryGetComp<CompMetalhorrorInfectible>();
        if (other == null)
        {
            return false;
        }
        List<Pawn> source = infected(other);
        List<Pawn> target = infected(__instance);
        if (count >= otherStack.stackCount)
        {
            target.AddRange(source);
            return false;
        }
        float share = (float)count / otherStack.stackCount;
        int moving = 0;
        for (int i = 0; i < source.Count; i++)
        {
            if (Rand.Chance(share))
            {
                moving++;
            }
        }
        moving = Math.Min(Math.Max(moving, source.Count - (otherStack.stackCount - count)), Math.Min(source.Count, count));
        for (int i = 0; i < moving; i++)
        {
            int index = Rand.Range(0, source.Count);
            target.Add(source[index]);
            source.RemoveAt(index);
        }
        return false;
    }
}
