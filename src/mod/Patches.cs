using System;
using HarmonyLib;

namespace ModList
{
    /// <summary>Each time the main menu loads, makes its version number open the Mods panel.</summary>
    [HarmonyPatch(typeof(MenuManager), "Start")]
    internal static class MainMenuStartPatch
    {
        private static void Postfix(MenuManager __instance)
        {
            try { ModListMenu.Attach(__instance); }
            catch (Exception e) { Plugin.Log.LogError($"Menu attach failed: {e}"); }
        }
    }
}
