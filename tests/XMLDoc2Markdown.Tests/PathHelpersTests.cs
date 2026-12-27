using System;
using System.IO;
using System.Runtime.InteropServices;
using XMLDoc2Markdown.Utils;
using Xunit;

namespace XMLDoc2Markdown.Tests;

public sealed class PathHelpersTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "xmldoc2md-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, true);
        }
    }

    private string CreateRuntime(string framework, string version)
    {
        string dir = Path.Combine(_root, "shared", framework, version);
        Directory.CreateDirectory(dir);
        return dir;
    }

    [Fact]
    public void NetCoreSharedPath_UsesTheGivenRuntimeNotTheHighestInstalled()
    {
        string runtime10 = CreateRuntime("Microsoft.NETCore.App", "10.0.16");
        CreateRuntime("Microsoft.NETCore.App", "11.0.1");

        // Trailing separator as returned by RuntimeEnvironment.GetRuntimeDirectory().
        string result = PathHelpers.GetNetCoreSharedPath(runtime10 + Path.DirectorySeparatorChar);

        Assert.Equal(runtime10, result);
    }

    [Fact]
    public void AspNetCoreSharedPath_PicksTheSameVersionAsTheRuntime()
    {
        string runtime10 = CreateRuntime("Microsoft.NETCore.App", "10.0.16");
        CreateRuntime("Microsoft.NETCore.App", "11.0.1");
        string aspNet10 = CreateRuntime("Microsoft.AspNetCore.App", "10.0.16");
        CreateRuntime("Microsoft.AspNetCore.App", "11.0.1");

        Assert.Equal(aspNet10, PathHelpers.GetAspNetCoreSharedPath(runtime10));
    }

    [Fact]
    public void AspNetCoreSharedPath_FallsBackToTheNewestOfTheSameMajorVersion()
    {
        string runtime10 = CreateRuntime("Microsoft.NETCore.App", "10.0.16");
        CreateRuntime("Microsoft.AspNetCore.App", "10.0.9");
        string newest = CreateRuntime("Microsoft.AspNetCore.App", "10.0.12");
        CreateRuntime("Microsoft.AspNetCore.App", "11.0.1");

        Assert.Equal(newest, PathHelpers.GetAspNetCoreSharedPath(runtime10));
    }

    [Fact]
    public void AspNetCoreSharedPath_IsNullWhenNoFrameworkOfTheSameMajorVersionIsInstalled()
    {
        string runtime10 = CreateRuntime("Microsoft.NETCore.App", "10.0.16");
        CreateRuntime("Microsoft.AspNetCore.App", "11.0.1");

        Assert.Null(PathHelpers.GetAspNetCoreSharedPath(runtime10));
    }

    [Fact]
    public void AspNetCoreSharedPath_IsNullWhenAspNetCoreIsNotInstalled()
    {
        string runtime = CreateRuntime("Microsoft.NETCore.App", "10.0.16");

        Assert.Null(PathHelpers.GetAspNetCoreSharedPath(runtime));
    }

    [Fact]
    public void NetCoreSharedPath_OfTheRunningProcessIsTheFrameworkItRunsOn()
    {
        string path = PathHelpers.GetNetCoreSharedPath();

        Assert.True(File.Exists(Path.Combine(path, "System.Private.CoreLib.dll")), path);
        Assert.Equal(
            Path.TrimEndingDirectorySeparator(RuntimeEnvironment.GetRuntimeDirectory()),
            path);
    }
}
