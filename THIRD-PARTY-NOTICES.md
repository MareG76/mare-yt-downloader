# Third-party software notices

The Mare YT Downloader portable ZIP does not include yt-dlp, Deno, FFmpeg, or FFprobe binaries. On first launch, the app downloads the selected Windows x64 release assets directly from the upstream GitHub projects and verifies each asset against the SHA-256 digest in GitHub's release metadata before installing it in the current Windows user's profile.

- **yt-dlp** — downloaded from the official [yt-dlp releases](https://github.com/yt-dlp/yt-dlp/releases) or [yt-dlp nightly releases](https://github.com/yt-dlp/yt-dlp-nightly-builds/releases). The project is released into the public domain under the [Unlicense](https://github.com/yt-dlp/yt-dlp/blob/master/LICENSE).
- **Deno** — downloaded from the official [Deno releases](https://github.com/denoland/deno/releases). Deno is distributed under the [MIT License](https://github.com/denoland/deno/blob/main/LICENSE.md).
- **FFmpeg and FFprobe** — downloaded from the [static builds maintained for yt-dlp](https://github.com/yt-dlp/FFmpeg-Builds). This app selects the Windows x64 GPL build. FFmpeg is LGPL 2.1-or-later by default; when GPL components are enabled, the GPL applies to the FFmpeg build. See the [FFmpeg legal information](https://www.ffmpeg.org/legal.html) and the build project's [source and license](https://github.com/yt-dlp/FFmpeg-Builds).

The app launches these tools as separate programs. The tools are stored under `%LOCALAPPDATA%\MareYTDownloader\tools`, outside the portable application folder. Their licenses and source remain with their respective upstream projects; this app does not claim ownership of them.
