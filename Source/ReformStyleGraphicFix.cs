using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class ReformStyleGraphicFix : Fix
{
    private static ReformStyleGraphicFix instance;

    public override string Id => "ReformStyleGraphic";

    public override string Category => "VBF_CategoryColony";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.PropertySetter(typeof(CompStyleable), nameof(CompStyleable.SourcePrecept))
                ?? throw new Exception("CompStyleable.SourcePrecept setter not found"),
            prefix: new HarmonyMethod(typeof(ReformStyleGraphicFix), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(ReformStyleGraphicFix), nameof(Postfix)));
    }

    public static void Prefix(CompStyleable __instance, out ThingStyleDef __state)
    {
        __state = instance.On ? __instance.styleDef : null;
    }

    public static void Postfix(CompStyleable __instance, ThingStyleDef __state)
    {
        if (!instance.On || __instance.styleDef == __state)
        {
            return;
        }
        __instance.parent?.Notify_ColorChanged();
    }
}
