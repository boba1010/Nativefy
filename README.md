# Nativefy

**A serverless, local-first, anonymous YouTube client for Windows and Android.**

Nativefy is a native application built with C# and .NET that brings YouTube discovery, channels, playlists, and media playback into a desktop and mobile experience.

It is designed around local data ownership: personal information stays on the user's device rather than depending on a Nativefy account or backend.

## Project Status

| Platform | Application | Status |
|---|---|---|
| Windows | Nativefy | Alpha |
| Android | Nativefy.Avalonia | Mobile Early Access |

## Core Principles

- **No account required:** Use Nativefy without signing in to a Nativefy account.
- **Local-first:** Personal data and application state are stored locally.
- **Serverless:** Nativefy does not require its own backend service.
- **Privacy-focused:** No centralized user profiles or server-side recommendation system.
- **Native applications:** Built with platform-oriented UI frameworks rather than a web-based application shell.

## Features

### YouTube Discovery

- Search for videos and channels.
- Browse video information and metadata.
- Explore channels and their content.
- Browse playlists.
- Access a locally maintained home feed.

### Media Playback

- Integrated video playback.
- Playback controls and media navigation.
- Support for media extraction through `yt-dlp`.
- Local media caching.
- Playback state management.

### Personal Library

- Local watch history.
- Local application data.
- Recently accessed content.
- Persistent settings.

### Privacy

Nativefy does not require users to create a Nativefy account.

Personal application data is stored locally, including history and other user-specific information. Nativefy does not operate a centralized backend to collect and synchronize this information.

## Technology Stack

### Windows

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 11 | Application runtime and framework |
| WinUI 3 | Native Windows UI |
| Windows App SDK | Windows application APIs |
| TubeSharp | YouTube metadata retrieval |
| yt-dlp | Media extraction |
| Windows Media APIs | Media playback |
| System.Text.Json | JSON serialization |
| CommunityToolkit.Mvvm | MVVM infrastructure |
| Dependency Injection | Application service composition |
| Native AOT | Native compilation |

### Android

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET | Application runtime |
| Avalonia UI | Cross-platform UI framework |
| TubeSharp | YouTube metadata retrieval |

## Architecture

Nativefy is organized into separate projects to keep application interfaces, shared infrastructure, and YouTube functionality independent.

```text
Nativefy
│
├── Nativefy.Shared
│
├── Nativefy.Engine
│
├── Nativefy
│
└── Nativefy.Avalonia
```

### Nativefy.Shared

Contains shared models, abstractions, and infrastructure used across application projects.

### Nativefy.Engine

Contains the YouTube-related functionality built around TubeSharp, separating metadata retrieval from the application interfaces.

### Nativefy

The Windows application, built with WinUI 3.

### Nativefy.Avalonia

The Android application, built with Avalonia UI.

## YouTube Integration

Nativefy uses [TubeSharp](https://github.com/boba1010/TubeSharp), a .NET library built around YouTube's InnerTube interface.

Starting with version `26.11.8.0-alpha`, Nativefy moved away from YouTubeExplode and adopted TubeSharp.

This migration provides access to richer YouTube metadata while allowing Nativefy to keep its own application logic separate from the underlying data retrieval implementation.

Media extraction is handled through `yt-dlp`.

## Local Data and Storage

Nativefy keeps user-specific application data on the local device.

The Windows application uses local JSON storage for persistent data such as history and application state.

Media caching is handled locally through the application's media infrastructure.

The Windows video cache is stored under:

```text
%LocalAppData%\Nativefy\Videos
```

## Development

Nativefy is developed primarily in C# using the .NET ecosystem.

The repository contains multiple application and infrastructure projects, allowing shared functionality to remain separate from platform-specific UI implementations.

### Building from Source

1. Clone the repository:

```bash
git clone https://github.com/boba1010/Nativefy.git
```

2. Open the solution in Visual Studio.
3. Restore the NuGet packages.
4. Select the desired application project and target platform.
5. Build and run the application.

The Windows application requires the Windows development workload and the appropriate Windows App SDK tooling.

## License

See the [LICENSE](https://github.com/boba1010/Nativefy/blob/Nativefy-main/LICENSE.txt)