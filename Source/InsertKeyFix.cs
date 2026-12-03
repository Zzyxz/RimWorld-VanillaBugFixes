using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace VanillaBugFixes;

public class InsertKeyFix : Fix
{
    private static InsertKeyFix instance;

    private static MethodInfo runKeyPass;

    private static Func<KeyCode, bool> keyDownOrRepeat;

    private static Func<KeyCode, bool> keyUp;

    private static Func<bool> capturesText;

    private static Func<KeyCode, bool> consumes;

    public override string Id => "InsertKey";

    public override string Category => "VBF_CategoryDailyLife";

    protected override void Apply(Harmony harmony)
    {
        instance = this;
        Type dispatch = AccessTools.TypeByName("RimWorldWaylith.Imgui.ImguiDispatch")
            ?? throw new Exception("ImguiDispatch not found");
        Type rawKeys = AccessTools.TypeByName("UnityStubs.Internal.RawKeys")
            ?? throw new Exception("RawKeys not found");
        Type textFocus = AccessTools.TypeByName("UnityStubs.Internal.TextFocus")
            ?? throw new Exception("TextFocus not found");
        MethodInfo dispatchKeyboard = AccessTools.DeclaredMethod(dispatch, "DispatchKeyboard")
            ?? throw new Exception("ImguiDispatch.DispatchKeyboard not found");
        runKeyPass = AccessTools.DeclaredMethod(dispatch, "RunKeyPass")
            ?? throw new Exception("ImguiDispatch.RunKeyPass not found");
        keyDownOrRepeat = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>),
            AccessTools.Method(rawKeys, "GetKeyDownOrRepeat") ?? throw new Exception("RawKeys.GetKeyDownOrRepeat not found"));
        keyUp = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>),
            AccessTools.Method(rawKeys, "GetKeyUp") ?? throw new Exception("RawKeys.GetKeyUp not found"));
        capturesText = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),
            AccessTools.PropertyGetter(textFocus, "CapturesText") ?? throw new Exception("TextFocus.CapturesText not found"));
        consumes = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>),
            AccessTools.Method(textFocus, "Consumes") ?? throw new Exception("TextFocus.Consumes not found"));
        harmony.Patch(dispatchKeyboard, postfix: new HarmonyMethod(typeof(InsertKeyFix), nameof(Postfix)));
    }

    public static void Postfix(object __instance, Vector2 physMouse, EventModifiers mods)
    {
        if (!instance.On)
        {
            return;
        }
        if (!capturesText() && keyDownOrRepeat(KeyCode.Insert) && !consumes(KeyCode.Insert))
        {
            runKeyPass.Invoke(__instance, new object[] { KeyCode.Insert, '\0', physMouse, mods, EventType.KeyDown });
        }
        if (keyUp(KeyCode.Insert))
        {
            runKeyPass.Invoke(__instance, new object[] { KeyCode.Insert, '\0', physMouse, mods, EventType.KeyUp });
        }
    }
}
