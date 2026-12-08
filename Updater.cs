using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace MareYTDownloader
{
    internal static class UpdaterProgram
    {
        [STAThread]
        private static int Main(string[] args)
        {
            string appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MareYTDownloader");
            string language = "en";
            try
            {
                if (args == null || args.Length != 5) throw new InvalidOperationException("The update helper received incomplete instructions.");
                language = Localizer.Normalize(args[4]);
                int processId;
                if (!Int32.TryParse(args[0], out processId)) throw new InvalidOperationException("The application process ID is invalid.");
                string archivePath = Path.GetFullPath(args[1]);
                string appFolder = Path.GetFullPath(args[2]).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string appPath = Path.GetFullPath(args[3]);
                if (!String.Equals(Path.GetDirectoryName(appPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), appFolder, StringComparison.OrdinalIgnoreCase) ||
                    !String.Equals(Path.GetFileName(appPath), "MareYTDownloader.exe", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The update target folder did not match the application location.");
                WaitForApplication(processId, appPath);

                string staging = Path.Combine(Path.GetTempPath(), "MareYTDownloader-update-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(staging);
                try
                {
                    ExtractApplicationFiles(archivePath, staging);
                    string newApp = Path.Combine(staging, "MareYTDownloader.exe");
                    string newUpdater = Path.Combine(staging, "MareYTDownloader.Updater.exe");
                    string oldUpdater = Path.Combine(appFolder, "MareYTDownloader.Updater.exe");
                    EnsureExecutable(newApp, "Mare YT Downloader");
                    EnsureExecutable(newUpdater, "Mare YT Downloader updater");
                    EnsureWritable(appFolder);

                    string backupFolder = Path.Combine(appData, "update-backups", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(backupFolder);
                    string backupApp = Path.Combine(backupFolder, "MareYTDownloader.exe");
                    string backupUpdater = Path.Combine(backupFolder, "MareYTDownloader.Updater.exe");
                    bool hadApp = File.Exists(appPath);
                    bool hadUpdater = File.Exists(oldUpdater);
                    bool backupAppReady = false;
                    bool backupUpdaterReady = false;
                    try
                    {
                        if (hadApp) { File.Copy(appPath, backupApp, true); backupAppReady = true; }
                        if (hadUpdater) { File.Copy(oldUpdater, backupUpdater, true); backupUpdaterReady = true; }
                        File.Copy(newApp, appPath, true);
                        File.Copy(newUpdater, oldUpdater, true);
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = appPath,
                            WorkingDirectory = appFolder,
                            UseShellExecute = true
                        });
                    }
                    catch
                    {
                        RestoreFile(appPath, backupApp, hadApp, backupAppReady);
                        RestoreFile(oldUpdater, backupUpdater, hadUpdater, backupUpdaterReady);
                        throw;
                    }
                }
                finally { TryDeleteDirectory(staging); }
                TryDeleteFile(archivePath);
                return 0;
            }
            catch (Exception ex)
            {
                try
                {
                    Directory.CreateDirectory(appData);
                    File.AppendAllText(Path.Combine(appData, "update-errors.log"), DateTime.Now.ToString("u") + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                }
                catch { }
                MessageBox.Show(Localizer.Translate("Mare YT Downloader could not complete its update. Your previous app files were kept or restored.", language) +
                    "\r\n\r\n" + ex.Message + "\r\n\r\n" + Localizer.Translate("If the app folder is read-only, extract the portable ZIP to a folder you can write to and try again.", language),
                    Localizer.Translate("Update could not be installed", language), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        private static void WaitForApplication(int processId, string expectedPath)
        {
            Process process = null;
            try
            {
                process = Process.GetProcessById(processId);
            }
            catch (ArgumentException) { }
            if (process == null) return;
            using (process)
            {
                if (process.HasExited) return;
                string actualPath;
                try { actualPath = process.MainModule == null ? String.Empty : process.MainModule.FileName; }
                catch (Exception ex)
                {
                    if (process.HasExited) return;
                    throw new InvalidOperationException("Could not verify the Mare YT Downloader process before applying the update.", ex);
                }
                if (String.IsNullOrWhiteSpace(actualPath) || !String.Equals(Path.GetFullPath(actualPath), Path.GetFullPath(expectedPath), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The process ID no longer belongs to Mare YT Downloader. The update was stopped for safety.");
                if (!process.WaitForExit(120000)) throw new TimeoutException("The application did not close in time. Close it and try the update again.");
            }
        }

        private static void RestoreFile(string target, string backup, bool hadOriginal, bool backupReady)
        {
            if (hadOriginal)
            {
                if (backupReady && File.Exists(backup)) File.Copy(backup, target, true);
            }
            else TryDeleteFile(target);
        }

        private static void ExtractApplicationFiles(string zipPath, string staging)
        {
            if (!File.Exists(zipPath)) throw new FileNotFoundException("The downloaded application update was not found.", zipPath);
            using (var file = File.OpenRead(zipPath))
            using (var archive = new ZipArchive(file, ZipArchiveMode.Read))
            {
                int found = 0;
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string normalized = entry.FullName.Replace('\\', '/');
                    if (normalized.EndsWith("/", StringComparison.Ordinal)) continue;
                    string name = Path.GetFileName(normalized);
                    if (!String.Equals(name, "MareYTDownloader.exe", StringComparison.OrdinalIgnoreCase) &&
                        !String.Equals(name, "MareYTDownloader.Updater.exe", StringComparison.OrdinalIgnoreCase)) continue;
                    if (entry.Length < 50000 || entry.Length > 100000000) throw new InvalidOperationException("An application file in the update archive has an unexpected size.");
                    string destination = Path.Combine(staging, name);
                    if (File.Exists(destination)) throw new InvalidOperationException("The update archive contains duplicate application files.");
                    using (var source = entry.Open())
                    using (var target = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        source.CopyTo(target);
                    found++;
                }
                if (found != 2) throw new InvalidOperationException("The update archive must contain both the app and its update helper.");
            }
        }

        private static void EnsureExecutable(string path, string description)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length < 50000) throw new InvalidOperationException("The new " + description + " executable is missing or unexpectedly small.");
            using (var stream = File.OpenRead(path))
                if (stream.ReadByte() != 'M' || stream.ReadByte() != 'Z') throw new InvalidOperationException("The new " + description + " file is not a Windows executable.");
        }

        private static void EnsureWritable(string directory)
        {
            string probe = Path.Combine(directory, ".mare-update-check-" + Guid.NewGuid().ToString("N"));
            try { using (File.Create(probe)) { } }
            finally { TryDeleteFile(probe); }
        }

        private static void TryDeleteFile(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch { }
        }

        private static void TryDeleteDirectory(string path)
        {
            try { if (Directory.Exists(path)) Directory.Delete(path, true); }
            catch { }
        }
    }
}
