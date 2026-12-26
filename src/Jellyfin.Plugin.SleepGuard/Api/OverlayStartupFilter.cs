using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace Jellyfin.Plugin.SleepGuard.Api;

/// <summary>
/// Puts <see cref="OverlayInjectionMiddleware"/> in front of the Jellyfin pipeline,
/// which plugins cannot reach in any other way.
/// </summary>
public sealed class OverlayStartupFilter : IStartupFilter
{
    /// <inheritdoc />
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        => app =>
        {
            app.UseMiddleware<OverlayInjectionMiddleware>();
            next(app);
        };
}
