using System;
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
        Assert(Core.ChannelRepository("nightly") == "yt-dlp/yt-dlp-nightly-builds", "nightly release source");

        string quoted = Core.QuoteArgument("C:\\Users\\Mare\\Videos\\folder name\\");
        Assert(quoted.StartsWith("\"") && quoted.EndsWith("\\\\\""), "Windows argument quoting preserves trailing slash");
        string command = Core.BuildArguments(new[] { "-o", "C:\\Videos\\my folder\\%(title)s.%(ext)s", "https://example.test/watch?v=1" });
        Assert(command.Contains("\"C:\\Videos\\my folder\\%(title)s.%(ext)s\""), "argument list protects paths with spaces");

        Console.WriteLine("Passed " + assertions + " assertions.");
    }
}
