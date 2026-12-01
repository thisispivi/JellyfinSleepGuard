using Jellyfin.Plugin.SleepGuard.Api;

namespace Jellyfin.Plugin.SleepGuard.Tests;

public sealed class ConfigPageTests
{
    [Fact]
    public void ConfigPage_HidesEmbyInputLabelInColorRows()
    {
        using var stream = typeof(OverlayScriptBuilder).Assembly.GetManifestResourceStream("Jellyfin.Plugin.SleepGuard.Configuration.configPage.html");
        Assert.NotNull(stream);
        using var reader = new StreamReader(stream);

        var page = reader.ReadToEnd();

        // Without this rule the injected label takes the second grid column and the hex field wraps into a 3.2em column.
        Assert.Contains(".sg-color-row .inputLabel", page, StringComparison.Ordinal);
    }
}
