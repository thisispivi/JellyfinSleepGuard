using System.Reflection;
using Jellyfin.Plugin.SleepGuard.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.Logging.Abstractions;

namespace Jellyfin.Plugin.SleepGuard.Tests;

public sealed class PluginTests
{
    /// <summary>Answers every path with a temporary folder and every other call with its default value.</summary>
    public class FakeHost : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
            => targetMethod?.ReturnType == typeof(string)
                ? Path.Combine(Path.GetTempPath(), "sleepguard-tests")
                : null;
    }

    [Fact]
    public void SavedSettings_AreCorrectedBeforeTheyApply()
    {
        var plugin = new Plugin(
            DispatchProxy.Create<IApplicationPaths, FakeHost>(),
            DispatchProxy.Create<IXmlSerializer, FakeHost>(),
            NullLogger<PluginConfigurationValidator>.Instance);

        plugin.UpdateConfiguration(new PluginConfiguration
        {
            MaxContinuousMinutes = -10,
            OverlayCustomBackgroundUrl = "javascript:alert(1)"
        });

        Assert.Equal(0, plugin.GetConfiguration().MaxContinuousMinutes);
        Assert.Empty(plugin.GetConfiguration().OverlayCustomBackgroundUrl);
    }
}
