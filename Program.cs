using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace MareYTDownloader
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                string logFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MareYTDownloader");
                try
                {
                    Directory.CreateDirectory(logFolder);
                    File.AppendAllText(Path.Combine(logFolder, "startup-errors.log"), DateTime.Now.ToString("u") + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                }
                catch { }
                MessageBox.Show("Mare YT Downloader could not start.\r\n\r\n" + ex.Message, "Startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
