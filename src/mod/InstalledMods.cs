using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;

namespace ModList
{
    /// <summary>The loaded BepInEx plugins, as "Name, Version" lines.</summary>
    internal static class InstalledMods
    {
        public const string VanillaCompatibleKey = "VanillaCompatible";

        public static List<string> Lines()
        {
            // Plugin instances can be destroyed with BepInEx's manager object, so fall back to the
            // assembly loaded from the plugin's file.
            Dictionary<string, Assembly> byLocation = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic)
                .GroupBy(SafeLocation, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            return Chainloader.PluginInfos.Values
                .OrderBy(p => p.Metadata.Name, StringComparer.OrdinalIgnoreCase)
                .Select(p =>
                {
                    string line = $"{p.Metadata.Name}, {p.Metadata.Version}";
                    Assembly assembly = AssemblyOf(p, byLocation);
                    return assembly != null && IsVanillaCompatible(assembly) ? line + ", (Vanilla Compatible)" : line;
                })
                .ToList();
        }

        private static Assembly AssemblyOf(PluginInfo plugin, Dictionary<string, Assembly> byLocation)
        {
            object instance = plugin.Instance; // plain null check: a destroyed plugin still has its type
            if (instance != null) return instance.GetType().Assembly;
            return byLocation.TryGetValue(plugin.Location ?? "", out Assembly a) ? a : null;
        }

        public static bool IsVanillaCompatible(Assembly assembly)
        {
            try
            {
                return assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                    .Any(m => m.Key == VanillaCompatibleKey && string.Equals(m.Value, "true", StringComparison.OrdinalIgnoreCase));
            }
            catch { return false; }
        }

        private static string SafeLocation(Assembly a)
        {
            try { return a.Location ?? ""; } catch { return ""; }
        }
    }
}
