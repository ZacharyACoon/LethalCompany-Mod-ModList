using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace ModList
{
    /// <summary>
    /// BepInEx entry point. Clicking the version number at the bottom-left of the main menu opens a
    /// "Mod List" panel (a copy of the game's Credits panel) listing every loaded BepInEx plugin.
    /// Marked vanilla-compatible (AssemblyMetadata in ModList.csproj), so the Vanilla Compatible mod
    /// keeps hosted lobbies labeled unmodded when every loaded mod is vanilla-compatible.
    /// </summary>
    [BepInPlugin(Guid, Name, ModVersion.Numeric)] // BepInEx needs plain X.Y.Z
    [BepInDependency("zacharyacoon.vanillacompatible", BepInDependency.DependencyFlags.SoftDependency)] // used if installed, not required
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "zacharyacoon.modlist";
        public const string Name = "Mod List";
        public const string ModName = "zacharyacoon_mod-list";
        public const string Version = ModVersion.Value; // from git tags, e.g. 1.2.3 or 1.2.4-dev (Directory.Build.targets)

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            // Patch each class separately so one renamed game method doesn't disable everything.
            var harmony = new Harmony(Guid);
            foreach (Type type in typeof(Plugin).Assembly.GetTypes())
            {
                if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0) continue;
                try { harmony.CreateClassProcessor(type).Patch(); }
                catch (Exception e) { Log.LogError($"Failed to apply {type.Name}: {e.Message}"); }
            }
            Log.LogInfo($"Loaded {ModName} v{Version}.");
        }
    }
}
