# Mare YT Downloader v0.4.3

![Mare YT Downloader app icon](MareYTDownloader.png)

A Windows desktop app for downloading video and audio with yt-dlp. Choose English, Serbian (Latin), or Hungarian from **Settings → Interface language**. The choice is saved between launches.

**Read this guide in:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Quick start

1. Download the portable ZIP from the repository's Releases page and extract it to a folder you can write to.
2. Start `Start-MareYTDownloader.cmd` (or run `MareYTDownloader.exe`).
3. On first launch, the app downloads the official Windows `yt-dlp.exe` to `%LOCALAPPDATA%\MareYTDownloader\tools`.
4. Paste a video or playlist URL, choose Basic or Advanced mode and a format, then add it to the queue.

No Python, installer, or administrator rights are required. Windows 10/11 with .NET Framework 4.8 is recommended. Internet access is required to install/update yt-dlp and check releases.

## Features

- English, Serbian, and Hungarian interface, saved across launches.
- Basic quality presets and Advanced video/audio formats from yt-dlp metadata.
- Playlist detection and download queue with progress, cancellation, retry, per-item removal, and completion cleanup.
- Clipboard paste and remembered download folder.
- Startup checks, optional automatic yt-dlp updates, manual update, Stable/Nightly channels. Updates wait until analysis and downloads are idle.
- Diagnostics for yt-dlp, JavaScript runtimes, FFmpeg, and FFprobe.
- Custom icon in the app window, taskbar, and system tray.
- Folder and custom tool path fields keep a readable width as the window resizes.

## yt-dlp, JavaScript, and FFmpeg

The app updates yt-dlp independently from the GUI by using its official release channel and yt-dlp's own updater. YouTube also needs a supported JavaScript runtime for challenge solving; the app detects Deno, Node.js, Bun, and QuickJS. Deno is recommended. Check yt-dlp's [EJS setup guide](https://github.com/yt-dlp/yt-dlp/wiki/EJS) for current runtime requirements.

FFmpeg and FFprobe are needed to merge separate video/audio streams and convert audio formats such as MP3. Install them separately or provide custom paths in Settings. See [yt-dlp dependencies](https://github.com/yt-dlp/yt-dlp#dependencies).

The GUI does not update itself. Replace the app folder when a newer GUI version is published. Your yt-dlp installation and settings remain in your Windows profile.

## Build and tests

Run `build.ps1` in PowerShell to rebuild with the .NET Framework C# compiler. Run `Test.ps1` to compile and run the core tests. The tests cover format parsing, playlist summaries, language translations, version comparison, and Windows command-line quoting; they do not download media.

See [README.sr.md](README.sr.md) or [README.hu.md](README.hu.md) for full Serbian and Hungarian instructions.
