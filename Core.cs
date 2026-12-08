using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace MareYTDownloader
{
    public sealed class FormatChoice
    {
        public string Label { get; set; }
        public string Selector { get; set; }
        public bool IsAudio { get; set; }
        public bool ConvertToMp3 { get; set; }
        public bool IsPreset { get; set; }

        public override string ToString()
        {
            return Label ?? String.Empty;
        }
    }

    public sealed class MediaFormat
    {
        public string Id { get; set; }
        public string Ext { get; set; }
        public string VideoCodec { get; set; }
        public string AudioCodec { get; set; }
        public int Height { get; set; }
        public double Fps { get; set; }
        public double Bitrate { get; set; }
        public long? Size { get; set; }
        public bool IsAudioOnly { get { return VideoCodec == "none" && AudioCodec != "none"; } }
        public bool IsVideo { get { return VideoCodec != "none"; } }
    }

    public sealed class ReleaseAssetInfo
    {
        public string Tag { get; set; }
        public string PublishedAt { get; set; }
        public string AssetName { get; set; }
        public string AssetUrl { get; set; }
        public string Sha256 { get; set; }
        public long Size { get; set; }
    }

    public static class Core
    {
        public static ReleaseAssetInfo ParseGitHubReleaseAsset(string json, string assetName)
        {
            if (String.IsNullOrWhiteSpace(json)) throw new InvalidOperationException("GitHub returned an empty release response.");
            if (String.IsNullOrWhiteSpace(assetName)) throw new ArgumentException("An asset name is required.", "assetName");
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var release = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (release == null) throw new InvalidOperationException("GitHub returned a release response in an unexpected format.");
            string tag = release.ContainsKey("tag_name") ? Convert.ToString(release["tag_name"], CultureInfo.InvariantCulture) : String.Empty;
            string publishedAt = release.ContainsKey("published_at") ? Convert.ToString(release["published_at"], CultureInfo.InvariantCulture) : String.Empty;
            var assets = release.ContainsKey("assets") ? release["assets"] as object[] : null;
            if (assets == null) throw new InvalidOperationException("The GitHub release does not contain an asset list.");
            foreach (object rawAsset in assets)
            {
                var asset = rawAsset as Dictionary<string, object>;
                if (asset == null) continue;
                string name = asset.ContainsKey("name") ? Convert.ToString(asset["name"], CultureInfo.InvariantCulture) : String.Empty;
                if (!String.Equals(name, assetName, StringComparison.OrdinalIgnoreCase)) continue;
                string url = asset.ContainsKey("browser_download_url") ? Convert.ToString(asset["browser_download_url"], CultureInfo.InvariantCulture) : String.Empty;
                string digest = asset.ContainsKey("digest") ? Convert.ToString(asset["digest"], CultureInfo.InvariantCulture) : String.Empty;
                string sha = digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) ? digest.Substring(7) : String.Empty;
                long size = 0;
                if (asset.ContainsKey("size")) Int64.TryParse(Convert.ToString(asset["size"], CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out size);
                if (String.IsNullOrWhiteSpace(tag) || String.IsNullOrWhiteSpace(url)) throw new InvalidOperationException("GitHub returned incomplete release information for " + assetName + ".");
                if (sha.Length != 64 || !Regex.IsMatch(sha, "^[0-9a-fA-F]{64}$")) throw new InvalidOperationException("GitHub did not provide a valid SHA-256 digest for " + assetName + ". The file was not downloaded.");
                return new ReleaseAssetInfo { Tag = tag, PublishedAt = publishedAt, AssetName = name, AssetUrl = url, Sha256 = sha.ToLowerInvariant(), Size = size };
            }
            throw new InvalidOperationException("The GitHub release " + tag + " does not contain the expected file: " + assetName + ".");
        }

        public static List<FormatChoice> BasicChoices(bool audio)
        {
            return BasicChoices(audio, "en");
        }

        public static List<FormatChoice> BasicChoices(bool audio, string language)
        {
            Func<string, string> t = value => Localizer.Translate(value, language);
            if (audio)
            {
                return new List<FormatChoice>
                {
                    new FormatChoice { Label = t("Best available audio"), Selector = "bestaudio/best", IsAudio = true, IsPreset = true },
                    new FormatChoice { Label = t("MP3 • best quality (FFmpeg required)"), Selector = "bestaudio/best", IsAudio = true, ConvertToMp3 = true, IsPreset = true }
                };
            }

            return new List<FormatChoice>
            {
                new FormatChoice { Label = t("Best available quality"), Selector = "bv*+ba/b", IsPreset = true },
                new FormatChoice { Label = t("Up to 2160p (4K)"), Selector = "bv*[height<=2160]+ba/b[height<=2160]", IsPreset = true },
                new FormatChoice { Label = t("Up to 1440p"), Selector = "bv*[height<=1440]+ba/b[height<=1440]", IsPreset = true },
                new FormatChoice { Label = t("Up to 1080p"), Selector = "bv*[height<=1080]+ba/b[height<=1080]", IsPreset = true },
                new FormatChoice { Label = t("Up to 720p"), Selector = "bv*[height<=720]+ba/b[height<=720]", IsPreset = true },
                new FormatChoice { Label = t("Up to 480p"), Selector = "bv*[height<=480]+ba/b[height<=480]", IsPreset = true }
            };
        }

        public static List<FormatChoice> ParseFormats(string json, bool audio)
        {
            return ParseFormats(json, audio, "en");
        }

        public static List<FormatChoice> ParseFormats(string json, bool audio, string language)
        {
            Func<string, string> t = value => Localizer.Translate(value, language);
            var result = new List<FormatChoice>();
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var root = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null) return result;
            object rawFormats;
            if (!root.TryGetValue("formats", out rawFormats)) return result;
            Array formats = rawFormats as Array;
            if (formats == null) return result;

            var parsed = new List<MediaFormat>();
            foreach (var item in formats)
            {
                var map = item as Dictionary<string, object>;
                if (map == null) continue;
                var f = new MediaFormat
                {
                    Id = StringValue(map, "format_id"),
                    Ext = StringValue(map, "ext"),
                    VideoCodec = StringValue(map, "vcodec"),
                    AudioCodec = StringValue(map, "acodec"),
                    Height = IntValue(map, "height"),
                    Fps = DoubleValue(map, "fps"),
                    Bitrate = DoubleValue(map, "abr"),
                    Size = LongNullableValue(map, "filesize")
                };
                if (!f.Size.HasValue) f.Size = LongNullableValue(map, "filesize_approx");
                if (f.Bitrate <= 0) f.Bitrate = DoubleValue(map, "tbr");
                if (String.IsNullOrWhiteSpace(f.Id)) continue;
                if (audio ? f.IsAudioOnly : f.IsVideo) parsed.Add(f);
            }

            var ordered = audio
                ? parsed.OrderByDescending(f => f.Bitrate).ThenByDescending(f => f.Size ?? 0)
                : parsed.OrderByDescending(f => f.Height).ThenByDescending(f => f.Fps).ThenByDescending(f => f.Bitrate);

            foreach (var f in ordered.Take(150))
            {
                string label;
                if (audio)
                {
                    label = (f.Ext ?? "audio").ToUpperInvariant() + " • " +
                        (f.Bitrate > 0 ? Math.Round(f.Bitrate).ToString(CultureInfo.InvariantCulture) + " kbps" : t("Audio")) +
                        " • " + f.Id + SizeLabel(f.Size, language);
                    result.Add(new FormatChoice { Label = label, Selector = f.Id, IsAudio = true });
                }
                else
                {
                    var video = f.Height > 0 ? f.Height.ToString(CultureInfo.InvariantCulture) + "p" : t("Video");
                    var codec = f.VideoCodec == "none" ? "" : f.VideoCodec;
                    label = video + " • " + (f.Ext ?? t("format")).ToUpperInvariant();
                    if (!String.IsNullOrWhiteSpace(codec)) label += " • " + ShortCodec(codec);
                    if (f.Fps > 0) label += " • " + f.Fps.ToString("0.#", CultureInfo.InvariantCulture) + " fps";
                    label += " • " + f.Id + SizeLabel(f.Size, language);
                    string selector = f.AudioCodec == "none" ? f.Id + "+bestaudio/best" : f.Id;
                    result.Add(new FormatChoice { Label = label, Selector = selector, IsAudio = false });
                }
            }
            return result;
        }

        public static string PlaylistSummary(string json)
        {
            return PlaylistSummary(json, "en");
        }

        public static string PlaylistSummary(string json, string language)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var root = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null) return String.Empty;
            object entriesRaw;
            if (!root.TryGetValue("entries", out entriesRaw) || entriesRaw == null) return String.Empty;
            Array entries = entriesRaw as Array;
            string title = StringValue(root, "title");
            int count = entries == null ? 0 : entries.Length;
            return Localizer.Translate("Playlist", language) + " • " + (String.IsNullOrWhiteSpace(title) ? Localizer.Translate("Untitled playlist", language) : title) +
                (count > 0 ? " • " + count.ToString(CultureInfo.InvariantCulture) + " " + Localizer.Translate("items", language) : String.Empty);
        }

        public static string MediaTitle(string json)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var root = serializer.DeserializeObject(json) as Dictionary<string, object>;
            return root == null ? String.Empty : StringValue(root, "title");
        }

        public static bool IsPlaylist(string json)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var root = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null) return false;
            object entries;
            return root.TryGetValue("entries", out entries) && entries != null;
        }

        public static string FormatBytes(long? bytes)
        {
            return FormatBytes(bytes, "en");
        }

        public static string FormatBytes(long? bytes, string language)
        {
            if (!bytes.HasValue || bytes.Value < 0) return Localizer.Translate("size unknown", language);
            double value = bytes.Value;
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            int unit = 0;
            while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
            return value.ToString(unit == 0 ? "0" : "0.0", CultureInfo.InvariantCulture) + " " + units[unit];
        }

        public static string SizeLabel(long? bytes)
        {
            return bytes.HasValue && bytes.Value > 0 ? " • " + FormatBytes(bytes) : String.Empty;
        }

        public static string SizeLabel(long? bytes, string language)
        {
            return bytes.HasValue && bytes.Value > 0 ? " • " + FormatBytes(bytes, language) : String.Empty;
        }

        public static bool IsNewerVersion(string current, string latest)
        {
            if (String.IsNullOrWhiteSpace(latest)) return false;
            if (String.IsNullOrWhiteSpace(current)) return true;
            var left = Regex.Matches(current, @"\d+").Cast<Match>().Select(m => Int64.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
            var right = Regex.Matches(latest, @"\d+").Cast<Match>().Select(m => Int64.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
            int length = Math.Max(left.Length, right.Length);
            for (int i = 0; i < length; i++)
            {
                long a = i < left.Length ? left[i] : 0;
                long b = i < right.Length ? right[i] : 0;
                if (b > a) return true;
                if (b < a) return false;
            }
            return false;
        }

        public static bool ShouldInstallAppUpdate(bool manualCheck, bool startupCheck, bool automaticUpdatesEnabled)
        {
            return manualCheck || (startupCheck && automaticUpdatesEnabled);
        }

        public static string QuoteArgument(string value)
        {
            if (value == null) value = String.Empty;
            var b = new StringBuilder();
            b.Append('"');
            int slashes = 0;
            foreach (char c in value)
            {
                if (c == '\\') { slashes++; continue; }
                if (c == '"')
                {
                    b.Append('\\', slashes * 2 + 1);
                    b.Append('"');
                    slashes = 0;
                    continue;
                }
                b.Append('\\', slashes);
                slashes = 0;
                b.Append(c);
            }
            b.Append('\\', slashes * 2);
            b.Append('"');
            return b.ToString();
        }

        public static string BuildArguments(IEnumerable<string> values)
        {
            return String.Join(" ", values.Select(QuoteArgument).ToArray());
        }

        public static string ChannelRepository(string channel)
        {
            return String.Equals(channel, "nightly", StringComparison.OrdinalIgnoreCase)
                ? "yt-dlp/yt-dlp-nightly-builds"
                : "yt-dlp/yt-dlp";
        }

        private static string StringValue(Dictionary<string, object> map, string key)
        {
            object value;
            return map.TryGetValue(key, out value) && value != null ? Convert.ToString(value, CultureInfo.InvariantCulture) : String.Empty;
        }

        private static int IntValue(Dictionary<string, object> map, string key)
        {
            object value;
            int result;
            return map.TryGetValue(key, out value) && Int32.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out result) ? result : 0;
        }

        private static double DoubleValue(Dictionary<string, object> map, string key)
        {
            object value;
            double result;
            return map.TryGetValue(key, out value) && Double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out result) ? result : 0;
        }

        private static long? LongNullableValue(Dictionary<string, object> map, string key)
        {
            object value;
            long result;
            return map.TryGetValue(key, out value) && value != null && Int64.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out result) ? (long?)result : null;
        }

        private static string ShortCodec(string codec)
        {
            string value = codec.ToLowerInvariant();
            if (value.Contains("avc") || value.Contains("h264")) return "H.264";
            if (value.Contains("vp9")) return "VP9";
            if (value.Contains("av01") || value.Contains("av1")) return "AV1";
            if (value.Contains("hev") || value.Contains("h265")) return "HEVC";
            if (value.Contains("vp09")) return "VP9";
            return codec;
        }
    }
}
