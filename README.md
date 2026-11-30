# Nativefy

**A serverless, local-first, anonymous YouTube client for Windows.**

Nativefy is a native Windows application built with C# and WinUI 3. It brings YouTube discovery, channels, playlists, music and video playback into one desktop experience, with all of your personal data kept on your own device.

Nativefy has no backend of its own and no accounts. Everything it knows about you (liked media, playlists, history, liked channels, settings) is stored locally.

> **Generation 2.** Nativefy gen 2 starts at **v26.11.8.0-alpha**. It replaces YoutubeExplode with [TubeSharp](https://github.com/boba1010/TubeSharp), a metadata library written specifically for Nativefy that talks to YouTube's InnerTube API directly. TubeSharp exposes far more metadata than before, which makes Nativefy feel much closer to YouTube itself, and it enabled the new notification center.

> 📱 **Coming soon to Android.** Nativefy is on its way to Android, bringing the same serverless, local-first experience to your phone.

## Core Features

### 🔎 YouTube Search

Discover videos, playlists and channels without a YouTube account.

- Search for videos, playlists and channels.
- Distinguish between playable media, playlists and channels in the results.
- Deduplicate results by ID.
- Remember your search queries locally (they also feed your Home feed).
- Convert results into Nativefy's internal media models.

### 🏠 Home Feed

A personalized, locally generated feed.

- Built from your saved search queries; no Nativefy server or YouTube account is involved.
- Hero carousel with featured picks and "You might like this instead" side cards.
- Shuffled, de-duplicated feed of videos below the hero.
- Each entry shows the channel, its avatar, thumbnail, duration, view count and publish time.

### 📺 Channels

Full channel pages, powered by TubeSharp's richer metadata.

- Channel header with avatar, banner, handle, verified badge, subscriber count, video count and description.
- **Home** tab with the channel's shelves of videos.
- **Videos** tab with continuation-based paging.
- Like a channel to add it to **Liked Channels**.

### ▶️ Audio and Video Playback

- Play YouTube media directly in the app, with a dedicated player page and a persistent player bar.
- Playback controls: play, pause, previous, next, shuffle and repeat.
- Playlist-based playback, coordinated by a central `PlaybackController`.
- Selectable default video quality from **144p up to 1440p**.
- Ambient glow backdrop and image viewer that adapt to the current artwork.
- Rich media info: title, channel, channel avatar, thumbnail, duration, views and upload date.

### 🔔 Notification Center

A bell in the title bar collects what's going on in the app.

- Notifications have a severity: **Info**, **Success**, **Warning** or **Failure**, so information, warnings and errors are easy to tell apart.
- An unread badge shows how many notifications you haven't seen; opening the center marks them as read.
- Notifications update in place, so a single entry can show live progress rather than flooding the list.
- Currently used for download progress (speed and ETA), completion, cancellation and failure, with the plumbing in place for the rest of the app to report through.

### 💾 Media Cache

Streams are fetched once and kept on your device.

- Downloaded media is stored in a local cache and replayed from disk without downloading it again.
- Configurable cache size (1 GB to 100 GB, 5 GB by default); the least recently used entries are evicted when the limit is reached.
- Optional cleanup of duplicate videos that were cached at different resolutions.

### 📚 Library

Manage personal collections locally.

- Create and manage your own playlists.
- Save online YouTube playlists locally.
- Like media into the dedicated **Liked Media** collection.
- **Liked Channels** for the channels you follow (the heart unlikes).
- **History** of what you've watched, which you can clear from Settings.
- A collapsible sidebar with groups and your playlists.

### ⚙️ Settings

- Default video quality.
- Browser selection (Edge, Chrome, Firefox or Brave), used to pass cookies to yt-dlp for streams that need them.
- Media cache size and duplicate cleanup.
- Clear watch history.

### 🔒 Privacy and Architecture

- No Nativefy-owned servers.
- No Nativefy account system or cloud profile.
- All user data lives in local files under `%LOCALAPPDATA%\Nativefy`.
- No YouTube sign-in is required for search, browsing or playback.

Nativefy still communicates with YouTube to fetch metadata and media. "Serverless" describes Nativefy's own infrastructure; it does not mean the application works without a network connection.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 11 | Application runtime |
| WinUI 3 | Native Windows UI |
| Windows App SDK 2.x | Windows application platform |
| [TubeSharp](https://github.com/boba1010/TubeSharp) | YouTube metadata (search, videos, playlists, channels) via InnerTube |
| yt-dlp | Stream download for playback (bundled with the app) |
| Windows Media APIs (`MediaPlayer`) | Media playback |
| System.Text.Json (source generated) | Local data and settings storage |
| CommunityToolkit.Mvvm | MVVM infrastructure and messaging |
| CommunityToolkit.WinUI controls | Settings controls, segmented control, shimmer loading |
| Win2D | Blurred and ambient image effects |
| FluentIcons.WinUI | Iconography |
| Microsoft.Extensions.DependencyInjection | Dependency injection |
| Native AOT | Publish target for fast startup and small footprint |

## Architecture

Nativefy is split into separate projects so the UI and the YouTube logic stay independent.

### Nativefy

The main WinUI 3 application.

- Views, controls and navigation.
- ViewModels and application state.
- Dependency injection and service registration.
- Local data storage and settings.
- Playlist, liked media, liked channels and history management.
- Playback coordination and the media cache.
- The notification center.

### Nativefy.Engine

The YouTube layer. It wraps TubeSharp and exposes Nativefy-shaped models to the app through a single `NativefyEngine`.

| Engine | Responsibility |
|---|---|
| `SearchEngine` | Search for videos, playlists and channels |
| `PlaylistEngine` | Playlist details and paged playlist videos |
| `ChannelEngine` | Channel info, Home shelves and paged Videos |
| `FeedEngine` | Builds the Home feed from search queries |

It targets metadata only. Stream download is handled in the app by yt-dlp, not by the engine.

### Nativefy.Test

A small console project for exercising the engine by hand (channel, videos, and so on).

---

## Playback Pipeline

```text
          YouTube (InnerTube)
                  |
            TubeSharp
                  |
                  v
          Nativefy.Engine
        (metadata, models)
                  |
                  v
         PlaybackController
                  |
                  v
             MediaLoader
                  |
                  v
        StreamingBackend ---> MediaCache
           (yt-dlp)         (cache hit: skip download)
                  |
                  v
        Windows MediaPlayer
```

`MediaLoader` reports each stage (loading, downloading, progress, downloaded, opening, opened, failed, cancelled). The player bar turns those reports into UI state and notification-center entries.

### Progressive Playlist Loading

Playlists are loaded in pages instead of all at once.

1. The first page of playlist items is fetched.
2. Playback can begin right away.
3. Further pages are requested with continuation tokens as needed.

Media that fails to load is reported without stopping the rest of the playlist.

---

## Local Data Storage

Nativefy stores its data as JSON files, serialized with source-generated `System.Text.Json` for AOT compatibility. There is no database server and no SQL.

Everything lives under `%LOCALAPPDATA%\Nativefy`:

| File / folder | Contents |
|---|---|
| `nativefy.config` | Settings (cache size, duplicate cleanup, browser) |
| `nativefy.userplaylists` | Your playlists |
| `nativefy.userlikedmedia` | Liked Media |
| `nativefy.userlikedchannels` | Liked Channels |
| `nativefy.userhistory` | Watch history |
| `nativefy.searchqueries` | Saved search queries |
| `Videos/` | Media cache and its index |

---

## Project Structure

```text
Nativefy/
├── Nativefy/                  # WinUI 3 app
│   ├── Views/                 # Pages (Home, Search, Channel, Playlist, History, Settings, ...)
│   ├── ViewModels/
│   ├── Models/                # Media, notifications, sidebar models
│   ├── Services/              # Local metadata, feed, playback backend, media cache
│   ├── Playback/              # PlaybackController, session, navigator
│   ├── Controls/              # LibraryNavigationView, PlaybackControlBar, ambient visuals, ...
│   ├── Messages/              # Messenger messages (navigation, notifications, ...)
│   ├── DbContexts/            # Local JSON data provider
│   ├── Settings/              # Config
│   └── ...
│
├── Nativefy.Engine/           # TubeSharp-backed YouTube layer
│   ├── SearchEngine.cs
│   ├── PlaylistEngine.cs
│   ├── ChannelEngine.cs
│   ├── FeedEngine.cs
│   └── ...
│
├── Nativefy.Test/             # Manual engine test console
│
└── Nativefy.slnx
```

---

## Design Philosophy

**1. Privacy first**

No Nativefy backend, no accounts, no tracking infrastructure.

**2. Local-first**

Personal organization and application data belong on the user's device.

**3. Native performance**

Built with C# and WinUI 3 and published with Native AOT, rather than wrapping a web app in a desktop shell.

**4. A real YouTube experience**

Rich metadata (channels, avatars, banners, views, upload dates) so Nativefy feels like YouTube, without needing a YouTube account.

**5. Simplicity**

No Nativefy account, no Nativefy cloud service, and no unnecessary infrastructure.

---

## Building from Source

### Requirements

- Windows 10 (1809) or later; Windows 11 recommended
- Visual Studio with the WinUI / Windows App SDK workload
- .NET 11 SDK
- Windows SDK 10.0.26100

### Build

Clone the repository:

```bash
git clone https://github.com/boba1010/Nativefy.git
```

Open `Nativefy.slnx` in Visual Studio and build the solution. TubeSharp is restored from NuGet; yt-dlp is bundled with the app project.

> Nativefy is in alpha, and TubeSharp is in early access, so expect things to change.

---

**Nativefy — Your media, your device, your experience.**``code``