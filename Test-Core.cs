using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Linq;
using MareYTDownloader;

internal static class CoreTests
{
    private static int assertions;

    private static void Assert(bool condition, string name)
    {
        assertions++;
        if (!condition) throw new Exception("FAILED: " + name);
        Console.WriteLine("PASS: " + name);
    }

    private static void Main()
    {
        Assert(Core.FormatBytes(1024) == "1.0 KB", "human readable file sizes");
        Assert(Core.FormatBytes(null) == "size unknown", "unknown sizes");

        string json = "{\"title\":\"Sample\",\"formats\":[" +
            "{\"format_id\":\"137\",\"ext\":\"mp4\",\"height\":1080,\"fps\":30,\"vcodec\":\"avc1.640028\",\"acodec\":\"none\",\"filesize\":1048576}," +
            "{\"format_id\":\"140\",\"ext\":\"m4a\",\"vcodec\":\"none\",\"acodec\":\"mp4a.40.2\",\"abr\":128,\"filesize_approx\":512000}," +
            "{\"format_id\":\"18\",\"ext\":\"mp4\",\"height\":360,\"vcodec\":\"avc1\",\"acodec\":\"mp4a\"}]}";
        var video = Core.ParseFormats(json, false);
        var audio = Core.ParseFormats(json, true);
        Assert(video.Count == 2, "video and combined formats parsed");
        Assert(video[0].Selector == "137+bestaudio/best", "video-only format receives audio selector");
        Assert(video[0].Label.Contains("1080p") && video[0].Label.Contains("H.264") && video[0].Label.Contains("1.0 MB"), "format label includes height, codec, and size");
        Assert(audio.Count == 1 && audio[0].Selector == "140", "audio-only formats parsed");
        Assert(Core.BasicChoices(false).Count >= 5, "basic video quality presets");
        Assert(Core.BasicChoices(true).Any(x => x.ConvertToMp3), "MP3 conversion preset");
        Assert(Localizer.Normalize("hu") == "hu" && Localizer.Normalize("xx") == "en", "language codes normalize to supported choices");
        Assert(Localizer.Translate("Settings", "sr") == "Podešavanja", "Serbian UI text is available");
        Assert(Localizer.Translate("Settings", "hu") == "Beállítások", "Hungarian UI text is available");
        Assert(Localizer.Translate("Software updates", "sr") == "Ažuriranje softvera", "Serbian update controls are translated");
        Assert(Localizer.Translate("Automatically update Mare YT Downloader from GitHub", "hu").Contains("GitHubról"), "Hungarian app update control is translated");
        Assert(Localizer.Translate("Deno is up to date (v2.9.8).", "sr").StartsWith("Deno je ažuriran"), "Serbian Deno update status is translated");
        Assert(Localizer.Translate("FFmpeg is up to date (latest).", "hu").StartsWith("Az FFmpeg naprakész"), "Hungarian FFmpeg update status is translated");
        Assert(Localizer.Translate("Update could not be installed", "sr") == "Ažuriranje nije moglo da se instalira", "Serbian updater error is translated");
        Assert(Core.BasicChoices(false, "sr")[0].Label == "Najbolji dostupni kvalitet", "Serbian format presets are translated");
        Assert(Core.BasicChoices(false, "hu")[0].Label == "Legjobb elérhető minőség", "Hungarian format presets are translated");

        string playlist = "{\"title\":\"Playlist A\",\"entries\":[{\"id\":\"one\"},{\"id\":\"two\"}]}";
        Assert(Core.IsPlaylist(playlist), "playlist detection");
        Assert(Core.PlaylistSummary(playlist).Contains("2 items"), "playlist count");
        Assert(Core.PlaylistSummary(playlist, "sr").Contains("2 stavki"), "Serbian playlist summary is translated");
        Assert(!Core.IsPlaylist(json), "single video detection");
        Assert(Core.MediaTitle(json) == "Sample", "media title parsing");

        Assert(Core.IsNewerVersion("2026.10.21", "2026.10.26"), "stable version comparison");
        Assert(Core.IsNewerVersion("2026.12.06.1200", "2026.12.06.1300"), "nightly version comparison");
        Assert(!Core.IsNewerVersion("2026.10.26", "2026.10.26"), "equal versions are current");
        Assert(!Core.ShouldInstallAppUpdate(false, true, false), "startup app updates respect the separate app auto-update setting");
        Assert(Core.ShouldInstallAppUpdate(false, true, true) && Core.ShouldInstallAppUpdate(true, false, false), "automatic and manual app updates are independently enabled");
        Assert(Core.ChannelRepository("nightly") == "yt-dlp/yt-dlp-nightly-builds", "nightly release source");

        string digest = new string('a', 64);
        string releaseJson = "{\"tag_name\":\"v2.9.8\",\"published_at\":\"2026-10-21T15:28:53Z\",\"assets\":[" +
            "{\"name\":\"deno-x86_64-pc-windows-msvc.zip\",\"browser_download_url\":\"https://example.test/deno.zip\",\"digest\":\"sha256:" + digest + "\",\"size\":42}]}";
        ReleaseAssetInfo assetInfo = Core.ParseGitHubReleaseAsset(releaseJson, "deno-x86_64-pc-windows-msvc.zip");
        Assert(assetInfo.Tag == "v2.9.8" && assetInfo.AssetUrl == "https://example.test/deno.zip", "release asset metadata parsed");
        Assert(assetInfo.Sha256 == digest && assetInfo.Size == 42, "release asset SHA-256 and size parsed");
        bool digestRejected = false;
        try { Core.ParseGitHubReleaseAsset("{\"tag_name\":\"v1\",\"assets\":[{\"name\":\"tool.zip\",\"browser_download_url\":\"https://example.test/tool.zip\"}]}", "tool.zip"); }
        catch (InvalidOperationException) { digestRejected = true; }
        Assert(digestRejected, "release asset without digest is rejected");

        string tempRoot = Path.Combine(Path.GetTempPath(), "MareYTDownloader-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);
        try
        {
            string hashFile = Path.Combine(tempRoot, "abc.txt");
            File.WriteAllText(hashFile, "abc", Encoding.ASCII);
            Assert(UpdateServices.ComputeSha256(hashFile) == "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", "SHA-256 helper returns the expected digest");

            string tools = Path.Combine(tempRoot, "tools");
            string denoArchive = Path.Combine(tempRoot, "deno.zip");
            CreateFakeToolArchive(denoArchive, new[] { "deno.exe" });
            UpdateServices.InstallDenoArchive(denoArchive, tools);
            Assert(new FileInfo(Path.Combine(tools, "deno.exe")).Length >= 1000000, "Deno archive installs only the expected Windows executable");

            string ffmpegArchive = Path.Combine(tempRoot, "ffmpeg.zip");
            CreateFakeToolArchive(ffmpegArchive, new[] { "release/bin/ffmpeg.exe", "release/bin/ffprobe.exe" });
            UpdateServices.InstallFfmpegArchive(ffmpegArchive, tools);
            long originalFfmpegLength = new FileInfo(Path.Combine(tools, "ffmpeg.exe")).Length;
            Assert(File.Exists(Path.Combine(tools, "ffmpeg.exe")) && File.Exists(Path.Combine(tools, "ffprobe.exe")), "FFmpeg archive installs the executable pair");

            string incompleteArchive = Path.Combine(tempRoot, "ffmpeg-incomplete.zip");
            CreateFakeToolArchive(incompleteArchive, new[] { "release/bin/ffmpeg.exe" });
            bool incompleteRejected = false;
            try { UpdateServices.InstallFfmpegArchive(incompleteArchive, tools); }
            catch (InvalidOperationException) { incompleteRejected = true; }
            Assert(incompleteRejected && new FileInfo(Path.Combine(tools, "ffmpeg.exe")).Length == originalFfmpegLength,
                "incomplete FFmpeg archives are rejected without replacing installed tools");

            bool insecureUrlRejected = false;
            try { UpdateServices.DownloadAndVerify(new ReleaseAssetInfo { AssetName = "unsafe.zip", AssetUrl = "http://example.test/unsafe.zip", Sha256 = digest }, Path.Combine(tempRoot, "unsafe.zip"), null); }
            catch (InvalidOperationException) { insecureUrlRejected = true; }
            Assert(insecureUrlRejected, "tool downloads require HTTPS before any network request");
        }
        finally
        {
            try { Directory.Delete(tempRoot, true); } catch { }
        }

        string quoted = Core.QuoteArgument("C:\\Users\\Mare\\Videos\\folder name\\");
        Assert(quoted.StartsWith("\"") && quoted.EndsWith("\\\\\""), "Windows argument quoting preserves trailing slash");
        string command = Core.BuildArguments(new[] { "-o", "C:\\Videos\\my folder\\%(title)s.%(ext)s", "https://example.test/watch?v=1" });
        Assert(command.Contains("\"C:\\Videos\\my folder\\%(title)s.%(ext)s\""), "argument list protects paths with spaces");

        Console.WriteLine("Passed " + assertions + " assertions.");
    }

    private static void CreateFakeToolArchive(string archivePath, string[] entries)
    {
        if (File.Exists(archivePath)) File.Delete(archivePath);
        using (var file = File.Create(archivePath))
        using (var archive = new ZipArchive(file, ZipArchiveMode.Create))
        {
            foreach (string name in entries)
            {
                ZipArchiveEntry entry = archive.CreateEntry(name, CompressionLevel.Optimal);
                using (var stream = entry.Open())
                {
                    byte[] fakeExe = new byte[1000100];
                    fakeExe[0] = 0x4D;
                    fakeExe[1] = 0x5A;
                    stream.Write(fakeExe, 0, fakeExe.Length);
                }
            }
        }
    }
}

