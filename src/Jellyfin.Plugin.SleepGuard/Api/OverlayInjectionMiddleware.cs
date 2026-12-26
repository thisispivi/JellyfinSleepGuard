using System.Text;
using Jellyfin.Plugin.SleepGuard.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;

namespace Jellyfin.Plugin.SleepGuard.Api;

/// <summary>
/// Adds the overlay script tag to the Jellyfin Web page while it is being served.
/// The files on disk stay untouched, so read-only web folders and Jellyfin updates need no extra step.
/// </summary>
public sealed class OverlayInjectionMiddleware
{
    /// <summary>
    /// Relative to <c>/web/</c>, so it also works under a URL prefix. The data attribute makes the
    /// JavaScript Injector snippet from earlier versions skip its own copy.
    /// </summary>
    public const string ScriptTag = "<script defer data-sleepguard-overlay=\"true\" src=\"../SleepGuard/overlay.js\"></script>";

    private readonly RequestDelegate _next;
    private readonly IPluginConfigurationAccessor _configAccessor;
    private readonly ILogger<OverlayInjectionMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverlayInjectionMiddleware"/> class.
    /// </summary>
    /// <param name="next">The rest of the Jellyfin pipeline.</param>
    /// <param name="configAccessor">Accessor for the current plugin configuration.</param>
    /// <param name="logger">Logger for pages the tag could not be added to.</param>
    public OverlayInjectionMiddleware(
        RequestDelegate next,
        IPluginConfigurationAccessor configAccessor,
        ILogger<OverlayInjectionMiddleware> logger)
    {
        _next = next;
        _configAccessor = configAccessor;
        _logger = logger;
    }

    /// <summary>
    /// Serves the request, adding the script tag when it returns the Jellyfin Web page.
    /// </summary>
    /// <param name="context">The current request.</param>
    /// <returns>A task that completes when the response is written.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsWebPageRequest(context.Request) || !_configAccessor.GetConfiguration().OverlayEnabled)
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        // The page has to arrive whole and uncompressed to be edited.
        var requestHeaders = context.Request.Headers;
        requestHeaders.Remove(HeaderNames.AcceptEncoding);
        requestHeaders.Remove(HeaderNames.IfNoneMatch);
        requestHeaders.Remove(HeaderNames.IfModifiedSince);
        requestHeaders.Remove(HeaderNames.Range);

        var originalBody = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = originalBody;
        }

        var page = buffer.ToArray();
        if (context.Response.StatusCode == StatusCodes.Status200OK
            && context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true)
        {
            var html = Encoding.UTF8.GetString(page);
            var bodyEnd = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
            if (bodyEnd < 0)
            {
                _logger.LogWarning("SleepGuard could not add its overlay: the Jellyfin Web page has no closing body tag");
            }
            else
            {
                page = Encoding.UTF8.GetBytes(html.Insert(bodyEnd, ScriptTag));
                context.Response.ContentLength = page.Length;
                context.Response.Headers.Remove(HeaderNames.ETag);
                context.Response.Headers.Remove(HeaderNames.LastModified);
                context.Response.Headers.CacheControl = "no-cache";
            }
        }

        if (page.Length > 0)
        {
            await originalBody.WriteAsync(page, context.RequestAborted).ConfigureAwait(false);
        }
    }

    private static bool IsWebPageRequest(HttpRequest request)
        => HttpMethods.IsGet(request.Method)
            && request.Path.Value is { } path
            && (path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase));
}
