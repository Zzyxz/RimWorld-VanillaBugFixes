using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using RimWorld;
using Verse;

namespace VanillaBugFixes;

public class StylingDesiredColorFix : Fix
{
    private static StylingDesiredColorFix instance;

    public override string Id => "StylingDesiredColor";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        harmony.Patch(AccessTools.DeclaredMethod(typeof(PawnRenderer), nameof(PawnRenderer.RenderCache))
                ?? throw new Exception("PawnRenderer.RenderCache not found"),
            prefix: new HarmonyMethod(typeof(StylingDesiredColorFix), nameof(Prefix)),
            postfix: new HarmonyMethod(typeof(StylingDesiredColorFix), nameof(Postfix)));
    }

    public static void Prefix(IReadOnlyDictionary<Apparel, Color> overrideApparelColor, out List<KeyValuePair<CompColorable, Color>> __state)
    {
        __state = null;
        if (overrideApparelColor == null || overrideApparelColor.Count == 0 || !instance.On)
        {
            return;
        }
        foreach (KeyValuePair<Apparel, Color> pair in overrideApparelColor)
        {
            CompColorable comp = pair.Key?.TryGetComp<CompColorable>();
            Color? desired = comp?.DesiredColor;
            if (desired.HasValue)
            {
                __state ??= new List<KeyValuePair<CompColorable, Color>>();
                __state.Add(new KeyValuePair<CompColorable, Color>(comp, desired.Value));
            }
        }
    }

    public static void Postfix(List<KeyValuePair<CompColorable, Color>> __state)
    {
        if (__state == null)
        {
            return;
        }
        for (int i = 0; i < __state.Count; i++)
        {
            __state[i].Key.DesiredColor = __state[i].Value;
        }
    }
}
