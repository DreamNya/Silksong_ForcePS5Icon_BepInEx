using System;
using BepInEx;
using HarmonyLib;
using InControl;

namespace ForcePS5IconsMinimal
{
    [BepInPlugin("DreamNya.ForcePS5Icons", "Force PS5 Icons", "1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new Harmony("DreamNya.ForcePS5Icons").PatchAll();
        }
    }

    // Force PS5 controller
    [HarmonyPatch(typeof(InputDevice), "get_DeviceStyle")]
    internal static class Patch_DeviceStyle_Getter
    {
        static void Postfix(ref InputDeviceStyle __result)
        {
            __result = InputDeviceStyle.PlayStation5;
        }
    }

    // Sepreate logic for TouchPadButton and Menu.
    [HarmonyPatch(typeof(DeviceBindingSource), nameof(DeviceBindingSource.GetValue))]
    internal static class Patch_DeviceBindingSource_GetValue
    {
        private static readonly InputControlType[] LeftChain =
        {
            InputControlType.TouchPadButton, InputControlType.View, InputControlType.Create
        };

        private static readonly InputControlType[] RightChain =
        {
            InputControlType.Start, InputControlType.Menu, InputControlType.Options
        };

        private static float ChainValue(InputDevice d, InputControlType[] chain)
        {
            float v = 0f;
            foreach (var t in chain)
            {
                var c = d.GetControl(t);
                if (c != null && !c.IsNullControl)
                {
                    v = Math.Max(v, Math.Max(c.Value, c.LastValue));
                }
            }
            return v;
        }

        static void Postfix(DeviceBindingSource __instance, InputDevice inputDevice, ref float __result)
        {
            if (__instance == null || inputDevice == null) 
            {
                return;
            }

            var bound = __instance.Control;

            if (Array.IndexOf(RightChain, bound) >= 0)
            {
                __result = Math.Max(__result, ChainValue(inputDevice, RightChain));
            }
            else if (Array.IndexOf(LeftChain, bound) >= 0)
            {
                __result = Math.Max(__result, ChainValue(inputDevice, LeftChain));
            }
        }
    }
}
