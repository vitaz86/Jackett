using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace Jackett.Common.Utils
{
    public static class EnvironmentUtil
    {

        public static string JackettVersion()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            return $"v{fvi.ProductVersion}";
        }

        public static string JackettInstallationPath()
        {
            return Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location);
        }

        public static string JackettExecutablePath()
        {
            return Assembly.GetEntryAssembly()?.Location;
        }

        /// <summary>
        /// Directory used to download and extract Jackett updates.
        /// Windows Defender frequently flags JackettUpdater.dll as a heuristic Trojan when it is extracted
        /// under the system temp folder (C:\Windows\SystemTemp when Jackett runs as a Windows service).
        /// Staging updates beside the Jackett install keeps them out of that high-risk location and
        /// makes a Windows Security folder exclusion straightforward.
        /// Falls back to the OS temp directory when <paramref name="installPath"/> is unknown.
        /// </summary>
        public static string GetUpdateStagingRoot(string installPath)
        {
            if (string.IsNullOrWhiteSpace(installPath))
                return Path.GetTempPath();

            return Path.Combine(installPath, "Updates");
        }

        public static bool IsWindows => Environment.OSVersion.Platform == PlatformID.Win32NT;

        public static bool IsDebug
        {
            get
            {
#if DEBUG
                return true;
#else
                return false;
#endif
            }
        }

    }
}
