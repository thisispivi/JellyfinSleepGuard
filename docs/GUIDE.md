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

- **General**: turn SleepGuard on or off, set the limits, and choose whether it
  pauses or stops. `Time to answer` is the delay between the prompt and the
  pause or stop. The line at the top says what the current settings do.
- **Appearance**: text, language, background, and colors of the browser overlay.
- **Schedule and users**: limit SleepGuard to certain hours, kinds of media, or
  users.
- **Test mode**: a short limit, a dry run, and extra logging.

Changes apply after you press `Save`.

## Appearance settings

Open `Dashboard -> Plugins -> SleepGuard -> Appearance` to customize the
browser overlay.

- Choose a solid background, a custom image URL, or the default now-playing
  artwork background.
- In artwork mode, SleepGuard reads Jellyfin Web metadata on a best-effort
  basis: series backdrop first, then item backdrop, then primary image.
- Adjust the background color, overlay text, buttons, artwork dimming,
  artwork blur, and panel opacity.
- Check the look in the live preview before saving.

Artwork backgrounds need the Jellyfin Web client to expose current playback
metadata to the injected script. When that metadata is missing, SleepGuard
falls back to the configured solid background without an error.

## Overlay setup

The overlay needs no setup. SleepGuard adds one script tag to the Jellyfin Web
page while the server sends it. The files on disk stay unchanged, so it also
works with a read-only web folder, under a URL prefix, and after a Jellyfin
update.

After you install or update SleepGuard, restart Jellyfin and refresh the
Jellyfin Web tabs that are already open.

To turn the overlay off, switch off `Full-screen prompt in Jellyfin Web` in the
General tab. SleepGuard still pauses or stops playback.

### Upgrading from 0.3 or earlier

Earlier versions loaded the overlay through a JavaScript Injector plugin. Delete
the SleepGuard script there. If you leave it, the overlay still loads only once.

## Testing your setup

These steps confirm SleepGuard works without waiting hours.

1. Install SleepGuard and restart Jellyfin.
2. Refresh Jellyfin Web.
3. Start playing a video in Jellyfin Web.
4. Open browser developer tools and run:

   ```js
   window.SleepGuardOverlay;
   ```

   If the overlay script loaded, this returns an object with `show`, `hide`,
   and `settings`.

5. In `Dashboard -> Plugins -> SleepGuard -> Test mode`:
   - Turn on `Use test mode`.
   - Set `Continuous playback` to `15` seconds.
   - Enable `Dry run`.
   - Enable `Log every check`.
   - Save.

6. Play something for at least 15 seconds.
7. Check the Jellyfin server log. The continuous-time rule should fire, followed
   by a dry-run line saying SleepGuard would send the pause or stop command.

When you finish testing, turn off `Use test mode` and save.
