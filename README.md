<div align="center">
  <img alt="JellyfinSleepGuard banner" src="./images/readme-banner.png" width="100%">
</div>

# [SleepGuard for Jellyfin](https://github.com/thisispivi/JellyfinSleepGuard)

A Jellyfin server plugin, written in C# on .NET 10, that pauses or stops
playback when a session looks like it has turned into an overnight autoplay
run. An optional "Are you still watching?" overlay for Jellyfin Web is written
in TypeScript and loaded through a JavaScript Injector plugin.

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white) ![.NET](https://img.shields.io/badge/.net-512BD4.svg?style=for-the-badge&logo=dotnet&logoColor=white) ![Jellyfin](https://img.shields.io/badge/jellyfin-00A4DC.svg?style=for-the-badge&logo=jellyfin&logoColor=white) ![TypeScript](https://img.shields.io/badge/typescript-%23007ACC.svg?style=for-the-badge&logo=typescript&logoColor=white) ![Node.js](https://img.shields.io/badge/node.js-6DA55F.svg?style=for-the-badge&logo=node.js&logoColor=white) ![npm](https://img.shields.io/badge/npm-%23CB3837.svg?style=for-the-badge&logo=npm&logoColor=white) ![xUnit](https://img.shields.io/badge/xunit-5E2750.svg?style=for-the-badge) ![GitHub Actions](https://img.shields.io/badge/github_actions-2088FF.svg?style=for-the-badge&logo=githubactions&logoColor=white) ![AI-generated](https://img.shields.io/badge/ai--generated-FF69B4.svg?style=for-the-badge)

To use the plugin, follow the [quick start](#quick-start). The
[user guide](./docs/GUIDE.md) covers every setting, the browser overlay, and
how to test your setup.

## Tech Stack

- **Plugin**: C# on .NET 10, built against the Jellyfin 12 server packages.
- **Overlay**: TypeScript in strict mode with no runtime dependencies, compiled
  by `tsc` and embedded in the plugin DLL.
- **Tests**: xUnit v3.
- **CI and releases**: GitHub Actions.

## Features

### Server-side limits

- Pause or stop playback after a continuous playback limit, set in minutes.
- Pause or stop after a number of autoplay episodes.
- A grace period between the prompt and the final pause or stop.
- Optional filters by user and media type, a night-only time window, and
  custom prompt text.
- The pause or stop still fires when the browser overlay is not installed.

### Browser overlay

- An "Are you still watching?" prompt in Jellyfin Web.
- A solid background, a custom image URL, or the now-playing artwork.
- Adjustable colors, buttons, artwork dimming and blur, and panel opacity,
  with a live preview on the settings page.

### Test mode

- A short continuous-time limit in seconds, a dry run that sends no command,
  and logging of every rule check.

## Screenshots

The overlay on an episode of a TV series, with the default settings: the
series backdrop, dimmed and blurred behind the prompt.

![Overlay over a blurred series backdrop](./docs/screenshots/overlay-series-backdrop.png)

The same prompt with other appearance settings:

| Episode image first | Sharp artwork, lighter panel |
| --- | --- |
| ![Overlay over the episode image](./docs/screenshots/overlay-episode-image.png) | ![Overlay over sharp artwork](./docs/screenshots/overlay-sharp-artwork.png) |
| **Solid background, custom colors** | **Italian, with custom prompt text** |
| ![Overlay with a solid background and custom colors](./docs/screenshots/overlay-custom-colors.png) | ![Overlay in Italian](./docs/screenshots/overlay-italian.png) |

The settings page in `Dashboard -> Plugins -> SleepGuard`:

| Main | Appearance |
| --- | --- |
| ![Main settings](./docs/screenshots/settings-main.png) | ![Appearance settings with live preview](./docs/screenshots/settings-appearance.png) |
| **Advanced** | **Test Mode** |
| ![Advanced settings](./docs/screenshots/settings-advanced.png) | ![Test mode settings](./docs/screenshots/settings-test-mode.png) |
| ![About tab](./docs/screenshots/settings-about.png) | |

## How it works

```mermaid
flowchart LR
    Sessions["Jellyfin playback sessions"] --> Monitor["Session monitor"]
    Monitor --> Rules["Rules: continuous time, autoplay episodes"]
    Rules --> Prompt["Prompt and grace period"]
    Prompt --> Action["Pause or stop command"]
    Server["SleepGuard plugin"] -->|"/SleepGuard/overlay.js"| Injector["JavaScript Injector"]
    Injector --> Web["Overlay in Jellyfin Web"]
```

1. The plugin follows every playback session on the server and counts
   continuous play time and autoplay episodes.
2. When a rule fires, SleepGuard sends a prompt. If nobody answers within the
   grace period, it pauses or stops playback.
3. The optional browser overlay, loaded through a JavaScript Injector plugin,
   shows the "Are you still watching?" prompt in Jellyfin Web. Without it, the
   pause or stop still fires.

The [architecture notes](./docs/ARCHITECTURE.md) explain the internals.

## Getting Started

### Quick start

1. Open Jellyfin: `Dashboard -> Plugins -> Repositories`.
2. Add this repository URL:

   ```text
   https://github.com/thisispivi/JellyfinSleepGuard/releases/latest/download/manifest.json
   ```

3. Install SleepGuard from the plugin catalog and restart Jellyfin.
4. Open `Dashboard -> Plugins -> SleepGuard`.

The default settings work without changes: playback pauses after 2 hours of
continuous play or after 3 autoplay episodes. SleepGuard targets Jellyfin 12;
servers on 10.11 stay on SleepGuard 0.1.0.22. To add the browser overlay,
follow [Overlay setup](./docs/GUIDE.md#overlay-setup).

### Development

You need the .NET 10 SDK and Node 22.

```powershell
git clone https://github.com/thisispivi/JellyfinSleepGuard.git
cd JellyfinSleepGuard
dotnet build Jellyfin.Plugin.SleepGuard.sln
```

`dotnet build` also compiles the TypeScript overlay.

### Commands

| Command                                                            | What it does                      |
| ------------------------------------------------------------------ | --------------------------------- |
| `dotnet build Jellyfin.Plugin.SleepGuard.sln -c Release`           | Builds the plugin and the overlay |
| `dotnet test Jellyfin.Plugin.SleepGuard.sln -c Release --no-build` | Runs the xUnit tests              |
| `dotnet format Jellyfin.Plugin.SleepGuard.sln --verify-no-changes` | Checks formatting                 |
| `npm ci && npm run check` (in `client/`)                           | Checks the overlay                |
| `npm run build` (in `client/`)                                     | Builds only the overlay           |

## Development checks

Before pushing, run the format check, the Release build, and the tests from the
[command table](#commands). For overlay changes, also run `npm ci && npm run check`
from `client/`. [CODING_GUIDELINES.md](./CODING_GUIDELINES.md) is the coding
standard.

## Deployment

SleepGuard ships through its GitHub releases. Each release attaches the plugin
zip and an updated `manifest.json`, the plugin repository manifest that lists
every published version. Jellyfin reads that manifest from the latest release:

```text
https://github.com/thisispivi/JellyfinSleepGuard/releases/latest/download/manifest.json
```

There is no GitHub Pages site. The committed `manifest.json` only seeds the
release manifest.

## Security

- The plugin runs inside Jellyfin and only sends pause, stop, and prompt
  commands to sessions on that server.
- `GET /SleepGuard/overlay.js` is anonymous, because the JavaScript Injector
  loader cannot add a token. It returns only the overlay display settings,
  with `no-cache, no-store`.
- The overlay has no runtime dependencies and is embedded in the plugin DLL.

## Troubleshooting

| Problem                                    | What to check                                                                                                                                                                                      |
| ------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Overlay does not appear                    | Confirm the JavaScript Injector script is enabled, then refresh Jellyfin Web.                                                                                                                      |
| `window.SleepGuardOverlay` is undefined    | The loader script did not run or the overlay failed to load. Check the browser console.                                                                                                            |
| `404` on `/SleepGuard/overlay.js`          | If Jellyfin is under a URL prefix, replace the old loader snippet with the current one in the [user guide](./docs/GUIDE.md#overlay-setup). Also rebuild/reinstall SleepGuard and restart Jellyfin. |
| Prompt appears but playback does not pause | Check whether the client accepts Jellyfin remote pause/stop commands.                                                                                                                              |
| Nothing happens during testing             | Enable dry run and rule-check logging, then watch the Jellyfin server log while a video plays.                                                                                                     |
| Too many logs                              | Turn off `Log rule checks` after testing.                                                                                                                                                          |

Useful log lines:

| Log line                             | Meaning                                                  |
| ------------------------------------ | -------------------------------------------------------- |
| `SleepGuard session monitor started` | SleepGuard loaded.                                       |
| `Rule ContinuousTimeRule fired`      | The continuous-time limit was reached.                   |
| `Rule AutoplayEpisodeRule fired`     | The autoplay episode limit was reached.                  |
| `SleepGuard sent prompt`             | Jellyfin accepted the prompt/toast request.              |
| `SleepGuard dry run`                 | Test mode dry run is on; no pause/stop command was sent. |
| `SleepGuard sent Pause command`      | SleepGuard sent the media-control command.               |
| `failed to send Pause command`       | The client did not accept the remote command.            |

## Versioning and releases

Releases are automatic and follow [Semantic Versioning](https://semver.org/).
Every pull request that changes code bumps the version in `build.yaml`, as
[AGENTS.md](./AGENTS.md#versioning-and-releases) describes. When CI passes on
`main`, the Release workflow tags the new version, publishes the
[GitHub release](https://github.com/thisispivi/JellyfinSleepGuard/releases),
and attaches the plugin zip and the updated `manifest.json` to it. Dependabot
alerts and security updates are on; the `fix-vulnerabilities` skill triages
them.

## Documentation

| Document                                       | Covers                                                    |
| ---------------------------------------------- | --------------------------------------------------------- |
| [User guide](./docs/GUIDE.md)                  | Install, settings, appearance, overlay setup, and testing |
| [Architecture](./docs/ARCHITECTURE.md)         | Internal design for contributors                          |
| [AGENTS.md](./AGENTS.md)                       | Workflow, versioning, and commit rules                    |
| [CODING_GUIDELINES.md](./CODING_GUIDELINES.md) | The coding standard                                       |
| [CHANGELOG.md](./CHANGELOG.md)                 | Changes in every version                                  |

## Project Structure

```text
.
├── src/Jellyfin.Plugin.SleepGuard/
│   ├── Rules/            Decide when a session crosses a limit
│   ├── Sessions/         Track playback per session
│   ├── Actions/          Prompt, pause, and stop
│   ├── Api/              Serve the overlay script
│   └── Configuration/    Settings and the dashboard page
├── tests/Jellyfin.Plugin.SleepGuard.Tests/   xUnit v3 tests
├── client/               TypeScript overlay for Jellyfin Web
├── docs/                 User guide and architecture notes
├── images/logo.png       Plugin logo
├── build.yaml            Plugin metadata and version
└── manifest.json         Seed for the release manifest
```

## Credits

Made by [Andrea Piras (Pivi)](https://linktree.pivi.dev/) · [GitHub](https://github.com/thisispivi)

- SleepGuard is a plugin for [Jellyfin](https://jellyfin.org/) and builds
  against the Jellyfin server packages (`Jellyfin.Controller`, `Jellyfin.Data`,
  `Jellyfin.Model`), licensed under
  [GPL-2.0](https://github.com/jellyfin/jellyfin/blob/master/LICENSE). This
  project is independent and is not affiliated with or endorsed by the
  Jellyfin project.
- The browser overlay is loaded through the
  [JavaScript Injector](https://github.com/n00bcodr/Jellyfin-JavaScript-Injector)
  plugin.
- Tests use [xUnit](https://xunit.net/) (Apache 2.0).

## License

GPL-2.0-only. See [LICENSE](LICENSE).
