# SleepGuard user guide

How to install, configure, and test SleepGuard on a Jellyfin server.

## Install SleepGuard

1. Open Jellyfin: `Dashboard -> Plugins -> Repositories`.
2. Add this repository URL:

   ```text
   https://github.com/thisispivi/JellyfinSleepGuard/releases/latest/download/manifest.json
   ```

3. Install SleepGuard from the plugin catalog.
4. Restart Jellyfin.
5. Open `Dashboard -> Plugins -> SleepGuard`.

The default settings work without changes: playback pauses after 2 hours of
continuous play or after 3 autoplay episodes.

## Basic settings

Open `Dashboard -> Plugins -> SleepGuard`.

- Enable SleepGuard.
- Choose whether SleepGuard should `Pause` or `Stop`.
- Set the continuous playback limit in minutes.
- Set the autoplay episode limit.
- Set the grace period, which is the delay between the prompt and the final
  pause or stop.

The Advanced section holds user filtering, media type filtering, a night-only
time window, and custom prompt text.

## Appearance settings

Open `Dashboard -> Plugins -> SleepGuard -> Appearance` to customize the
browser overlay.

- Choose a solid background, a custom image URL, or the default now-playing
  artwork background.
- In artwork mode, SleepGuard reads Jellyfin Web metadata on a best-effort
  basis: series backdrop first, then item backdrop, then primary image.
- Adjust the fallback background, overlay text, continue button, dismiss
  button, artwork dimming, artwork blur, and prompt panel opacity.
- Check the look in the live preview before saving.

Artwork backgrounds need the Jellyfin Web client to expose current playback
metadata to the injected script. When that metadata is missing, SleepGuard
falls back to the configured solid background without an error.

## Overlay setup

SleepGuard serves its browser overlay at this Jellyfin server endpoint:

```text
/SleepGuard/overlay.js
```

If Jellyfin runs under a URL prefix, for example `/jellyfin/jellyfin`, the real
URL is under that prefix:

```text
/jellyfin/jellyfin/SleepGuard/overlay.js
```

The overlay is installed only through a JavaScript Injector script entry. To
load it in Jellyfin Web:

1. Install a JavaScript Injector plugin for Jellyfin.
2. Open `Dashboard -> Plugins -> JavaScript Injector`.
3. Click `Add Script`.
4. Name it `SleepGuard`.
5. Paste this code into the JavaScript code box:

   ```js
   (() => {
     const endpoint = "SleepGuard/overlay.js";
     const getOverlayUrl = () => {
       if (window.ApiClient && typeof window.ApiClient.getUrl === "function") {
         return window.ApiClient.getUrl(endpoint);
       }

       const webIndex = window.location.pathname.toLowerCase().indexOf("/web");
       const basePath =
         webIndex >= 0 ? window.location.pathname.slice(0, webIndex) : "";
       return window.location.origin + basePath + "/" + endpoint;
     };

     if (document.querySelector('script[data-sleepguard-overlay="true"]'))
       return;

     const script = document.createElement("script");
     script.dataset.sleepguardOverlay = "true";
     script.src = getOverlayUrl();
     script.defer = true;
     script.onerror = () =>
       console.warn("[SleepGuard] Failed to load overlay script:", script.src);
     document.head.appendChild(script);
   })();
   ```

6. Enable the script.
7. Save.
8. Refresh Jellyfin Web in your browser.

## Testing your setup

These steps confirm SleepGuard works without waiting hours.

1. Install SleepGuard and restart Jellyfin.
2. Install a JavaScript Injector plugin.
3. Add the SleepGuard loader script from [Overlay setup](#overlay-setup).
4. Refresh Jellyfin Web.
5. Start playing a video in Jellyfin Web.
6. Open browser developer tools and run:

   ```js
   window.SleepGuardOverlay;
   ```

   If the overlay script loaded, this returns an object with `show`, `hide`,
   and `settings`.

7. In `Dashboard -> Plugins -> SleepGuard -> Test Mode`:
   - Enable test mode.
   - Set `Continuous seconds` to `15`.
   - Enable `Dry run`.
   - Enable `Log rule checks`.
   - Save.

8. Play something for at least 15 seconds.
9. Check the Jellyfin server log. The continuous-time rule should fire, followed
   by a dry-run line saying SleepGuard would send the pause or stop command.

When you finish testing, disable test mode or set `Continuous seconds` back to
`0`.
