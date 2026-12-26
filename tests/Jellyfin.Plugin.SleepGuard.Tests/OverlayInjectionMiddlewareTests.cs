using System.Text;
using Jellyfin.Plugin.SleepGuard.Api;
using Jellyfin.Plugin.SleepGuard.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Jellyfin.Plugin.SleepGuard.Tests;

public sealed class OverlayInjectionMiddlewareTests
{
    private const string Page = "<html><body><div id=\"root\"></div></body></html>";

    private sealed class FixedConfiguration(PluginConfiguration configuration) : IPluginConfigurationAccessor
    {
        public PluginConfiguration GetConfiguration() => configuration;
    }

    private static async Task<(HttpContext Context, string Body)> ServeAsync(
        string path,
        string contentType = "text/html",
        int statusCode = StatusCodes.Status200OK,
        bool overlayEnabled = true)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Get;
        context.Request.Path = path;
        context.Request.Headers.AcceptEncoding = "br, gzip";
        context.Request.Headers.IfNoneMatch = "\"page\"";
        var sent = new MemoryStream();
        context.Response.Body = sent;

        var middleware = new OverlayInjectionMiddleware(
            async inner =>
            {
                inner.Response.StatusCode = statusCode;
                inner.Response.ContentType = contentType;
                inner.Response.Headers.ETag = "\"page\"";
                var bytes = Encoding.UTF8.GetBytes(Page);
                inner.Response.ContentLength = bytes.Length;
                await inner.Response.Body.WriteAsync(bytes, TestContext.Current.CancellationToken);
            },
            new FixedConfiguration(new PluginConfiguration { OverlayEnabled = overlayEnabled }),
            NullLogger<OverlayInjectionMiddleware>.Instance);

        await middleware.InvokeAsync(context);
        return (context, Encoding.UTF8.GetString(sent.ToArray()));
    }

    [Theory]
    [InlineData("/web/")]
    [InlineData("/web/index.html")]
    [InlineData("/jellyfin/web/index.html")]
    public async Task WebPage_GetsTheOverlayScript(string path)
    {
        var (context, body) = await ServeAsync(path);

        Assert.EndsWith(OverlayInjectionMiddleware.ScriptTag + "</body></html>", body, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetByteCount(body), context.Response.ContentLength);
        // The browser must not reuse a copy cached before the setting changed.
        Assert.Empty(context.Response.Headers.ETag.ToString());
        Assert.Empty(context.Request.Headers.IfNoneMatch.ToString());
        Assert.Empty(context.Request.Headers.AcceptEncoding.ToString());
    }

    [Theory]
    [InlineData("/web/main.js", "text/javascript", 200, true)]
    [InlineData("/web/index.html", "application/json", 200, true)]
    [InlineData("/web/index.html", "text/html", 404, true)]
    [InlineData("/web/index.html", "text/html", 200, false)]
    public async Task OtherResponses_StayUnchanged(string path, string contentType, int statusCode, bool overlayEnabled)
    {
        var (context, body) = await ServeAsync(path, contentType, statusCode, overlayEnabled);

        Assert.Equal(Page, body);
        Assert.Equal("\"page\"", context.Response.Headers.ETag.ToString());
    }

    [Fact]
    public void ScriptTag_StopsTheOldInjectorSnippetFromLoadingASecondCopy()
        => Assert.Contains("data-sleepguard-overlay=\"true\"", OverlayInjectionMiddleware.ScriptTag, StringComparison.Ordinal);
}
