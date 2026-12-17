using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace MareYTDownloader
{
    internal sealed class AppSettings
    {
        public string DownloadFolder { get; set; }
        public bool CheckOnStartup { get; set; }
        public bool AutoUpdate { get; set; }
        public bool AutoUpdateApp { get; set; }
        public string Channel { get; set; }
        public string FFmpegPath { get; set; }
        public string DenoPath { get; set; }
        public string Mode { get; set; }
        public string MediaType { get; set; }
        public string Language { get; set; }

        public AppSettings()
        {
            DownloadFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Mare YT Downloader");
            CheckOnStartup = true;
            AutoUpdate = true;
            AutoUpdateApp = true;
            Channel = "stable";
            FFmpegPath = String.Empty;
            DenoPath = String.Empty;
            Mode = "Basic";
            MediaType = "Video";
            Language = "en";
        }
    }

    internal sealed class QueueItem
    {
        public int Id;
        public string Url;
        public string Title;
        public string Status;
        public string Progress;
        public string Error;
        public string Folder;
        public string Selector;
        public string Mode;
        public string MediaType;
        public bool ConvertToMp3;
        public bool Playlist;
        public volatile bool CancelRequested;
        public volatile bool RemoveWhenFinished;
    }

    internal sealed class ProcessResult
    {
        public int ExitCode;
        public string Output;
        public string Error;
    }

    public sealed class MainForm : Form
    {
        private readonly Color background = Color.FromArgb(16, 20, 28);
        private readonly Color surface = Color.FromArgb(25, 31, 42);
        private readonly Color surfaceLight = Color.FromArgb(35, 43, 56);
        private readonly Color accent = Color.FromArgb(232, 65, 76);
        private readonly Color foreground = Color.FromArgb(236, 240, 246);
        private readonly Color muted = Color.FromArgb(156, 168, 185);
        private readonly string appData;
        private readonly string toolsFolder;
        private readonly string settingsFile;
        private readonly string ytDlpPath;
        private AppSettings settings;

        private TabControl tabs;
        private TextBox urlBox;
        private Button analyzeButton;
        private Button pasteButton;
        private Label mediaTitleLabel;
        private Label mediaInfoLabel;
        private ComboBox modeCombo;
        private ComboBox typeCombo;
        private ComboBox qualityCombo;
        private TextBox folderBox;
        private Button queueButton;
        private ProgressBar progressBar;
        private TextBox statusLabel;
        private RichTextBox logBox;
        private DataGridView queueGrid;
        private TextBox updateLabel;
        private TextBox ytdlpDiagnostic;
        private TextBox jsDiagnostic;
        private TextBox ffmpegDiagnostic;
        private CheckBox checkOnStartupBox;
        private CheckBox autoUpdateBox;
        private CheckBox autoUpdateAppBox;
        private ComboBox channelCombo;
        private ComboBox languageCombo;
        private TextBox ffmpegPathBox;
        private TextBox denoPathBox;
        private Button updateButton;
        private NotifyIcon trayIcon;
        private Icon appIcon;
        private ContextMenuStrip trayMenu;
        private System.Windows.Forms.Timer queueTimer;

        private readonly List<QueueItem> queue = new List<QueueItem>();
        private readonly object logLock = new object();
        private readonly Queue<string> recentLog = new Queue<string>();
        private volatile Process activeProcess;
        private QueueItem activeJob;
        private bool downloadActive;
        private bool updateActive;
        private volatile string updateTarget = String.Empty;
        private bool analysisActive;
        private bool closingFromTray;
        private bool loadingControls;
        private bool currentIsPlaylist;
        private string currentAnalyzedUrl = String.Empty;
        private string currentMetadataJson = String.Empty;
        private int nextJobId = 1;

        public MainForm()
        {
            appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MareYTDownloader");
            toolsFolder = Path.Combine(appData, "tools");
            settingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MareYTDownloader", "settings.json");
            ytDlpPath = Path.Combine(toolsFolder, "yt-dlp.exe");
            Directory.CreateDirectory(appData);
            Directory.CreateDirectory(toolsFolder);
            settings = LoadSettings();
            appIcon = LoadApplicationIcon();
            Icon = appIcon;
            BuildWindow();
            LoadSettingsIntoControls();
            RefreshQueue();
            RefreshDiagnostics();
            ConfigureTray();
            queueTimer = new System.Windows.Forms.Timer { Interval = 400 };
            queueTimer.Tick += delegate { UpdateQueueState(); };
            queueTimer.Start();
            Shown += delegate
            {
                if (settings.CheckOnStartup) CheckYtDlp(false, true);
                else if (!File.Exists(ytDlpPath)) SetStatus("yt-dlp will be installed when you check for updates or analyze a link.");
            };
        }

        private void BuildWindow()
        {
            Tag = "Mare YT Downloader • v0.5.2";
            Text = Tag.ToString();
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(940, 650);
            Size = new Size(1120, 800);
            BackColor = background;
            ForeColor = foreground;
            Font = new Font("Segoe UI", 9F);
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = new Panel { Dock = DockStyle.Top, Height = 98, BackColor = background, Padding = new Padding(24, 16, 24, 12) };
            var brand = new Label { Text = "Mare YT Downloader", Tag = "Mare YT Downloader", Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold), ForeColor = foreground, AutoSize = true, Location = new Point(24, 14) };
            var subtitle = new Label { Text = T("A simple desktop front end for yt-dlp"), Tag = "A simple desktop front end for yt-dlp", Font = new Font("Segoe UI", 9F), ForeColor = muted, AutoSize = true, Location = new Point(27, 55) };
            var version = new Label { Text = "v0.5.2", Tag = "v0.5.2", Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), ForeColor = accent, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1015, 29) };
            header.Controls.Add(brand);
            header.Controls.Add(subtitle);
            header.Controls.Add(version);

            tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 7), DrawMode = TabDrawMode.OwnerDrawFixed, ItemSize = new Size(145, 34), SizeMode = TabSizeMode.Fixed };
            tabs.DrawItem += DrawTab;
            var downloadPage = NewPage("Download");
            var queuePage = NewPage("Queue");
            var settingsPage = NewPage("Settings");
            tabs.TabPages.Add(downloadPage);
            tabs.TabPages.Add(queuePage);
            tabs.TabPages.Add(settingsPage);
            BuildDownloadPage(downloadPage);
            BuildQueuePage(queuePage);
            BuildSettingsPage(settingsPage);
            Controls.Add(tabs);
            Controls.Add(header);
        }

        private TabPage NewPage(string text)
        {
            return new TabPage(T(text)) { Tag = text, BackColor = background, ForeColor = foreground, Padding = new Padding(12) };
        }

        private void DrawTab(object sender, DrawItemEventArgs e)
        {
            var page = tabs.TabPages[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var brush = new SolidBrush(selected ? surfaceLight : background)) e.Graphics.FillRectangle(brush, e.Bounds);
            using (var brush = new SolidBrush(selected ? foreground : muted))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                e.Graphics.DrawString(page.Text, Font, brush, e.Bounds, format);
        }

        private void BuildDownloadPage(TabPage page)
        {
            var root = new Panel { Dock = DockStyle.Fill, BackColor = background, AutoScroll = true };
            var linkLabel = MakeLabel("Video or playlist URL", 18, 14, 400, true);
            urlBox = new TextBox { Location = new Point(18, 43), Size = new Size(700, 34), Anchor = AnchorStyles.Top | AnchorStyles.Left, Font = new Font("Segoe UI", 10F), BackColor = surface, ForeColor = foreground, BorderStyle = BorderStyle.FixedSingle };
            pasteButton = MakeButton("Paste", 730, 42, 86, 36, false);
            pasteButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            analyzeButton = MakeButton("Analyze", 824, 42, 112, 36, true);
            analyzeButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pasteButton.Click += delegate { PasteUrl(); };
            analyzeButton.Click += delegate { AnalyzeUrl(); };

            mediaTitleLabel = MakeLabel("Paste a link to get started", 18, 96, 760, true);
            mediaTitleLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            mediaInfoLabel = MakeLabel("Video details and available formats will appear here.", 18, 124, 900, false);

            var optionsCard = new Panel { Location = new Point(18, 164), Size = new Size(920, 190), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = surface, Padding = new Padding(18) };
            optionsCard.Controls.Add(MakeLabel("Download options", 18, 15, 300, true));
            optionsCard.Controls.Add(MakeLabel("Mode", 18, 45, 80, false));
            modeCombo = MakeCombo(18, 72, 170);
            modeCombo.Items.AddRange(new object[] { T("Basic"), T("Advanced") });
            modeCombo.SelectedIndexChanged += delegate { RefreshFormatChoices(); SaveControlSettings(); };
            optionsCard.Controls.Add(modeCombo);

            optionsCard.Controls.Add(MakeLabel("Media", 210, 45, 80, false));
            typeCombo = MakeCombo(210, 72, 150);
            typeCombo.Items.AddRange(new object[] { T("Video"), T("Audio") });
            typeCombo.SelectedIndexChanged += delegate { RefreshFormatChoices(); SaveControlSettings(); };
            optionsCard.Controls.Add(typeCombo);

            optionsCard.Controls.Add(MakeLabel("Quality / format", 380, 45, 170, false));
            qualityCombo = MakeCombo(380, 72, 450);
            qualityCombo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            optionsCard.Controls.Add(qualityCombo);

            optionsCard.Controls.Add(MakeLabel("Save to", 18, 114, 90, false));
            folderBox = new TextBox { Location = new Point(18, 141), Size = new Size(760, 28), Anchor = AnchorStyles.Top | AnchorStyles.Left, BackColor = surfaceLight, ForeColor = foreground, BorderStyle = BorderStyle.FixedSingle };
            folderBox.TextChanged += delegate { settings.DownloadFolder = folderBox.Text; SaveSettings(); };
            var browse = MakeButton("Browse", 790, 138, 100, 32, false);
            browse.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            browse.Click += delegate { BrowseFolder(); };
            optionsCard.Controls.Add(folderBox);
            optionsCard.Controls.Add(browse);
            Action layoutFolderRow = delegate
            {
                int browseLeft = Math.Min(790, Math.Max(230, optionsCard.ClientSize.Width - 118));
                int fieldWidth = Math.Max(200, browseLeft - 30);
                folderBox.SetBounds(18, 141, Math.Min(760, fieldWidth), 28);
                browse.SetBounds(browseLeft, 138, 100, 32);
            };
            optionsCard.Resize += delegate { layoutFolderRow(); };
            layoutFolderRow();

            queueButton = MakeButton("Add to queue and start", 18, 373, 220, 42, true);
            queueButton.Click += delegate { AddQueueItem(); };
            var openFolder = MakeButton("Open download folder", 250, 373, 190, 42, false);
            openFolder.Click += delegate { OpenDownloadFolder(); };
            progressBar = new ProgressBar { Location = new Point(18, 432), Size = new Size(920, 18), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Style = ProgressBarStyle.Continuous, Minimum = 0, Maximum = 100 };
            statusLabel = MakeStatusBox("Ready", 18, 457, 920, 62, background, true);

            var logTitle = MakeLabel("Activity", 18, 526, 400, true);
            logBox = new RichTextBox { Location = new Point(18, 553), Size = new Size(920, 110), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = surface, ForeColor = muted, BorderStyle = BorderStyle.None, ReadOnly = true, DetectUrls = false, WordWrap = true, Font = new Font("Consolas", 9F) };
            root.Controls.Add(linkLabel);
            root.Controls.Add(urlBox);
            root.Controls.Add(pasteButton);
            root.Controls.Add(analyzeButton);
            root.Controls.Add(mediaTitleLabel);
            root.Controls.Add(mediaInfoLabel);
            root.Controls.Add(optionsCard);
            root.Controls.Add(queueButton);
            root.Controls.Add(openFolder);
            root.Controls.Add(progressBar);
            root.Controls.Add(statusLabel);
            root.Controls.Add(logTitle);
            root.Controls.Add(logBox);
            root.Resize += delegate
            {
                int right = root.ClientSize.Width - 18;
                analyzeButton.Left = Math.Max(18, right - analyzeButton.Width);
                pasteButton.Left = Math.Max(18, analyzeButton.Left - pasteButton.Width - 10);
                urlBox.Width = Math.Max(250, pasteButton.Left - urlBox.Left - 10);
                logBox.Height = Math.Max(110, root.ClientSize.Height - logBox.Top - 18);
                root.AutoScrollMinSize = new Size(0, logBox.Bottom + 18);
                analyzeButton.BringToFront();
                pasteButton.BringToFront();
            };
            root.AutoScrollMinSize = new Size(0, logBox.Bottom + 18);
            root.PerformLayout();
            page.Controls.Add(root);
            RefreshFormatChoices();
        }

        private void BuildQueuePage(TabPage page)
        {
            var root = new Panel { Dock = DockStyle.Fill, BackColor = background };
            queueGrid = new DataGridView
            {
                Location = new Point(18, 18), Size = new Size(920, 430), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = surface, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            };
            queueGrid.ColumnHeadersDefaultCellStyle.BackColor = surfaceLight;
            queueGrid.ColumnHeadersDefaultCellStyle.ForeColor = foreground;
            queueGrid.DefaultCellStyle.BackColor = surface;
            queueGrid.DefaultCellStyle.ForeColor = foreground;
            queueGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(54, 68, 88);
            queueGrid.DefaultCellStyle.SelectionForeColor = foreground;
            queueGrid.GridColor = Color.FromArgb(52, 62, 78);
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", HeaderText = "ID", Width = 1, Visible = false });
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "title", HeaderText = T("Title"), Tag = "Title", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 40 });
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "type", HeaderText = T("Type"), Tag = "Type", Width = 80 });
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "status", HeaderText = T("Status"), Tag = "Status", Width = 120 });
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "progress", HeaderText = T("Progress"), Tag = "Progress", Width = 150 });
            queueGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "url", HeaderText = "URL", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 35 });
            var retry = MakeButton("Retry selected", 18, 0, 150, 38, true);
            retry.Click += delegate { RetrySelected(); };
            var cancel = MakeButton("Cancel selected", 180, 0, 150, 38, false);
            cancel.Click += delegate { CancelSelected(); };
            var clear = MakeButton("Clear completed", 342, 0, 150, 38, false);
            clear.Click += delegate { ClearCompleted(); };
            var remove = MakeButton("Remove selected", 504, 0, 150, 38, false);
            remove.Click += delegate { RemoveSelected(); };
            root.Controls.Add(queueGrid);
            root.Controls.Add(retry);
            root.Controls.Add(cancel);
            root.Controls.Add(clear);
            root.Controls.Add(remove);
            Action layout = delegate
            {
                int buttonTop = Math.Max(18, root.ClientSize.Height - 54);
                int gridHeight = Math.Max(100, buttonTop - 30);
                queueGrid.SetBounds(18, 18, Math.Max(240, root.ClientSize.Width - 36), gridHeight);
                retry.SetBounds(18, buttonTop, 150, 38);
                cancel.SetBounds(180, buttonTop, 150, 38);
                clear.SetBounds(342, buttonTop, 150, 38);
                remove.SetBounds(504, buttonTop, 150, 38);
            };
            root.Resize += delegate { layout(); };
            layout();
            page.Controls.Add(root);
        }

        private void BuildSettingsPage(TabPage page)
        {
            var root = new Panel { Dock = DockStyle.Fill, BackColor = background, AutoScroll = true };
            var updateCard = new Panel { Location = new Point(18, 18), Size = new Size(920, 330), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = surface };
            updateCard.Controls.Add(MakeLabel("Software updates", 18, 16, 300, true));
            updateCard.Controls.Add(MakeLabel("Interface language", 520, 16, 125, false));
            languageCombo = MakeCombo(650, 13, 180);
            languageCombo.Items.AddRange(new object[] { "English", "Srpski", "Magyar" });
            languageCombo.SelectedIndexChanged += delegate
            {
                if (languageCombo.SelectedIndex < 0) return;
                settings.Language = languageCombo.SelectedIndex == 1 ? "sr" : languageCombo.SelectedIndex == 2 ? "hu" : "en";
                if (!loadingControls) SaveSettings();
                ApplyUiLanguage();
            };
            updateCard.Controls.Add(languageCombo);
            checkOnStartupBox = new CheckBox { Text = T("Check for updates on startup"), Tag = "Check for updates on startup", Location = new Point(20, 56), AutoSize = true, ForeColor = foreground };
            checkOnStartupBox.CheckedChanged += delegate { settings.CheckOnStartup = checkOnStartupBox.Checked; SaveSettings(); };
            autoUpdateBox = new CheckBox { Text = T("Automatically update yt-dlp, FFmpeg and Deno"), Tag = "Automatically update yt-dlp, FFmpeg and Deno", Location = new Point(20, 86), AutoSize = true, ForeColor = foreground };
            autoUpdateBox.CheckedChanged += delegate { settings.AutoUpdate = autoUpdateBox.Checked; SaveSettings(); };
            autoUpdateAppBox = new CheckBox { Text = T("Automatically update Mare YT Downloader from GitHub"), Tag = "Automatically update Mare YT Downloader from GitHub", Location = new Point(20, 116), AutoSize = true, ForeColor = foreground };
            autoUpdateAppBox.CheckedChanged += delegate { settings.AutoUpdateApp = autoUpdateAppBox.Checked; SaveSettings(); };
            updateCard.Controls.Add(checkOnStartupBox);
            updateCard.Controls.Add(autoUpdateBox);
            updateCard.Controls.Add(autoUpdateAppBox);
            updateCard.Controls.Add(MakeLabel("Update channel", 20, 149, 130, false));
            channelCombo = MakeCombo(20, 177, 180);
            channelCombo.Items.AddRange(new object[] { "Stable", "Nightly" });
            channelCombo.SelectedIndexChanged += delegate { settings.Channel = SelectedChannel(); SaveSettings(); };
            updateButton = MakeButton("Check / update now", 225, 174, 190, 36, true);
            updateButton.Click += delegate { CheckYtDlp(true, false); };
            updateLabel = MakeStatusBox("Checks and updates yt-dlp, FFmpeg, Deno and this app.", 20, 220, 880, 96, surface, true);
            updateLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            updateCard.Controls.Add(channelCombo);
            updateCard.Controls.Add(updateButton);
            updateCard.Controls.Add(updateLabel);

            var diagnosticsCard = new Panel { Location = new Point(18, 366), Size = new Size(920, 274), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = surface };
            diagnosticsCard.Controls.Add(MakeLabel("Runtime and media tools", 18, 16, 300, true));
            ytdlpDiagnostic = MakeStatusBox("yt-dlp: checking…", 20, 50, 880, 38, surface, true);
            jsDiagnostic = MakeStatusBox("JavaScript runtime: checking…", 20, 91, 880, 62, surface, true);
            ffmpegDiagnostic = MakeStatusBox("FFmpeg: checking…", 20, 156, 880, 48, surface, true);
            diagnosticsCard.Controls.Add(ytdlpDiagnostic);
            diagnosticsCard.Controls.Add(jsDiagnostic);
            diagnosticsCard.Controls.Add(ffmpegDiagnostic);
            var refreshDiagnostics = MakeButton("Refresh", 20, 220, 110, 34, false);
            refreshDiagnostics.Click += delegate { RefreshDiagnostics(); };
            var denoLink = MakeButton("Deno setup", 145, 220, 125, 34, false);
            denoLink.Click += delegate { OpenUrl("https://docs.deno.com/runtime/getting_started/installation/"); };
            var ffmpegLink = MakeButton("FFmpeg site", 285, 220, 125, 34, false);
            ffmpegLink.Click += delegate { OpenUrl("https://ffmpeg.org/download.html"); };
            diagnosticsCard.Controls.Add(refreshDiagnostics);
            diagnosticsCard.Controls.Add(denoLink);
            diagnosticsCard.Controls.Add(ffmpegLink);

            var pathsCard = new Panel { Location = new Point(18, 658), Size = new Size(920, 155), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = surface };
            pathsCard.Controls.Add(MakeLabel("Optional custom tool paths", 18, 16, 400, true));
            pathsCard.Controls.Add(MakeLabel("FFmpeg", 20, 51, 75, false));
            ffmpegPathBox = new TextBox { Location = new Point(100, 48), Size = new Size(650, 27), Anchor = AnchorStyles.Top | AnchorStyles.Left, BackColor = surfaceLight, ForeColor = foreground, BorderStyle = BorderStyle.FixedSingle };
            ffmpegPathBox.TextChanged += delegate { settings.FFmpegPath = ffmpegPathBox.Text; SaveSettings(); };
            var browseFfmpeg = MakeButton("Browse", 760, 46, 105, 32, false);
            browseFfmpeg.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            browseFfmpeg.Click += delegate { BrowseExecutable(ffmpegPathBox, "ffmpeg.exe"); };
            pathsCard.Controls.Add(ffmpegPathBox);
            pathsCard.Controls.Add(browseFfmpeg);
            pathsCard.Controls.Add(MakeLabel("Deno", 20, 91, 75, false));
            denoPathBox = new TextBox { Location = new Point(100, 88), Size = new Size(650, 27), Anchor = AnchorStyles.Top | AnchorStyles.Left, BackColor = surfaceLight, ForeColor = foreground, BorderStyle = BorderStyle.FixedSingle };
            denoPathBox.TextChanged += delegate { settings.DenoPath = denoPathBox.Text; SaveSettings(); };
            var browseDeno = MakeButton("Browse", 760, 86, 105, 32, false);
            browseDeno.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            browseDeno.Click += delegate { BrowseExecutable(denoPathBox, "deno.exe"); };
            pathsCard.Controls.Add(denoPathBox);
            pathsCard.Controls.Add(browseDeno);
            Action layoutToolPaths = delegate
            {
                int browseLeft = Math.Min(760, Math.Max(290, pathsCard.ClientSize.Width - 123));
                int fieldWidth = Math.Max(180, browseLeft - 110);
                ffmpegPathBox.SetBounds(100, 48, Math.Min(650, fieldWidth), 27);
                browseFfmpeg.SetBounds(browseLeft, 46, 105, 32);
                denoPathBox.SetBounds(100, 88, Math.Min(650, fieldWidth), 27);
                browseDeno.SetBounds(browseLeft, 86, 105, 32);
            };
            pathsCard.Resize += delegate { layoutToolPaths(); };
            layoutToolPaths();

            root.Controls.Add(updateCard);
            root.Controls.Add(diagnosticsCard);
            root.Controls.Add(pathsCard);
            page.Controls.Add(root);
        }

        private Label MakeLabel(string text, int x, int y, int width, bool strong)
        {
            return new Label { Text = T(text), Tag = text, Location = new Point(x, y), Size = new Size(width, 25), ForeColor = strong ? foreground : muted, Font = strong ? new Font("Segoe UI Semibold", 10F, FontStyle.Bold) : new Font("Segoe UI", 9F), AutoEllipsis = true };
        }

        private TextBox MakeStatusBox(string text, int x, int y, int width, int height, Color fill, bool allowScroll)
        {
            return new TextBox
            {
                Text = T(text), Tag = text, Location = new Point(x, y), Size = new Size(width, height),
                AutoSize = false, Multiline = true, ReadOnly = true, WordWrap = true, ScrollBars = allowScroll ? ScrollBars.Vertical : ScrollBars.None,
                BackColor = fill, ForeColor = muted, BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F), TabStop = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
        }

        private Button MakeButton(string text, int x, int y, int width, int height, bool primary)
        {
            var button = new Button
            {
                Text = T(text), Tag = text, Location = new Point(x, y), Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat, BackColor = primary ? accent : surfaceLight,
                ForeColor = foreground, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(246, 82, 92) : Color.FromArgb(49, 60, 76);
            return button;
        }

        private ComboBox MakeCombo(int x, int y, int width)
        {
            return new ComboBox { Location = new Point(x, y), Size = new Size(width, 30), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = surfaceLight, ForeColor = foreground, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Left };
        }

        private string TranslateLines(string message)
        {
            if (String.IsNullOrEmpty(message)) return message;
            string normalized = message.Replace("\r\n", "\n").Replace('\r', '\n');
            return String.Join(Environment.NewLine, normalized.Split('\n').Select(line => T(line)).ToArray());
        }

        private void LoadSettingsIntoControls()
        {
            loadingControls = true;
            settings.Language = Localizer.Normalize(settings.Language);
            languageCombo.SelectedIndex = settings.Language == "sr" ? 1 : settings.Language == "hu" ? 2 : 0;
            modeCombo.SelectedIndex = settings.Mode == "Advanced" ? 1 : 0;
            typeCombo.SelectedIndex = settings.MediaType == "Audio" ? 1 : 0;
            folderBox.Text = settings.DownloadFolder;
            checkOnStartupBox.Checked = settings.CheckOnStartup;
            autoUpdateBox.Checked = settings.AutoUpdate;
            autoUpdateAppBox.Checked = settings.AutoUpdateApp;
            channelCombo.SelectedItem = String.Equals(settings.Channel, "nightly", StringComparison.OrdinalIgnoreCase) ? "Nightly" : "Stable";
            ffmpegPathBox.Text = settings.FFmpegPath;
            denoPathBox.Text = settings.DenoPath;
            ApplyUiLanguage();
            loadingControls = false;
        }

        private AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                {
                    var serializer = new JavaScriptSerializer();
                    var loaded = serializer.Deserialize<AppSettings>(File.ReadAllText(settingsFile, Encoding.UTF8));
                    if (loaded != null)
                    {
                        if (String.IsNullOrWhiteSpace(loaded.DownloadFolder)) loaded.DownloadFolder = new AppSettings().DownloadFolder;
                        if (loaded.Channel != "nightly") loaded.Channel = "stable";
                        loaded.Language = Localizer.Normalize(loaded.Language);
                        return loaded;
                    }
                }
            }
            catch { }
            return new AppSettings();
        }

        private void SaveControlSettings()
        {
            if (loadingControls) return;
            if (modeCombo != null && modeCombo.SelectedIndex >= 0) settings.Mode = modeCombo.SelectedIndex == 1 ? "Advanced" : "Basic";
            if (typeCombo != null && typeCombo.SelectedIndex >= 0) settings.MediaType = typeCombo.SelectedIndex == 1 ? "Audio" : "Video";
            SaveSettings();
        }

        private string T(string text) { return Localizer.Translate(text, settings == null ? "en" : settings.Language); }

        private void SetLocalizedText(Control control, string englishText)
        {
            if (control == null) return;
            control.Tag = englishText;
            control.Text = T(englishText);
        }

        private void SetLocalizedText(Control control, string englishText, string localizedText)
        {
            if (control == null) return;
            control.Tag = englishText;
            control.Text = localizedText;
        }

        private void RefreshAnalyzedLabels()
        {
            if (String.IsNullOrWhiteSpace(currentMetadataJson) || analysisActive) return;
            string title = Core.MediaTitle(currentMetadataJson);
            SetLocalizedText(mediaTitleLabel, String.IsNullOrWhiteSpace(title) ? "Link analyzed" : title);
            if (currentIsPlaylist)
            {
                string english = Core.PlaylistSummary(currentMetadataJson, "en") + " • The selected quality applies to every playlist item.";
                string localized = Core.PlaylistSummary(currentMetadataJson, settings.Language) + " • " + T("The selected quality applies to every playlist item.");
                SetLocalizedText(mediaInfoLabel, english, localized);
            }
            else
            {
                SetLocalizedText(mediaInfoLabel, BuildMediaSummary(currentMetadataJson, "en"), BuildMediaSummary(currentMetadataJson, settings.Language));
            }
        }

        private void ApplyUiLanguage()
        {
            if (settings == null) return;
            settings.Language = Localizer.Normalize(settings.Language);
            ApplyTextTree(this);
            if (tabs != null)
                foreach (TabPage page in tabs.TabPages)
                    if (page.Tag is string) page.Text = T((string)page.Tag);
            if (queueGrid != null)
                foreach (DataGridViewColumn column in queueGrid.Columns)
                    if (column.Tag is string) column.HeaderText = T((string)column.Tag);
            if (modeCombo != null)
            {
                int selected = modeCombo.SelectedIndex;
                modeCombo.Items.Clear();
                modeCombo.Items.AddRange(new object[] { T("Basic"), T("Advanced") });
                modeCombo.SelectedIndex = selected < 0 ? 0 : selected;
            }
            if (typeCombo != null)
            {
                int selected = typeCombo.SelectedIndex;
                typeCombo.Items.Clear();
                typeCombo.Items.AddRange(new object[] { T("Video"), T("Audio") });
                typeCombo.SelectedIndex = selected < 0 ? 0 : selected;
            }
            if (trayMenu != null && trayMenu.Items.Count >= 2)
            {
                trayMenu.Items[0].Text = T("Open Mare YT Downloader");
                trayMenu.Items[1].Text = T("Exit");
            }
            if (trayIcon != null) trayIcon.Text = T("Mare YT Downloader");
            RefreshAnalyzedLabels();
            RefreshFormatChoices();
            RefreshQueue();
        }

        private void ApplyTextTree(Control parent)
        {
            if (parent.Tag is string)
                parent.Text = parent == updateLabel || parent == statusLabel ? TranslateLines((string)parent.Tag) : T((string)parent.Tag);
            foreach (Control control in parent.Controls) ApplyTextTree(control);
        }

        private DialogResult ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(this, T(message), T(title), buttons, icon);
        }

        private bool ShowUpdateWaitMessage()
        {
            if (!updateActive) return false;
            string target = updateTarget;
            if (String.IsNullOrWhiteSpace(target)) target = T("software");
            string message = String.Format(T("Please wait. {0} is being checked or updated. Try again when it finishes."), target);
            MessageBox.Show(this, message, T("Update in progress"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsFile));
                var serializer = new JavaScriptSerializer();
                File.WriteAllText(settingsFile, serializer.Serialize(settings), new UTF8Encoding(false));
            }
            catch (Exception ex) { AddLog("Could not save settings: " + ex.Message); }
        }

        private void PasteUrl()
        {
            try
            {
                if (Clipboard.ContainsText()) urlBox.Text = Clipboard.GetText().Trim();
                urlBox.Focus();
            }
            catch (Exception ex) { SetStatus("Clipboard is unavailable: " + ex.Message); }
        }

        private void AnalyzeUrl()
        {
            if (ShowUpdateWaitMessage()) return;
            string url = urlBox.Text.Trim();
            Uri parsed;
            if (!Uri.TryCreate(url, UriKind.Absolute, out parsed) || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
            {
                ShowMessage("Enter a complete http or https link first.", "Link needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!File.Exists(ytDlpPath))
            {
                SetStatus("Installing yt-dlp before analyzing the link…");
                CheckYtDlp(false, false);
                ShowUpdateWaitMessage();
                return;
            }
            if (analysisActive) return;
            analysisActive = true;
            analyzeButton.Enabled = false;
            SetLocalizedText(mediaTitleLabel, "Analyzing link…");
            SetLocalizedText(mediaInfoLabel, "Fetching video details and available formats.");
            SetStatus("Analyzing link…");
            var arguments = new List<string> { "--dump-single-json", "--skip-download", "--flat-playlist", "--no-warnings", "--no-progress", "--no-colors", "--remote-components", "ejs:github" };
            AddToolPathArguments(arguments);
            arguments.Add("--");
            arguments.Add(url);
            ThreadPool.QueueUserWorkItem(delegate
            {
                ProcessResult result = RunProcess(ytDlpPath, arguments, null, 180000);
                Ui(delegate
                {
                    analysisActive = false;
                    analyzeButton.Enabled = true;
                    if (result.ExitCode != 0 || String.IsNullOrWhiteSpace(result.Output))
                    {
                        string detail = Tail(String.IsNullOrWhiteSpace(result.Error) ? result.Output : result.Error, 12);
                        string message = String.IsNullOrWhiteSpace(detail) ? "yt-dlp could not analyze this link." : detail;
                        SetLocalizedText(mediaTitleLabel, "Could not analyze this link");
                        SetLocalizedText(mediaInfoLabel, "Check that the link is public and try again. See Activity for the full error.");
                        AddLog("Analysis failed: " + message);
                        SetStatus("Analysis failed. " + FirstLine(message));
                        return;
                    }
                    try
                    {
                        currentMetadataJson = result.Output.Trim();
                        currentAnalyzedUrl = url;
                        currentIsPlaylist = Core.IsPlaylist(currentMetadataJson);
                        RefreshAnalyzedLabels();
                        RefreshFormatChoices();
                        SetStatus(currentIsPlaylist ? "Playlist analyzed. Add it to the queue to download the playlist." : "Analysis complete. Choose a format and add it to the queue.");
                        AddLog("Analyzed: " + url);
                    }
                    catch (Exception ex)
                    {
                        SetLocalizedText(mediaTitleLabel, "Could not read the video details");
                        SetLocalizedText(mediaInfoLabel, ex.Message);
                        AddLog("Metadata error: " + ex.Message);
                        SetStatus("The video returned metadata the app could not read.");
                    }
                });
            });
        }

        private string BuildMediaSummary(string json, string language)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var map = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (map == null) return Localizer.Translate("Video details loaded.", language);
            object durationRaw;
            double seconds = map.TryGetValue("duration", out durationRaw) && durationRaw != null ? Convert.ToDouble(durationRaw) : 0;
            string uploader = map.ContainsKey("uploader") ? Convert.ToString(map["uploader"]) : String.Empty;
            string duration = seconds > 0 ? TimeSpan.FromSeconds(seconds).ToString(seconds >= 3600 ? "h\\:mm\\:ss" : "m\\:ss") : String.Empty;
            var formats = Core.ParseFormats(json, false, language);
            var audio = Core.ParseFormats(json, true, language);
            var parts = new List<string>();
            if (!String.IsNullOrWhiteSpace(uploader)) parts.Add(uploader);
            if (!String.IsNullOrWhiteSpace(duration)) parts.Add(duration);
            parts.Add(formats.Count + " " + Localizer.Translate("video formats", language));
            parts.Add(audio.Count + " " + Localizer.Translate("audio formats", language));
            return String.Join(" • ", parts);
        }

        private void RefreshFormatChoices()
        {
            if (qualityCombo == null || modeCombo == null || typeCombo == null) return;
            qualityCombo.BeginUpdate();
            qualityCombo.Items.Clear();
            bool audio = typeCombo.SelectedIndex == 1;
            bool advanced = modeCombo.SelectedIndex == 1;
            var choices = new List<FormatChoice>();
            if (!advanced || String.IsNullOrEmpty(currentMetadataJson) || currentAnalyzedUrl != urlBox.Text.Trim() || currentIsPlaylist)
            {
                choices = Core.BasicChoices(audio, settings.Language);
                if (advanced && currentIsPlaylist) choices.Insert(0, new FormatChoice { Label = T("Playlist • best available"), Selector = audio ? "bestaudio/best" : "bv*+ba/b", IsAudio = audio, IsPreset = true });
            }
            else
            {
                choices = Core.ParseFormats(currentMetadataJson, audio, settings.Language);
                if (choices.Count == 0) choices = Core.BasicChoices(audio, settings.Language);
            }
            foreach (var choice in choices) qualityCombo.Items.Add(choice);
            if (qualityCombo.Items.Count > 0) qualityCombo.SelectedIndex = 0;
            qualityCombo.EndUpdate();
        }

        private void AddQueueItem()
        {
            if (ShowUpdateWaitMessage()) return;
            string url = urlBox.Text.Trim();
            Uri parsed;
            if (!Uri.TryCreate(url, UriKind.Absolute, out parsed) || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
            {
                ShowMessage("Paste a complete http or https link before adding it to the queue.", "Link needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string folder = String.IsNullOrWhiteSpace(folderBox.Text) ? settings.DownloadFolder : folderBox.Text.Trim();
            try { Directory.CreateDirectory(folder); }
            catch (Exception ex) { ShowMessage("The selected download folder cannot be used.\r\n\r\n" + ex.Message, "Folder error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            var choice = qualityCombo.SelectedItem as FormatChoice;
            bool audio = typeCombo.SelectedIndex == 1;
            if (choice == null) choice = Core.BasicChoices(audio, settings.Language)[0];
            bool isPlaylist = currentIsPlaylist && String.Equals(currentAnalyzedUrl, url, StringComparison.OrdinalIgnoreCase);
            string title = String.Equals(currentAnalyzedUrl, url, StringComparison.OrdinalIgnoreCase) && !String.IsNullOrWhiteSpace(mediaTitleLabel.Text)
                ? mediaTitleLabel.Text
                : url;
            var item = new QueueItem
            {
                Id = nextJobId++, Url = url, Title = title, Status = "Queued", Progress = "Waiting",
                Folder = folder, Selector = choice.Selector, Mode = modeCombo.SelectedIndex == 1 ? "Advanced" : "Basic",
                MediaType = audio ? "Audio" : "Video", ConvertToMp3 = choice.ConvertToMp3, Playlist = isPlaylist
            };
            queue.Add(item);
            RefreshQueue();
            tabs.SelectedIndex = 1;
            SetStatus("Added to queue. Downloads run in the background while the app stays open.");
            AddLog("Queued: " + title);
            StartNextDownload();
        }

        private void StartNextDownload()
        {
            if (downloadActive || updateActive || IsDisposed) return;
            var item = queue.FirstOrDefault(q => q.Status == "Queued");
            if (item == null) { UpdateActionButtons(); return; }
            if (!File.Exists(ytDlpPath))
            {
                SetStatus("yt-dlp is not installed yet. Checking for the official Windows build…");
                CheckYtDlp(false, false);
                return;
            }
            downloadActive = true;
            activeJob = item;
            item.Status = "Downloading";
            item.Progress = "Starting";
            progressBar.Value = 0;
            SetStatus("Starting download: " + item.Title);
            RefreshQueue();
            UpdateActionButtons();
            AddLog("Download started: " + item.Url);

            var args = new List<string>
            {
                "--newline", "--no-colors", "--progress-delta", "0.5",
                "--progress-template", "download:__GUI_PROGRESS__%(progress._percent_str)s|%(progress._speed_str)s|%(progress._eta_str)s",
                "--remote-components", "ejs:github", "-f", item.Selector
            };
            AddToolPathArguments(args);
            if (item.ConvertToMp3) { args.Add("-x"); args.Add("--audio-format"); args.Add("mp3"); }
            if (item.Playlist)
            {
                args.Add("--yes-playlist");
                args.Add("-o");
                args.Add(Path.Combine(item.Folder, "%(playlist_title)s", "%(playlist_index)03d - %(title)s.%(ext)s"));
            }
            else
            {
                args.Add("-o");
                args.Add(Path.Combine(item.Folder, "%(title)s.%(ext)s"));
            }
            args.Add("--windows-filenames");
            args.Add("--");
            args.Add(item.Url);

            ThreadPool.QueueUserWorkItem(delegate
            {
                ProcessResult result = RunDownloadProcess(ytDlpPath, args, item);
                Ui(delegate
                {
                    activeProcess = null;
                    downloadActive = false;
                    if (item.CancelRequested)
                    {
                        item.Status = "Cancelled";
                        item.Progress = "Cancelled";
                        if (item.RemoveWhenFinished)
                        {
                            queue.Remove(item);
                            SetStatus("Download cancelled and removed from the queue.");
                        }
                        else SetStatus("Download cancelled.");
                    }
                    else if (result.ExitCode == 0)
                    {
                        item.Status = "Completed";
                        item.Progress = "Done";
                        progressBar.Value = 100;
                        SetStatus("Download complete: " + item.Title);
                        AddLog("Download complete: " + item.Title);
                        if (trayIcon != null && !Visible) trayIcon.ShowBalloonTip(2500, T("Mare YT Downloader"), T("Download complete: ") + item.Title, ToolTipIcon.Info);
                    }
                    else
                    {
                        item.Status = "Failed";
                        item.Error = Tail(result.Error, 12);
                        item.Progress = "Failed";
                        SetStatus("Download failed. " + FirstLine(item.Error));
                        AddLog("Download failed: " + (String.IsNullOrWhiteSpace(item.Error) ? "Exit code " + result.ExitCode : item.Error));
                    }
                    activeJob = null;
                    RefreshQueue();
                    UpdateActionButtons();
                    StartNextDownload();
                });
            });
        }

        private ProcessResult RunDownloadProcess(string executable, IList<string> arguments, QueueItem job)
        {
            var result = new ProcessResult { Output = String.Empty, Error = String.Empty };
            if (job.CancelRequested)
            {
                result.ExitCode = -1;
                return result;
            }
            var output = new StringBuilder();
            var error = new StringBuilder();
            var gate = new object();
            try
            {
                var start = NewStartInfo(executable, arguments, true);
                using (var process = new Process { StartInfo = start, EnableRaisingEvents = true })
                {
                    process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
                    {
                        if (e.Data == null) return;
                        lock (gate) AppendBounded(output, e.Data + Environment.NewLine, 150000);
                        AddRecentLog(e.Data);
                    };
                    process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                    {
                        if (e.Data == null) return;
                        if (e.Data.Contains("__GUI_PROGRESS__"))
                        {
                            var match = Regex.Match(e.Data, @"__GUI_PROGRESS__\s*(.*?)\|(.*?)\|(.*)");
                            if (match.Success)
                            {
                                string percent = match.Groups[1].Value.Trim();
                                string speed = match.Groups[2].Value.Trim();
                                string eta = match.Groups[3].Value.Trim();
                                Ui(delegate
                                {
                                    if (activeJob == job)
                                    {
                                        double number;
                                        if (Double.TryParse(percent.Replace("%", "").Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out number))
                                            progressBar.Value = Math.Max(0, Math.Min(100, (int)number));
                                        job.Progress = String.Join(" • ", new[] { percent, speed, String.IsNullOrWhiteSpace(eta) ? "" : "ETA " + eta }.Where(x => !String.IsNullOrWhiteSpace(x)));
                                        SetLocalizedText(statusLabel, "Downloading • " + job.Progress);
                                        RefreshQueue();
                                    }
                                });
                            }
                            return;
                        }
                        lock (gate) AppendBounded(error, e.Data + Environment.NewLine, 100000);
                        AddRecentLog(e.Data);
                    };
                    process.Start();
                    activeProcess = process;
                    if (job.CancelRequested) KillProcessTree(process);
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();
                    process.WaitForExit();
                    result.ExitCode = process.ExitCode;
                }
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                error.AppendLine(ex.Message);
            }
            lock (gate) { result.Output = output.ToString(); result.Error = error.ToString(); }
            return result;
        }

        private void RetrySelected()
        {
            if (ShowUpdateWaitMessage()) return;
            if (queueGrid == null || queueGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(queueGrid.SelectedRows[0].Cells["id"].Value);
            var item = queue.FirstOrDefault(q => q.Id == id);
            if (item == null || (item.Status != "Failed" && item.Status != "Cancelled")) return;
            item.CancelRequested = false;
            item.Status = "Queued";
            item.Progress = "Waiting";
            item.Error = String.Empty;
            RefreshQueue();
            StartNextDownload();
        }

        private void CancelSelected()
        {
            if (queueGrid == null || queueGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(queueGrid.SelectedRows[0].Cells["id"].Value);
            var item = queue.FirstOrDefault(q => q.Id == id);
            if (item == null) return;
            if (item == activeJob)
            {
                item.CancelRequested = true;
                if (activeProcess != null)
                {
                    RequestProcessTreeKill(activeProcess);
                }
                SetStatus("Cancelling the active download…");
            }
            else if (item.Status == "Queued")
            {
                item.Status = "Cancelled";
                item.Progress = "Cancelled";
                RefreshQueue();
            }
        }

        private void ClearCompleted()
        {
            queue.RemoveAll(q => q.Status == "Completed" || q.Status == "Cancelled");
            RefreshQueue();
        }

        private void RemoveSelected()
        {
            if (queueGrid == null || queueGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(queueGrid.SelectedRows[0].Cells["id"].Value);
            var item = queue.FirstOrDefault(q => q.Id == id);
            if (item == null) return;
            if (item == activeJob)
            {
                item.RemoveWhenFinished = true;
                item.CancelRequested = true;
                if (activeProcess != null) RequestProcessTreeKill(activeProcess);
                SetStatus("Cancelling and removing the active download…");
                return;
            }
            queue.Remove(item);
            RefreshQueue();
            UpdateActionButtons();
        }

        private static void RequestProcessTreeKill(Process process)
        {
            if (process == null) return;
            ThreadPool.QueueUserWorkItem(delegate { KillProcessTree(process); });
        }

        private static void KillProcessTree(Process process)
        {
            if (process == null) return;
            int processId;
            try
            {
                if (process.HasExited) return;
                processId = process.Id;
            }
            catch { return; }

            try
            {
                var start = new ProcessStartInfo
                {
                    FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "taskkill.exe"),
                    Arguments = "/PID " + processId.ToString(System.Globalization.CultureInfo.InvariantCulture) + " /T /F",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                using (var killer = Process.Start(start))
                {
                    if (killer != null && !killer.WaitForExit(5000))
                    {
                        try { killer.Kill(); } catch { }
                    }
                }
            }
            catch { }

            try { if (!process.HasExited) process.Kill(); } catch { }
        }

        private void RefreshQueue()
        {
            if (queueGrid == null) return;
            int? selectedId = null;
            if (queueGrid.SelectedRows.Count > 0)
            {
                int parsed;
                if (Int32.TryParse(Convert.ToString(queueGrid.SelectedRows[0].Cells["id"].Value), out parsed)) selectedId = parsed;
            }
            queueGrid.Rows.Clear();
            foreach (var item in queue)
            {
                int row = queueGrid.Rows.Add(item.Id, item.Title, T(item.MediaType), T(item.Status), T(item.Progress), item.Url);
                queueGrid.Rows[row].Visible = true;
                if (item.Status == "Failed") queueGrid.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(255, 148, 148);
                if (selectedId.HasValue && item.Id == selectedId.Value) queueGrid.Rows[row].Selected = true;
            }
            UpdateActionButtons();
        }

        private void UpdateQueueState()
        {
            if (downloadActive && activeProcess != null)
            {
                try
                {
                    if (activeProcess.HasExited && activeJob != null)
                    {
                        // The download worker owns completion; this timer only refreshes buttons.
                    }
                }
                catch { }
            }
            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            if (updateButton != null) updateButton.Enabled = !updateActive && !downloadActive && !queue.Any(q => q.Status == "Queued");
        }

        private void RefreshQueueRows()
        {
            RefreshQueue();
        }

        private void CheckYtDlp(bool updateIfAvailable, bool startup)
        {
            if (updateActive)
            {
                SetUpdateStatus("An update check is already running.");
                return;
            }
            bool waitingOnlyForYtDlp = !File.Exists(ytDlpPath) && queue.Any(q => q.Status == "Queued");
            if (downloadActive || analysisActive || (queue.Any(q => q.Status == "Queued") && !waitingOnlyForYtDlp))
            {
                string message = "Updates wait until analysis and the download queue are idle.";
                SetUpdateStatus(message);
                if (!startup) ShowMessage(message, "Downloads are active", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            updateTarget = "yt-dlp";
            updateActive = true;
            UpdateActionButtons();
            SetUpdateStatus("Checking yt-dlp, Deno, FFmpeg and app updates…");
            SetStatus("Checking software updates…");
            string channel = SelectedChannel();
            ThreadPool.QueueUserWorkItem(delegate
            {
                var messages = new List<string>();
                bool changed = false;
                bool installUpdates = updateIfAvailable || settings.AutoUpdate;
                bool ytChanged = false;
                try { messages.Add(CheckYtDlpRelease(channel, installUpdates, out ytChanged)); }
                catch (Exception ex) { messages.Add("yt-dlp: update check failed — " + ex.Message); }
                changed |= ytChanged;

                updateTarget = "Deno";
                bool denoChanged = false;
                try
                {
                    messages.Add(CheckManagedTool("Deno", "https://api.github.com/repos/denoland/deno/releases/latest",
                        "deno-x86_64-pc-windows-msvc.zip", "deno.exe", "deno.update.json", settings.DenoPath,
                        installUpdates, true, out denoChanged));
                }
                catch (Exception ex) { messages.Add("Deno: update check failed — " + ex.Message); }
                changed |= denoChanged;

                updateTarget = "FFmpeg";
                bool ffmpegChanged = false;
                try
                {
                    messages.Add(CheckManagedTool("FFmpeg", "https://api.github.com/repos/yt-dlp/FFmpeg-Builds/releases/tags/latest",
                        "ffmpeg-master-latest-win64-gpl.zip", "ffmpeg.exe", "ffmpeg.update.json", settings.FFmpegPath,
                        installUpdates, false, out ffmpegChanged));
                }
                catch (Exception ex) { messages.Add("FFmpeg: update check failed — " + ex.Message); }
                changed |= ffmpegChanged;

                bool shouldCheckApp = startup || updateIfAvailable;
                if (shouldCheckApp)
                {
                    updateTarget = "Mare YT Downloader";
                    bool updateApp = Core.ShouldInstallAppUpdate(updateIfAvailable, startup, settings.AutoUpdateApp);
                    try
                    {
                        ReleaseAssetInfo appRelease = UpdateServices.GetLatestPortableRelease(
                            "https://api.github.com/repos/MareG76/mare-yt-downloader/releases/latest",
                            "MareYTDownloader-", "-Portable.zip");
                        string currentApp = "v0.5.2";
                        if (Core.IsNewerVersion(currentApp, appRelease.Tag))
                        {
                            if (!updateApp) messages.Add("Mare YT Downloader " + appRelease.Tag + " is available. Use Check / update now to install it.");
                            else
                            {
                                string updateFolder = Path.Combine(appData, "updates");
                                Directory.CreateDirectory(updateFolder);
                                string archive = Path.Combine(updateFolder, "MareYTDownloader-update.zip");
                                UpdateServices.DownloadAndVerify(appRelease, archive, delegate(int percent)
                                {
                                    ReportUpdateProgress("Downloading Mare YT Downloader " + percent + "%…");
                                });
                                string updaterSource = Path.Combine(Application.StartupPath, "MareYTDownloader.Updater.exe");
                                if (!File.Exists(updaterSource)) throw new FileNotFoundException("The update helper is missing from the app folder.", updaterSource);
                                string helper = Path.Combine(Path.GetTempPath(), "MareYTDownloader.Updater-" + Guid.NewGuid().ToString("N") + ".exe");
                                File.Copy(updaterSource, helper, false);
                                Process.Start(new ProcessStartInfo
                                {
                                    FileName = helper,
                                    Arguments = Core.BuildArguments(new[] { Process.GetCurrentProcess().Id.ToString(), archive, Application.StartupPath, Application.ExecutablePath, settings.Language }),
                                    WorkingDirectory = Path.GetTempPath(),
                                    UseShellExecute = true
                                });
                                string appMessage = "Installing Mare YT Downloader " + appRelease.Tag + " and restarting…";
                                Ui(delegate
                                {
                                    SetUpdateStatus(appMessage);
                                    SetStatus(appMessage);
                                    AddLog(appMessage);
                                    Application.Exit();
                                });
                                return;
                            }
                        }
                        else messages.Add("Mare YT Downloader is up to date (v0.5.2).");
                    }
                    catch (Exception ex) { messages.Add("Mare YT Downloader: update check failed — " + ex.Message); }
                }

                string finalMessage = String.Join(Environment.NewLine, messages.Where(x => !String.IsNullOrWhiteSpace(x)).ToArray());
                bool didInstall = changed;
                Ui(delegate
                {
                    updateActive = false;
                    updateTarget = String.Empty;
                    SetUpdateStatus(finalMessage);
                    SetStatus(finalMessage);
                    AddLog(finalMessage);
                    if (didInstall) RefreshDiagnostics();
                    UpdateActionButtons();
                    StartNextDownload();
                });
            });
        }

        private string CheckYtDlpRelease(string channel, bool allowUpdate, out bool changed)
        {
            changed = false;
            Directory.CreateDirectory(toolsFolder);
            ReleaseAssetInfo latest = GetLatestRelease(channel);
            string current = File.Exists(ytDlpPath) ? GetYtDlpVersion() : String.Empty;
            bool isNewer = Core.IsNewerVersion(current, latest.Tag);
            bool channelMismatch = IsChannelMismatch(current, channel);
            if (!File.Exists(ytDlpPath) || ((isNewer || channelMismatch) && allowUpdate))
            {
                string staged = ytDlpPath + ".new";
                UpdateServices.DownloadAndVerify(latest, staged, delegate(int percent)
                {
                    ReportUpdateProgress("Downloading yt-dlp " + percent + "%…");
                });
                ProcessResult stagedVersion = RunProcess(staged, new List<string> { "--version" }, null, 15000);
                if (stagedVersion.ExitCode != 0 || String.IsNullOrWhiteSpace(stagedVersion.Output))
                    throw new InvalidOperationException("The downloaded yt-dlp file did not start correctly. " + FirstLine(stagedVersion.Error));
                UpdateServices.InstallYtDlpBinary(staged, toolsFolder);
                current = GetYtDlpVersion();
                changed = true;
                return "yt-dlp " + current + " installed or updated from the official " + ChannelName(channel) + " release (SHA-256 verified).";
            }
            if (isNewer || channelMismatch)
                return "yt-dlp update available: " + latest.Tag + " (" + ChannelName(channel) + "). Use Check / update now to install it.";
            return "yt-dlp is up to date (" + current + ", " + ChannelName(channel) + ").";
        }

        private ReleaseAssetInfo GetLatestRelease(string channel)
        {
            string repository = Core.ChannelRepository(channel);
            string url = "https://api.github.com/repos/" + repository + "/releases?per_page=1";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.UserAgent = "Mare-YT-Downloader/0.5.2";
            request.Accept = "application/vnd.github+json";
            request.Timeout = 45000;
            request.ReadWriteTimeout = 45000;
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string json = reader.ReadToEnd();
                var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
                var releases = serializer.DeserializeObject(json) as object[];
                if (releases == null || releases.Length == 0) throw new InvalidOperationException("GitHub did not return a published release.");
                var release = releases[0] as Dictionary<string, object>;
                if (release == null) throw new InvalidOperationException("The release response was not in the expected format.");
                return Core.ParseGitHubReleaseAsset(serializer.Serialize(release), "yt-dlp.exe");
            }
        }

        private string CheckManagedTool(string displayName, string apiUrl, string archiveName, string executableName,
            string manifestName, string customPath, bool allowUpdate, bool singleExecutable, out bool changed)
        {
            changed = false;
            string managedExecutable = Path.Combine(toolsFolder, executableName);
            string customExecutable = ResolveTool(executableName, customPath);
            if (!String.IsNullOrWhiteSpace(customPath) && File.Exists(customExecutable) && !SamePath(customExecutable, managedExecutable))
                return displayName + " is using the custom tool path; automatic management is skipped.";

            ReleaseAssetInfo latest = UpdateServices.GetLatestAsset(apiUrl, archiveName);
            bool installed = File.Exists(managedExecutable);
            string manifest = Path.Combine(toolsFolder, manifestName);
            string installedDigest = UpdateServices.ReadManifestDigest(manifest, "digest");
            bool updateAvailable = !installed || !String.Equals(installedDigest, latest.Sha256, StringComparison.OrdinalIgnoreCase);
            if (!updateAvailable) return displayName + " is up to date (" + latest.Tag + ").";
            if (installed && !allowUpdate)
                return displayName + " update available (" + latest.Tag + "). Use Check / update now to install it.";

            string archivePath = Path.Combine(toolsFolder, archiveName + ".download");
            ReportUpdateProgress("Preparing " + displayName + " " + latest.Tag + "…");
            try
            {
                UpdateServices.DownloadAndVerify(latest, archivePath, delegate(int percent)
                {
                    ReportUpdateProgress("Downloading " + displayName + " " + percent + "%…");
                });
                if (singleExecutable) UpdateServices.InstallDenoArchive(archivePath, toolsFolder);
                else UpdateServices.InstallFfmpegArchive(archivePath, toolsFolder);
                UpdateServices.SaveAssetManifest(manifest, latest);
                ValidateManagedTool(displayName, managedExecutable, singleExecutable);
                changed = true;
                return displayName + " " + latest.Tag + " installed or updated (SHA-256 verified).";
            }
            finally
            {
                try { if (File.Exists(archivePath)) File.Delete(archivePath); } catch { }
            }
        }

        private void ValidateManagedTool(string displayName, string executable, bool isDeno)
        {
            string argument = isDeno ? "--version" : "-version";
            ProcessResult result = RunProcess(executable, new List<string> { argument }, null, 20000);
            if (result.ExitCode != 0 || String.IsNullOrWhiteSpace(result.Output))
                throw new InvalidOperationException(displayName + " was installed but did not pass its version check. " + FirstLine(result.Error));
            if (!isDeno)
            {
                string ffprobe = Path.Combine(toolsFolder, "ffprobe.exe");
                ProcessResult probe = RunProcess(ffprobe, new List<string> { "-version" }, null, 20000);
                if (probe.ExitCode != 0 || String.IsNullOrWhiteSpace(probe.Output))
                    throw new InvalidOperationException("FFprobe was installed but did not pass its version check. " + FirstLine(probe.Error));
            }
        }

        private static bool SamePath(string first, string second)
        {
            try { return String.Equals(Path.GetFullPath(first), Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        private void ReportUpdateProgress(string message)
        {
            Ui(delegate
            {
                SetUpdateStatus(message);
                SetStatus(message);
            });
        }

        private string GetYtDlpVersion()
        {
            ProcessResult result = RunProcess(ytDlpPath, new List<string> { "--version" }, null, 15000);
            if (result.ExitCode != 0 || String.IsNullOrWhiteSpace(result.Output))
                throw new InvalidOperationException("The yt-dlp executable did not return a version. " + FirstLine(result.Error));
            return FirstLine(result.Output).Trim();
        }

        private void AddToolPathArguments(List<string> arguments)
        {
            string deno = ResolveTool("deno.exe", settings.DenoPath);
            if (!String.IsNullOrWhiteSpace(deno))
            {
                arguments.Add("--js-runtimes");
                arguments.Add("deno:" + deno);
            }
            string ffmpeg = ResolveTool("ffmpeg.exe", settings.FFmpegPath);
            if (!String.IsNullOrWhiteSpace(ffmpeg))
            {
                arguments.Add("--ffmpeg-location");
                arguments.Add(String.IsNullOrWhiteSpace(settings.FFmpegPath) ? Path.GetDirectoryName(ffmpeg) : settings.FFmpegPath.Trim());
            }
        }

        private static bool IsChannelMismatch(string version, string channel)
        {
            if (String.IsNullOrWhiteSpace(version)) return false;
            int components = Regex.Matches(version, @"\d+").Count;
            bool looksNightly = components >= 4;
            return String.Equals(channel, "nightly", StringComparison.OrdinalIgnoreCase) != looksNightly;
        }

        private static string ChannelName(string channel)
        {
            return String.Equals(channel, "nightly", StringComparison.OrdinalIgnoreCase) ? "Nightly" : "Stable";
        }

        private ProcessResult RunProcess(string executable, IList<string> arguments, Action<string, bool> lineHandler, int timeoutMs)
        {
            var result = new ProcessResult { Output = String.Empty, Error = String.Empty };
            var stdout = new StringBuilder();
            var stderr = new StringBuilder();
            var gate = new object();
            using (var process = new Process())
            {
                process.StartInfo = NewStartInfo(executable, arguments, true);
                process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data == null) return;
                    lock (gate) AppendBounded(stdout, e.Data + Environment.NewLine, 25000000);
                    if (lineHandler != null) lineHandler(e.Data, false);
                };
                process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data == null) return;
                    lock (gate) AppendBounded(stderr, e.Data + Environment.NewLine, 300000);
                    if (lineHandler != null) lineHandler(e.Data, true);
                };
                try
                {
                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    if (!process.WaitForExit(timeoutMs))
                    {
                        try { process.Kill(); } catch { }
                        result.ExitCode = -2;
                        result.Error = "The operation timed out.";
                    }
                    else
                    {
                        process.WaitForExit();
                        result.ExitCode = process.ExitCode;
                    }
                    lock (gate) { result.Output = stdout.ToString(); result.Error += stderr.ToString(); }
                }
                catch (Exception ex)
                {
                    result.ExitCode = -1;
                    result.Error += ex.Message;
                }
            }
            return result;
        }

        private static ProcessStartInfo NewStartInfo(string executable, IList<string> arguments, bool redirect)
        {
            return new ProcessStartInfo
            {
                FileName = executable,
                Arguments = Core.BuildArguments(arguments),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = redirect,
                RedirectStandardError = redirect,
                WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
        }

        private void RefreshDiagnostics()
        {
            if (ytdlpDiagnostic == null || IsDisposed) return;
            SetLocalizedText(ytdlpDiagnostic, "yt-dlp: checking…");
            SetLocalizedText(jsDiagnostic, "JavaScript runtime: checking…");
            SetLocalizedText(ffmpegDiagnostic, "FFmpeg: checking…");
            ThreadPool.QueueUserWorkItem(delegate
            {
                string yt = File.Exists(ytDlpPath) ? "yt-dlp " + SafeVersion(ytDlpPath, "--version") : T("yt-dlp not installed yet");
                string deno = ResolveTool("deno.exe", settings.DenoPath);
                string node = ResolveTool("node.exe", String.Empty);
                string bun = ResolveTool("bun.exe", String.Empty);
                string qjs = ResolveTool("qjs.exe", String.Empty);
                string js = "No supported JavaScript runtime detected";
                if (!String.IsNullOrWhiteSpace(deno)) js = "Deno • " + SafeVersion(deno, "--version").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                else if (!String.IsNullOrWhiteSpace(node)) js = "Node.js • " + SafeVersion(node, "--version");
                else if (!String.IsNullOrWhiteSpace(bun)) js = "Bun • " + SafeVersion(bun, "--version");
                else if (!String.IsNullOrWhiteSpace(qjs)) js = "QuickJS found";
                js += Environment.NewLine + "Deno 2.3+ recommended for YouTube; yt-dlp-ejs is bundled in the official exe.";
                string ffmpeg = ResolveTool("ffmpeg.exe", settings.FFmpegPath);
                string ffprobe = ResolveTool("ffprobe.exe", settings.FFmpegPath);
                string ffVersion = String.IsNullOrWhiteSpace(ffmpeg) ? String.Empty : FirstLine(SafeVersion(ffmpeg, "-version"));
                const string ffmpegVersionPrefix = "ffmpeg version ";
                if (ffVersion.StartsWith(ffmpegVersionPrefix, StringComparison.OrdinalIgnoreCase))
                    ffVersion = ffVersion.Substring(ffmpegVersionPrefix.Length).Split(' ')[0];
                string ff = String.IsNullOrWhiteSpace(ffmpeg)
                    ? "FFmpeg not detected • needed to merge separate audio and video"
                    : "FFmpeg • " + ffVersion + (String.IsNullOrWhiteSpace(ffprobe) ? " • ffprobe not found" : " • ffprobe available");
                Ui(delegate
                {
                    SetLocalizedText(ytdlpDiagnostic, yt);
                    SetLocalizedText(jsDiagnostic, js);
                    SetLocalizedText(ffmpegDiagnostic, ff);
                });
            });
        }

        private static string SafeVersion(string executable, string argument)
        {
            try
            {
                var result = RunStaticProcess(executable, argument);
                return FirstLine(String.IsNullOrWhiteSpace(result.Output) ? result.Error : result.Output);
            }
            catch (Exception ex) { return "version unavailable: " + ex.Message; }
        }

        private static ProcessResult RunStaticProcess(string executable, string argument)
        {
            var result = new ProcessResult { Output = String.Empty, Error = String.Empty };
            using (var process = new Process())
            {
                process.StartInfo = NewStartInfo(executable, new List<string> { argument }, true);
                var outBuilder = new StringBuilder();
                var errBuilder = new StringBuilder();
                process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e) { if (e.Data != null) outBuilder.AppendLine(e.Data); };
                process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e) { if (e.Data != null) errBuilder.AppendLine(e.Data); };
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                if (!process.WaitForExit(10000)) { try { process.Kill(); } catch { } throw new TimeoutException("Version check timed out."); }
                process.WaitForExit();
                result.ExitCode = process.ExitCode;
                result.Output = outBuilder.ToString();
                result.Error = errBuilder.ToString();
            }
            return result;
        }

        private string ResolveTool(string name, string custom)
        {
            if (!String.IsNullOrWhiteSpace(custom))
            {
                if (File.Exists(custom) && String.Equals(Path.GetFileName(custom), name, StringComparison.OrdinalIgnoreCase)) return custom;
                if (Directory.Exists(custom))
                {
                    string candidate = Path.Combine(custom, name);
                    if (File.Exists(candidate)) return candidate;
                }
                if (File.Exists(custom))
                {
                    string sibling = Path.Combine(Path.GetDirectoryName(custom), name);
                    if (File.Exists(sibling)) return sibling;
                }
            }
            string local = Path.Combine(toolsFolder, name);
            if (File.Exists(local)) return local;
            var path = Environment.GetEnvironmentVariable("PATH") ?? String.Empty;
            foreach (string folder in path.Split(Path.PathSeparator))
            {
                try
                {
                    string candidate = Path.Combine(folder.Trim('"'), name);
                    if (File.Exists(candidate)) return candidate;
                }
                catch { }
            }
            return String.Empty;
        }

        private void BrowseFolder()
        {
            using (var dialog = new FolderBrowserDialog { Description = T("Choose where downloaded videos and audio should be saved."), SelectedPath = folderBox.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) folderBox.Text = dialog.SelectedPath;
            }
        }

        private void BrowseExecutable(TextBox target, string name)
        {
            using (var dialog = new OpenFileDialog { Title = T("Choose ") + name, Filter = T("Executable files (*.exe)|*.exe|All files (*.*)|*.*"), FileName = name, CheckFileExists = true })
                if (dialog.ShowDialog(this) == DialogResult.OK) target.Text = dialog.FileName;
        }

        private void OpenDownloadFolder()
        {
            try
            {
                string folder = String.IsNullOrWhiteSpace(folderBox.Text) ? settings.DownloadFolder : folderBox.Text.Trim();
                Directory.CreateDirectory(folder);
                Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true });
            }
            catch (Exception ex) { ShowMessage("Could not open the download folder.\r\n\r\n" + ex.Message, "Folder error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
            catch (Exception ex) { ShowMessage(ex.Message, "Could not open the link", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ConfigureTray()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add(T("Open Mare YT Downloader"), null, delegate { ShowFromTray(); });
            trayMenu.Items.Add(T("Exit"), null, delegate { ExitFromTray(); });
            trayIcon = new NotifyIcon { Icon = appIcon, Text = T("Mare YT Downloader"), Visible = true, ContextMenuStrip = trayMenu };
            trayIcon.DoubleClick += delegate { ShowFromTray(); };
        }

        private static Icon LoadApplicationIcon()
        {
            try
            {
                var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icon != null) return icon;
            }
            catch { }
            return SystemIcons.Application;
        }

        private void ShowFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void ExitFromTray()
        {
            if (downloadActive)
            {
                var answer = ShowMessage("A download is active. Exit and cancel it?", "Download in progress", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes) return;
                if (activeJob != null) activeJob.CancelRequested = true;
                RequestProcessTreeKill(activeProcess);
            }
            closingFromTray = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (downloadActive && !closingFromTray)
            {
                e.Cancel = true;
                Hide();
                if (trayIcon != null) trayIcon.ShowBalloonTip(2500, T("Mare YT Downloader"), T("Downloads will continue. Double-click the tray icon to return."), ToolTipIcon.Info);
                return;
            }
            if (trayIcon != null) { trayIcon.Visible = false; trayIcon.Dispose(); }
            if (queueTimer != null) queueTimer.Stop();
            SaveSettings();
            base.OnFormClosing(e);
        }

        private string SelectedChannel()
        {
            return channelCombo != null && channelCombo.SelectedItem != null && channelCombo.SelectedItem.ToString().Equals("Nightly", StringComparison.OrdinalIgnoreCase) ? "nightly" : settings.Channel == "nightly" ? "nightly" : "stable";
        }

        private void SetStatus(string message)
        {
            if (statusLabel == null) return;
            string english = message;
            SetLocalizedText(statusLabel, message, TranslateLines(message));
            statusLabel.ForeColor = english.IndexOf("failed", StringComparison.OrdinalIgnoreCase) >= 0 || english.IndexOf("error", StringComparison.OrdinalIgnoreCase) >= 0 ? Color.FromArgb(255, 148, 148) : muted;
        }

        private void SetUpdateStatus(string message)
        {
            SetLocalizedText(updateLabel, message, TranslateLines(message));
        }

        private void AddLog(string message)
        {
            string translated = TranslateLines(message).Replace(Environment.NewLine, Environment.NewLine + "        ");
            AddRecentLog(DateTime.Now.ToString("HH:mm:ss") + "  " + translated);
        }

        private void AddRecentLog(string message)
        {
            if (String.IsNullOrWhiteSpace(message)) return;
            lock (logLock)
            {
                recentLog.Enqueue(message);
                while (recentLog.Count > 160) recentLog.Dequeue();
            }
            Ui(delegate
            {
                if (logBox == null) return;
                logBox.AppendText(message + Environment.NewLine);
                if (logBox.TextLength > 26000) logBox.Text = logBox.Text.Substring(logBox.TextLength - 18000);
                logBox.SelectionStart = logBox.TextLength;
                logBox.ScrollToCaret();
            });
        }

        private static void AppendBounded(StringBuilder target, string text, int max)
        {
            if (target.Length + text.Length > max) target.Remove(0, Math.Min(target.Length, target.Length + text.Length - max));
            target.Append(text);
        }

        private static string Tail(string text, int lines)
        {
            if (String.IsNullOrWhiteSpace(text)) return String.Empty;
            var parts = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return String.Join(Environment.NewLine, parts.Skip(Math.Max(0, parts.Length - lines)).ToArray());
        }

        private static string FirstLine(string text)
        {
            if (String.IsNullOrWhiteSpace(text)) return String.Empty;
            return text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? String.Empty;
        }

        private void Ui(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
    }
}
