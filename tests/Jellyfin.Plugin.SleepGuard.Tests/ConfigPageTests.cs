using System.Reflection;
using Jellyfin.Plugin.SleepGuard.Api;
using Jellyfin.Plugin.SleepGuard.Configuration;

namespace Jellyfin.Plugin.SleepGuard.Tests;

public sealed class ConfigPageTests
{
    private static string ReadPage()
    {
        using var stream = typeof(OverlayScriptBuilder).Assembly.GetManifestResourceStream("Jellyfin.Plugin.SleepGuard.Configuration.configPage.html");
        Assert.NotNull(stream);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [Fact]
    public void ConfigPage_CoversEverySetting()
    {
        var page = ReadPage();

        Assert.All(
            typeof(PluginConfiguration).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
            setting => Assert.Contains(setting.Name, page, StringComparison.Ordinal));
    }

    [Fact]
    public void ConfigPage_HasNoPlaceholdersForJellyfinToRewrite()
        => Assert.DoesNotContain("${", ReadPage(), StringComparison.Ordinal);

    [Theory]
    [InlineData("Jellyfin.Plugin.SleepGuard.Configuration.logo.png")]
    [InlineData("Jellyfin.Plugin.SleepGuard.Configuration.author.png")]
    public void ConfigPage_AboutImagesAreEmbedded(string resource)
    {
        Assert.NotNull(typeof(OverlayScriptBuilder).Assembly.GetManifestResourceInfo(resource));
    }
}
