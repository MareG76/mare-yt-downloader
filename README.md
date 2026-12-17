# Mare YT Downloader v0.5.2

![Mare YT Downloader app icon](MareYTDownloader.png)

A Windows desktop app for downloading video and audio with yt-dlp. The interface is available in English, Serbian (Latin), and Hungarian. Choose a language under **Settings → Interface language**; the choice is saved between launches.

**Read this guide in:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Quick start

1. Download the portable ZIP from the repository's Releases page and extract it to a folder you can write to.
2. Start `Start-MareYTDownloader.cmd` or run `MareYTDownloader.exe`.
3. On first launch, the app downloads the official Windows versions of yt-dlp and Deno, plus FFmpeg and FFprobe, into `%LOCALAPPDATA%\MareYTDownloader\tools`.
4. Paste a video or playlist URL, choose Basic or Advanced mode and a format, then add it to the queue.

The portable ZIP stays small. An internet connection is needed on first launch; the FFmpeg package is about 200 MiB. No Python, installer, or administrator rights are required. Windows 11 with .NET Framework 4.8 is recommended.

## Features

- English, Serbian, and Hungarian interface, saved across launches.
- Basic quality presets and Advanced video/audio formats from yt-dlp metadata.
- Playlist detection and download queue with progress, cancellation, retry, per-item removal, and completion cleanup.
- Clipboard paste and remembered download folder.
- Startup checks and manual checks for yt-dlp, Deno, FFmpeg, and app releases.
- Optional automatic updates for yt-dlp, Deno, FFmpeg, and Mare YT Downloader itself.
- SHA-256 verification against GitHub's release metadata before each downloaded update is installed.
- Updates wait until analysis and the download queue are idle.
- Diagnostics for yt-dlp, JavaScript runtimes, FFmpeg, and FFprobe.
- Optional custom paths for Deno and FFmpeg; a selected custom tool is left under your control.
- Custom icon in the app window, taskbar, and system tray.

## Updates and tools

Open **Settings → Software updates**. **Check for updates on startup** controls release checks. The two automatic-update options control whether available updates are installed without a manual click. **Check / update now** checks and installs available updates immediately.

Update checks and automatic installation for the tools and the app are enabled by default. You can switch them off in Settings.

If you try to analyze, queue, or retry a download while updates are running, a message identifies the tool being checked or updated. Try the action again after the update finishes.

The app downloads yt-dlp from its official Stable or Nightly release, Deno from the official Deno GitHub releases, and FFmpeg from the builds maintained for yt-dlp. The tool executables and update manifests stay in your Windows profile, separate from the portable app folder. If a custom Deno or FFmpeg path is selected, that tool is used and the app does not replace it.

Mare YT Downloader checks its own GitHub Releases page. When automatic app updates are enabled, it downloads and verifies the portable release, closes, replaces the app and updater executables, then restarts. Keep the app folder writable. If Windows blocks replacement, extract the new portable ZIP to a writable folder and start it there. Downloads and updates do not run at the same time.

Deno is used by yt-dlp to solve YouTube's JavaScript challenges. FFmpeg and FFprobe are used to merge separate video/audio streams and convert audio such as MP3. See yt-dlp's [EJS setup guide](https://github.com/yt-dlp/yt-dlp/wiki/EJS) and [dependency notes](https://github.com/yt-dlp/yt-dlp#dependencies) for upstream details.

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for runtime download sources and license notes.

## Build and tests

Run `build.ps1` in PowerShell to build the app and its update helper with the .NET Framework C# compiler. Run `Test.ps1` to compile and run the checks. They cover format parsing, playlists, languages, version comparison, GitHub release metadata, SHA-256, tool archive validation, and Windows argument quoting. The tests do not download media or contact GitHub.

See [README.sr.md](README.sr.md) or [README.hu.md](README.hu.md) for full Serbian and Hungarian instructions.
