using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Blackout
{
    // Remembers which screens to leave alone, dim level, and whether to start with Windows.
    internal static class Settings
    {
        private const string AppKey = @"Software\BlackoutApp";
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunName = "Blackout";

        public static readonly int[] DimPresets = { 70, 85, 92, 96 };
        public const int DefaultDimLevel = 85;

        public static HashSet<string> LoadSkipped()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AppKey))
            {
                string raw = key == null ? null : key.GetValue("SkippedScreens") as string;
                if (string.IsNullOrEmpty(raw)) return result;
                foreach (string name in raw.Split('|'))
                    if (name.Length > 0) result.Add(name);
            }
            return result;
        }

        public static void SaveSkipped(HashSet<string> skipped)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AppKey))
                key.SetValue("SkippedScreens", string.Join("|", skipped));
        }

        public static int DimLevel
        {
            get
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AppKey))
                {
                    object raw = key == null ? null : key.GetValue("DimLevel");
                    if (raw is int)
                    {
                        int value = (int)raw;
                        if (value >= 10 && value <= 99) return value;
                    }
                    return DefaultDimLevel;
                }
            }
            set
            {
                int safe = (value >= 10 && value <= 99) ? value : DefaultDimLevel;
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AppKey))
                    key.SetValue("DimLevel", safe, RegistryValueKind.DWord);
            }
        }

        public static bool Autostart
        {
            get
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey))
                    return key != null && key.GetValue(RunName) != null;
            }
            set
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (value) key.SetValue(RunName, "\"" + Application.ExecutablePath + "\"");
                    else key.DeleteValue(RunName, false);
                }
            }
        }
    }
}
