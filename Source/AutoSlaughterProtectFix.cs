using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class AutoSlaughterProtectFix : Fix
{
    private static AutoSlaughterProtectFix instance;

    public override string Id => "AutoSlaughterProtect";

    public override string Category => "VBF_CategoryAnimals";

    protected override void Apply(Harmony harmony)
    {
        if (AccessTools.Field(typeof(Dialog_AutoSlaughter), "map") == null)
        {
            throw new Exception("Dialog_AutoSlaughter.map not found");
        }
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Dialog_AutoSlaughter), "RecalculateAnimals")
                ?? throw new Exception("Dialog_AutoSlaughter.RecalculateAnimals not found"),
            postfix: new HarmonyMethod(typeof(AutoSlaughterProtectFix), nameof(Postfix)));
    }

    public static void Postfix(Map ___map)
    {
        if (instance.On)
        {
            ___map?.autoSlaughterManager?.Notify_ConfigChanged();
        }
    }
}
