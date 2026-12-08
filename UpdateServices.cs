using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace MareYTDownloader
{
    internal static class UpdateServices
    {
        private const string UserAgent = "Mare-YT-Downloader/0.5.1";

        public static ReleaseAssetInfo GetLatestAsset(string apiUrl, string assetName)
        {
            return Core.ParseGitHubReleaseAsset(GetReleaseJson(apiUrl), assetName);
        }

        public static ReleaseAssetInfo GetLatestPortableRelease(string apiUrl, string assetPrefix, string assetSuffix)
        {
            string json = GetReleaseJson(apiUrl);
            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var release = serializer.DeserializeObject(json) as System.Collections.Generic.Dictionary<string, object>;
            object tagValue;
            string tag = release != null && release.TryGetValue("tag_name", out tagValue) ? Convert.ToString(tagValue) : String.Empty;
            if (String.IsNullOrWhiteSpace(tag) || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || tag.Contains("/") || tag.Contains("\\"))
                throw new InvalidOperationException("GitHub returned an invalid application version tag.");
            return Core.ParseGitHubReleaseAsset(json, assetPrefix + tag + assetSuffix);
        }

        private static string GetReleaseJson(string apiUrl)
        {
            var request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "GET";
            request.UserAgent = UserAgent;
            request.Accept = "application/vnd.github+json";
            request.Timeout = 45000;
            request.ReadWriteTimeout = 45000;
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                return reader.ReadToEnd();
        }

        public static void DownloadAndVerify(ReleaseAssetInfo asset, string destination, Action<int> progress)
        {
            if (asset == null) throw new ArgumentNullException("asset");
            if (String.IsNullOrWhiteSpace(asset.AssetUrl) || !asset.AssetUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("GitHub returned an invalid HTTPS download link for " + asset.AssetName + ".");
            string partial = destination + ".partial";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(destination));
                TryDelete(partial);
                var request = (HttpWebRequest)WebRequest.Create(asset.AssetUrl);
                request.Method = "GET";
                request.UserAgent = UserAgent;
                request.Timeout = 45000;
                request.ReadWriteTimeout = 120000;
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var source = response.GetResponseStream())
                using (var target = new FileStream(partial, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[256 * 1024];
                    long total = 0;
                    long expected = response.ContentLength > 0 ? response.ContentLength : asset.Size;
                    int read;
                    int lastPercent = -1;
                    while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        target.Write(buffer, 0, read);
                        total += read;
                        if (progress != null && expected > 0)
                        {
                            int percent = (int)Math.Min(100, total * 100 / expected);
                            if (percent != lastPercent) { lastPercent = percent; progress(percent); }
                        }
                    }
                    target.Flush(true);
                    if (asset.Size > 0 && total != asset.Size)
                        throw new InvalidOperationException("The downloaded " + asset.AssetName + " has an unexpected size.");
                }
                string actual = ComputeSha256(partial);
                if (!String.Equals(actual, asset.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("SHA-256 verification failed for " + asset.AssetName + ". The file was discarded.");
                TryDelete(destination);
                File.Move(partial, destination);
                if (progress != null) progress(100);
            }
            catch
            {
                TryDelete(partial);
                throw;
            }
        }

        public static void InstallDenoArchive(string archivePath, string toolsFolder)
        {
            Directory.CreateDirectory(toolsFolder);
            string staged = Path.Combine(toolsFolder, "deno.exe.new");
            TryDelete(staged);
            try
            {
                using (var file = File.OpenRead(archivePath))
                using (var archive = new ZipArchive(file, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry entry = null;
                    foreach (ZipArchiveEntry candidate in archive.Entries)
                    {
                        if (String.Equals(Path.GetFileName(candidate.FullName.Replace('/', Path.DirectorySeparatorChar)), "deno.exe", StringComparison.OrdinalIgnoreCase))
                        {
                            entry = candidate;
                            break;
                        }
                    }
                    if (entry == null || entry.Length < 1000000 || entry.Length > 300000000)
                        throw new InvalidOperationException("The Deno release archive did not contain a valid Windows executable.");
                    ExtractEntry(entry, staged);
                }
                EnsureWindowsExecutable(staged, "Deno");
                ReplaceFile(staged, Path.Combine(toolsFolder, "deno.exe"));
            }
            finally { TryDelete(staged); }
        }

        public static void InstallYtDlpBinary(string stagedPath, string toolsFolder)
        {
            EnsureWindowsExecutable(stagedPath, "yt-dlp");
            ReplaceFile(stagedPath, Path.Combine(toolsFolder, "yt-dlp.exe"));
        }

        public static void InstallFfmpegArchive(string archivePath, string toolsFolder)
        {
            Directory.CreateDirectory(toolsFolder);
            string stagedFfmpeg = Path.Combine(toolsFolder, "ffmpeg.exe.new");
            string stagedProbe = Path.Combine(toolsFolder, "ffprobe.exe.new");
            TryDelete(stagedFfmpeg);
            TryDelete(stagedProbe);
            try
            {
                using (var file = File.OpenRead(archivePath))
                using (var archive = new ZipArchive(file, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry ffmpeg = null;
                    ZipArchiveEntry ffprobe = null;
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string normalized = entry.FullName.Replace('\\', '/');
                        if (!normalized.EndsWith("/bin/ffmpeg.exe", StringComparison.OrdinalIgnoreCase) &&
                            !String.Equals(normalized, "bin/ffmpeg.exe", StringComparison.OrdinalIgnoreCase)) continue;
                        ffmpeg = entry;
                        break;
                    }
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string normalized = entry.FullName.Replace('\\', '/');
                        if (!normalized.EndsWith("/bin/ffprobe.exe", StringComparison.OrdinalIgnoreCase) &&
                            !String.Equals(normalized, "bin/ffprobe.exe", StringComparison.OrdinalIgnoreCase)) continue;
                        ffprobe = entry;
                        break;
                    }
                    if (ffmpeg == null || ffprobe == null || ffmpeg.Length < 1000000 || ffprobe.Length < 1000000 ||
                        ffmpeg.Length > 300000000 || ffprobe.Length > 300000000)
                        throw new InvalidOperationException("The FFmpeg release archive did not contain valid ffmpeg.exe and ffprobe.exe files.");
                    ExtractEntry(ffmpeg, stagedFfmpeg);
                    ExtractEntry(ffprobe, stagedProbe);
                }
                EnsureWindowsExecutable(stagedFfmpeg, "FFmpeg");
                EnsureWindowsExecutable(stagedProbe, "FFprobe");
                ReplacePair(stagedFfmpeg, Path.Combine(toolsFolder, "ffmpeg.exe"), stagedProbe, Path.Combine(toolsFolder, "ffprobe.exe"));
            }
            finally
            {
                TryDelete(stagedFfmpeg);
                TryDelete(stagedProbe);
            }
        }

        public static void SaveManifest(string path, string denoTag, string denoDigest, string ffmpegTag, string ffmpegDigest)
        {
            string contents = "{\"denoTag\":\"" + JsonEscape(denoTag) + "\",\"denoDigest\":\"" + JsonEscape(denoDigest) +
                "\",\"ffmpegTag\":\"" + JsonEscape(ffmpegTag) + "\",\"ffmpegDigest\":\"" + JsonEscape(ffmpegDigest) + "\"}";
            string temp = path + ".new";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temp, contents, new UTF8Encoding(false));
            ReplaceFile(temp, path);
        }

        public static void SaveAssetManifest(string path, ReleaseAssetInfo asset)
        {
            var values = new System.Collections.Generic.Dictionary<string, object>
            {
                { "tag", asset.Tag }, { "assetName", asset.AssetName }, { "digest", asset.Sha256 }, { "publishedAt", asset.PublishedAt }
            };
            string temp = path + ".new";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temp, new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(values), new UTF8Encoding(false));
            ReplaceFile(temp, path);
        }

        public static string ReadManifestDigest(string path, string propertyName)
        {
            try
            {
                if (!File.Exists(path)) return String.Empty;
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                var root = serializer.DeserializeObject(File.ReadAllText(path, Encoding.UTF8)) as System.Collections.Generic.Dictionary<string, object>;
                object value;
                return root != null && root.TryGetValue(propertyName, out value) ? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) : String.Empty;
            }
            catch { return String.Empty; }
        }

        public static string ComputeSha256(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                var text = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash) text.Append(value.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
                return text.ToString();
            }
        }

        private static void ExtractEntry(ZipArchiveEntry entry, string path)
        {
            using (var source = entry.Open())
            using (var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                source.CopyTo(target);
        }

        private static void EnsureWindowsExecutable(string path, string name)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length < 1000000) throw new InvalidOperationException("The downloaded " + name + " executable is unexpectedly small.");
            using (var stream = File.OpenRead(path))
                if (stream.ReadByte() != 'M' || stream.ReadByte() != 'Z') throw new InvalidOperationException("The downloaded " + name + " file is not a Windows executable.");
        }

        private static void ReplaceFile(string staged, string destination)
        {
            string backup = destination + ".previous";
            TryDelete(backup);
            bool hadOriginal = File.Exists(destination);
            if (hadOriginal) File.Move(destination, backup);
            try
            {
                File.Move(staged, destination);
                TryDelete(backup);
            }
            catch
            {
                TryDelete(destination);
                if (hadOriginal && File.Exists(backup)) File.Move(backup, destination);
                throw;
            }
        }

        private static void ReplacePair(string stagedA, string destinationA, string stagedB, string destinationB)
        {
            string backupA = destinationA + ".previous";
            string backupB = destinationB + ".previous";
            TryDelete(backupA);
            TryDelete(backupB);
            bool hadA = File.Exists(destinationA);
            bool hadB = File.Exists(destinationB);
            bool installedA = false;
            bool installedB = false;
            try
            {
                if (hadA) File.Move(destinationA, backupA);
                if (hadB) File.Move(destinationB, backupB);
                File.Move(stagedA, destinationA);
                installedA = true;
                File.Move(stagedB, destinationB);
                installedB = true;
                TryDelete(backupA);
                TryDelete(backupB);
            }
            catch
            {
                if (installedA) TryDelete(destinationA);
                if (installedB) TryDelete(destinationB);
                if (hadA && File.Exists(backupA)) File.Move(backupA, destinationA);
                if (hadB && File.Exists(backupB)) File.Move(backupB, destinationB);
                throw;
            }
        }

        private static string JsonEscape(string value)
        {
            return (value ?? String.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch { }
        }
    }
}

