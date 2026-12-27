using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace XMLDoc2Markdown.Utils;

/// <summary>
/// Resolves the shared framework folders the assembly load context falls back to.
/// The folders always belong to the runtime the tool is running on: loading framework assemblies of
/// another (for example newer) runtime into the running one fails with "format is invalid" errors.
/// </summary>
internal static class PathHelpers
{
    private const string NetCoreAppName = "Microsoft.NETCore.App";
    private const string AspNetCoreAppName = "Microsoft.AspNetCore.App";

    /// <summary>
    /// Folder of the Microsoft.NETCore.App framework the tool runs on.
    /// </summary>
    internal static string GetNetCoreSharedPath()
    {
        return GetNetCoreSharedPath(RuntimeEnvironment.GetRuntimeDirectory());
    }

    /// <summary>
    /// Folder of the Microsoft.AspNetCore.App framework matching the runtime the tool runs on,
    /// or <c>null</c> when it is not installed.
    /// </summary>
    internal static string GetAspNetCoreSharedPath()
    {
        return GetAspNetCoreSharedPath(RuntimeEnvironment.GetRuntimeDirectory());
    }

    internal static string GetNetCoreSharedPath(string runtimeDirectory)
    {
        return Path.GetFullPath(runtimeDirectory)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    internal static string GetAspNetCoreSharedPath(string runtimeDirectory)
    {
        // <root>/shared/Microsoft.NETCore.App/<version>  ->  <root>/shared/Microsoft.AspNetCore.App/<version>
        DirectoryInfo netCoreVersionDir = new(GetNetCoreSharedPath(runtimeDirectory));
        DirectoryInfo sharedDir = netCoreVersionDir.Parent?.Parent;
        if (sharedDir == null || netCoreVersionDir.Parent.Name != NetCoreAppName)
        {
            return null;
        }

        string aspNetPath = Path.Combine(sharedDir.FullName, AspNetCoreAppName);
        if (!Directory.Exists(aspNetPath))
        {
            return null;
        }

        string sameVersion = Path.Combine(aspNetPath, netCoreVersionDir.Name);
        if (Directory.Exists(sameVersion))
        {
            return sameVersion;
        }

        // Same major version only: a different major version would be loaded into the wrong runtime.
        string major = netCoreVersionDir.Name.Split('.')[0] + ".";
        return Directory.GetDirectories(aspNetPath)
            .Where(dir => Path.GetFileName(dir).StartsWith(major, StringComparison.Ordinal))
            .OrderBy(dir => ParseVersion(Path.GetFileName(dir)))
            .LastOrDefault();
    }

    private static Version ParseVersion(string directoryName)
    {
        // Preview folders look like "11.0.0-preview.1.12345"; the numeric part is enough to order them.
        string numeric = directoryName.Split('-')[0];
        return Version.TryParse(numeric, out Version version) ? version : new Version(0, 0);
    }
}
