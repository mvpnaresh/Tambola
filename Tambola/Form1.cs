using System.Media;
using System.Speech.Synthesis;

namespace Tambola
{
    public partial class Form1 : Form
    {
        private readonly NumberDrawer drawer = new();
        private readonly Dictionary<int, Label> numberLabels = new();
        private SpeechSynthesizer? synthesizer;

        private bool darkTheme;
        private bool muted;
        private bool phrasesEnabled = true;
        private bool paused;
        private bool bigScreen;
        private FormBorderStyle borderStyleBeforeBigScreen;
        private FormWindowState windowStateBeforeBigScreen;
        private const int RecentCount = 5;

        // Tickets generated in the Tickets window stay available for claim checking until replaced.
        private IReadOnlyList<Ticket> tickets = [];
        private readonly PrizeLog prizes = new();

        // Saved between runs: preferences always, and the game itself when "remember" is on.
        private readonly GameStorage storage = new();
        private AppSettings settings = new();
        private bool initialized; // saving is off until startup (including restoring a saved game) is done
        private bool resumed;     // true after restoring a saved game, until the next action

        private readonly List<Label> recentLabels = new();
        private Font? gridFont;
        private Font? currentNumberFont;
        private Font? recentFont;
        private Font? phraseFont;

        public Form1()
        {
            InitializeComponent();
            LoadSettings();
            InitializeSpeech();
            GenerateGrid();
            GenerateRecentStrip();
            ResetGame();
            ApplyTheme();
            UpdateTitle();
            RestoreSavedGame();

            panelGrid.SizeChanged += (_, _) => UpdateGridFont();
            lblCurrentNumber.SizeChanged += (_, _) => UpdateCurrentNumberFont();
            lblCurrentNumber.TextChanged += (_, _) => UpdateCurrentNumberFont();
            tlpRecent.SizeChanged += (_, _) => UpdateRecentFont();
            lblPhrase.SizeChanged += (_, _) => UpdatePhraseFont();
            lblPhrase.TextChanged += (_, _) => UpdatePhraseFont();
            UpdateGridFont();
            UpdateCurrentNumberFont();
            UpdateRecentFont();
            UpdatePhraseFont();

            initialized = true;

            FormClosed += (_, _) =>
            {
                SaveGame();
                synthesizer?.Dispose();
                gridFont?.Dispose();
                currentNumberFont?.Dispose();
                recentFont?.Dispose();
                phraseFont?.Dispose();
            };
            Shown += async (_, _) => await UpdateService.CheckForUpdatesAsync(this);
        }

        // ----- Saving and loading -----

        private void LoadSettings()
        {
            settings = storage.LoadSettings();
            darkTheme = settings.DarkTheme;
            muted = settings.Muted;
            phrasesEnabled = settings.PhrasesEnabled;
            nudInterval.Value = Math.Clamp(settings.AutoDrawSeconds, (int)nudInterval.Minimum, (int)nudInterval.Maximum);
        }

        /// <summary>Remembers the preferences (theme, mute, phrases, interval, prizes). Best effort.</summary>
        private void SaveSettings()
        {
            if (!initialized)
            {
                return;
            }

            settings.DarkTheme = darkTheme;
            settings.Muted = muted;
            settings.PhrasesEnabled = phrasesEnabled;
            settings.AutoDrawSeconds = (int)nudInterval.Value;

            try
            {
                storage.SaveSettings(settings);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Not being able to save preferences must never get in the way of a game.
            }
        }

        /// <summary>Saves the tickets, called numbers and winners if "remember" is on. Best effort.</summary>
        private void SaveGame()
        {
            if (!initialized || !settings.RememberGame)
            {
                return;
            }

            try
            {
                storage.SaveGame(SavedGame.From(tickets, drawer.Drawn, prizes));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Same as above: keep playing even if the disk is full or read-only.
            }
        }

        /// <summary>Carries on a game saved by an earlier run, if there is a valid one.</summary>
        private void RestoreSavedGame()
        {
            if (!settings.RememberGame || storage.LoadGame() is not { } saved)
            {
                return;
            }

            if (!saved.TryRestore(out IReadOnlyList<Ticket> savedTickets, out IReadOnlyList<int> savedDrawn, out IReadOnlyList<Award> savedAwards)
                || (savedTickets.Count == 0 && savedDrawn.Count == 0))
            {
                return;
            }

            if (!drawer.Restore(savedDrawn))
            {
                return;
            }

            tickets = savedTickets;
            prizes.Restore(savedAwards);

            lblCurrentNumber.Text = drawer.Drawn.Count > 0 ? drawer.Drawn[^1].ToString() : "Ready!";
            RefreshPhrase();
            foreach (var (number, label) in numberLabels)
            {
                StyleCell(number, label);
            }

            UpdateRecentStrip();
            UpdateControls();

            resumed = drawer.Drawn.Count > 0 || tickets.Count > 0;
            UpdateTitle();
        }

        /// <summary>Opens the options window. Auto-draw is held while it is open.</summary>
        private void ShowOptions()
        {
            autoDrawTimer.Enabled = false;
            try
            {
                using var form = new OptionsForm(settings.Prizes, settings.RememberGame);
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                bool wasRemembering = settings.RememberGame;
                settings.Prizes = form.Prizes;
                settings.RememberGame = form.RememberGame;
                SaveSettings();

                if (wasRemembering && !settings.RememberGame)
                {
                    TryDeleteSavedGame(); // "forget" means forget: don't leave the old game on disk
                }
                else if (!wasRemembering && settings.RememberGame)
                {
                    SaveGame();
                }
            }
            finally
            {
                UpdateControls();
            }
        }

        private void TryDeleteSavedGame()
        {
            try
            {
                storage.DeleteGame();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Nothing more to do; it will simply be overwritten next time.
            }
        }

        private void InitializeSpeech()
        {
            // Speech needs an installed voice; the game still works silently without one.
            try
            {
                synthesizer = new SpeechSynthesizer { Rate = 1, Volume = 100 };
                synthesizer.SelectVoiceByHints(VoiceGender.Male);
            }
            catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException)
            {
                synthesizer?.Dispose();
                synthesizer = null;
            }
        }

        private void GenerateGrid()
        {
            panelGrid.Controls.Clear();
            numberLabels.Clear();

            for (int i = 1; i <= NumberDrawer.MaxNumber; i++)
            {
                var lbl = new Label
                {
                    Text = i.ToString(),
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(2)
                };

                panelGrid.Controls.Add(lbl);
                numberLabels[i] = lbl;
            }
        }

        private void GenerateRecentStrip()
        {
            tlpRecent.Controls.Clear();
            recentLabels.Clear();

            for (int i = 0; i < RecentCount; i++)
            {
                var lbl = new Label
                {
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(2)
                };

                tlpRecent.Controls.Add(lbl, i, 0);
                recentLabels.Add(lbl);
            }
        }

        /// <summary>Shows the numbers drawn before the current one, most recent first.</summary>
        private void UpdateRecentStrip()
        {
            IReadOnlyList<int> previous = drawer.Previous(RecentCount);

            for (int i = 0; i < recentLabels.Count; i++)
            {
                Label label = recentLabels[i];
                bool filled = i < previous.Count;

                label.Text = filled ? previous[i].ToString() : string.Empty;
                label.BackColor = filled ? Color.Orange : EmptyCellColor();
                label.ForeColor = filled ? Color.White : ForeColor;
            }
        }

        private Color EmptyCellColor() => darkTheme ? Color.FromArgb(52, 52, 60) : Color.White;

        private void ResetGame()
        {
            drawer.Reset();
            prizes.Clear(); // a new game starts with no prizes won
            paused = false;
            resumed = false;
            synthesizer?.SpeakAsyncCancelAll();

            lblCurrentNumber.Text = "Ready!";
            RefreshPhrase();

            // Unchecking also stops the timer (see ChkAutoDraw_CheckedChanged).
            chkAutoDraw.Checked = false;

            foreach (var (number, label) in numberLabels)
            {
                StyleCell(number, label);
            }

            UpdateRecentStrip();
            UpdateControls();
            UpdateTitle();
            SaveGame();
        }

        /// <summary>Enables or disables buttons and the auto-draw timer to match the game state.</summary>
        private void UpdateControls()
        {
            btnDraw.Enabled = !paused && !drawer.IsFinished;
            btnUndo.Enabled = drawer.Drawn.Count > 0;
            btnPause.Text = paused ? "Resume" : "Pause";
            autoDrawTimer.Enabled = chkAutoDraw.Checked && !paused && !drawer.IsFinished;
        }

        /// <summary>Shows "PAUSED" while paused, otherwise the called-out phrase for the current number.</summary>
        private void RefreshPhrase()
        {
            if (paused)
            {
                lblPhrase.Text = "PAUSED";
                return;
            }

            lblPhrase.Text = phrasesEnabled && int.TryParse(lblCurrentNumber.Text, out int current)
                ? NumberCalls.Phrase(current) ?? string.Empty
                : string.Empty;
        }

        /// <summary>Freezes the whole game (manual draws and auto-draw), e.g. while checking a claim.</summary>
        private void TogglePause()
        {
            paused = !paused;
            if (paused)
            {
                synthesizer?.SpeakAsyncCancelAll();
            }

            RefreshPhrase();
            UpdateControls();
            UpdateTitle();
        }

        /// <summary>Takes back the latest draw (e.g. an accidental click) and shows the previous state.</summary>
        private void UndoLastDraw()
        {
            if (!drawer.Undo(out int undone))
            {
                return;
            }

            synthesizer?.SpeakAsyncCancelAll();

            lblCurrentNumber.Text = drawer.Drawn.Count > 0 ? drawer.Drawn[^1].ToString() : "Ready!";
            StyleCell(undone, numberLabels[undone]);
            UpdateRecentStrip();
            RefreshPhrase();
            UpdateControls();
            SaveGame();
        }

        /// <summary>Resets after confirming, so a stray key press can't wipe a game in progress.</summary>
        private void RequestReset()
        {
            if (drawer.Drawn.Count > 0)
            {
                var answer = MessageBox.Show(
                    this,
                    "Start a new game? The current game will be lost.",
                    "Reset game",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            ResetGame();
        }

        private void btnDraw_Click(object? sender, EventArgs e) => DrawNextNumber();

        private void btnReset_Click(object? sender, EventArgs e) => RequestReset();

        private void btnUndo_Click(object? sender, EventArgs e) => UndoLastDraw();

        private void btnPause_Click(object? sender, EventArgs e) => TogglePause();

        private void btnTickets_Click(object? sender, EventArgs e) => ShowTickets();

        private void btnClaims_Click(object? sender, EventArgs e) => ShowClaims();

        /// <summary>Opens the ticket generator. Auto-draw is held while it is open, so no numbers are called unseen.</summary>
        private void ShowTickets()
        {
            autoDrawTimer.Enabled = false;
            try
            {
                using var form = new TicketsForm(tickets);
                form.ShowDialog(this);

                if (!ReferenceEquals(form.Tickets, tickets))
                {
                    tickets = form.Tickets;
                    prizes.Clear(); // prizes were awarded to the old tickets
                    SaveGame();
                }
            }
            finally
            {
                UpdateControls();
            }
        }

        /// <summary>Opens the claim checker. Auto-draw is held while it is open, so the called numbers can't change mid-check.</summary>
        private void ShowClaims()
        {
            if (tickets.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "There are no tickets to check yet. Generate some first (Tickets... or the T key).",
                    "Check a claim",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (settings.Prizes.Prizes().Count == 0)
            {
                MessageBox.Show(
                    this,
                    "No prizes are switched on. Choose some in Options (the O key).",
                    "Check a claim",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            autoDrawTimer.Enabled = false;
            try
            {
                using var form = new ClaimsForm(tickets, drawer.Drawn.ToList(), prizes, settings.Prizes);
                form.ShowDialog(this);
            }
            finally
            {
                UpdateControls();
                SaveGame(); // a prize may have been awarded
            }
        }

        private void AutoDrawTimer_Tick(object? sender, EventArgs e) => DrawNextNumber();

        private void ChkAutoDraw_CheckedChanged(object? sender, EventArgs e) => UpdateControls();

        private void NudInterval_ValueChanged(object? sender, EventArgs e)
        {
            autoDrawTimer.Interval = (int)nudInterval.Value * 1000;
            SaveSettings();
        }

        private void btnOptions_Click(object? sender, EventArgs e) => ShowOptions();

        private void DrawNextNumber()
        {
            if (paused)
            {
                return;
            }

            if (!drawer.TryDraw(out int drawn))
            {
                FinishGame();
                return;
            }

            lblCurrentNumber.Text = drawn.ToString();
            RefreshPhrase();
            string? phrase = phrasesEnabled ? NumberCalls.Phrase(drawn) : null;
            StyleCell(drawn, numberLabels[drawn]);
            UpdateRecentStrip();
            UpdateControls();

            if (resumed)
            {
                resumed = false;
                UpdateTitle();
            }

            SaveGame();

            if (!muted)
            {
                SystemSounds.Beep.Play(); // non-blocking, unlike Console.Beep
                // Traditional style: "Two little ducks, 22".
                synthesizer?.SpeakAsync(phrase is null ? $"Number {drawn}" : $"{phrase}, {drawn}");
            }

            if (drawer.IsFinished)
            {
                FinishGame();
            }
        }

        private void FinishGame()
        {
            chkAutoDraw.Checked = false;
            UpdateControls();
        }

        // ----- Keyboard shortcuts -----

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Handled here (not KeyDown) so shortcuts work whichever control has focus.
            switch (keyData)
            {
                case Keys.Space:
                    if (btnDraw.Enabled)
                    {
                        DrawNextNumber();
                    }
                    return true;

                case Keys.A:
                    if (!drawer.IsFinished)
                    {
                        chkAutoDraw.Checked = !chkAutoDraw.Checked;
                    }
                    return true;

                case Keys.R:
                    RequestReset();
                    return true;

                case Keys.D:
                    darkTheme = !darkTheme;
                    ApplyTheme();
                    SaveSettings();
                    return true;

                case Keys.U:
                    UndoLastDraw();
                    return true;

                case Keys.H:
                    TogglePause();
                    return true;

                case Keys.P:
                    phrasesEnabled = !phrasesEnabled;
                    RefreshPhrase(); // show or hide the phrase for the number already on screen
                    SaveSettings();
                    return true;

                case Keys.T:
                    ShowTickets();
                    return true;

                case Keys.C:
                    ShowClaims();
                    return true;

                case Keys.M:
                    muted = !muted;
                    if (muted)
                    {
                        synthesizer?.SpeakAsyncCancelAll();
                    }
                    UpdateTitle();
                    SaveSettings();
                    return true;

                case Keys.O:
                    ShowOptions();
                    return true;

                case Keys.F11:
                    SetBigScreen(!bigScreen);
                    return true;

                case Keys.Escape when bigScreen:
                    SetBigScreen(false);
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateTitle()
        {
            var flags = new List<string>();
            if (paused)
            {
                flags.Add("paused");
            }

            if (muted)
            {
                flags.Add("muted");
            }

            if (resumed)
            {
                flags.Add("resumed saved game");
            }

            Text = flags.Count == 0 ? "Tambola" : $"Tambola ({string.Join(", ", flags)})";
        }

        // ----- Big-screen mode -----

        /// <summary>Borderless fullscreen with the toolbar hidden, for projectors and TVs.</summary>
        private void SetBigScreen(bool enable)
        {
            if (enable == bigScreen)
            {
                return;
            }

            bigScreen = enable;
            SuspendLayout();

            if (enable)
            {
                borderStyleBeforeBigScreen = FormBorderStyle;
                windowStateBeforeBigScreen = WindowState;

                // Go through Normal first, otherwise a maximized form keeps the taskbar visible.
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = borderStyleBeforeBigScreen;
                WindowState = windowStateBeforeBigScreen;
            }

            toolbar.Visible = !enable;
            ResumeLayout(true);
        }

        // ----- Theme and scaling -----

        private void ApplyTheme()
        {
            Color back = darkTheme ? Color.FromArgb(24, 24, 28) : SystemColors.Control;
            Color fore = darkTheme ? Color.Gainsboro : SystemColors.ControlText;

            BackColor = back;
            ForeColor = fore;
            tlpMain.BackColor = back;
            panelGrid.BackColor = darkTheme ? Color.FromArgb(40, 40, 46) : Color.LightGray;
            lblCurrentNumber.ForeColor = darkTheme ? Color.Orange : SystemColors.MenuHighlight;

            foreach (var (number, label) in numberLabels)
            {
                StyleCell(number, label);
            }

            UpdateRecentStrip();
        }

        private void StyleCell(int number, Label label)
        {
            if (drawer.Drawn.Contains(number))
            {
                label.BackColor = Color.Orange;
                label.ForeColor = Color.White;
            }
            else if (darkTheme)
            {
                label.BackColor = Color.FromArgb(52, 52, 60);
                label.ForeColor = Color.Gainsboro;
            }
            else
            {
                label.BackColor = Color.White;
                label.ForeColor = Color.Black;
            }
        }

        private void UpdateGridFont()
        {
            float cell = Math.Min(panelGrid.Width / 10f, panelGrid.Height / 9f);
            float size = Math.Max(10f, cell * 0.38f);
            SetFont("grid", ref gridFont, size, FontStyle.Bold, "Segoe UI", numberLabels.Values);
        }

        private void UpdateRecentFont()
        {
            float cell = Math.Min(tlpRecent.Width / (float)RecentCount, tlpRecent.Height);
            float size = Math.Max(10f, cell * 0.45f);
            SetFont("recent", ref recentFont, size, FontStyle.Bold, "Segoe UI", recentLabels);
        }

        private void UpdatePhraseFont()
        {
            // Longest phrases are ~20 chars; size to the label height but never overflow its width.
            int chars = Math.Max(14, lblPhrase.Text.Length);
            float size = Math.Min(lblPhrase.Height * 0.55f, lblPhrase.Width / (chars * 0.5f));
            SetFont("phrase", ref phraseFont, Math.Max(12f, size), FontStyle.Italic, "Segoe UI", [lblPhrase]);
        }

        private void UpdateCurrentNumberFont()
        {
            int chars = Math.Max(3, lblCurrentNumber.Text.Length);
            float size = Math.Min(lblCurrentNumber.Height * 0.5f, lblCurrentNumber.Width / (chars * 0.75f));
            SetFont("current", ref currentNumberFont, Math.Max(24f, size), FontStyle.Bold, "Segoe UI Black", [lblCurrentNumber]);
        }

        private readonly HashSet<string> fontsBeingUpdated = new();

        private void SetFont(string key, ref Font? field, float pixelSize, FontStyle style, string family, IEnumerable<Label> targets)
        {
            // Changing a label's font triggers layout, which can raise SizeChanged and re-enter this
            // method for the same font mid-loop. A nested call would dispose a font the outer loop is
            // still assigning. The guard is per font so different fonts can still update independently.
            if (fontsBeingUpdated.Contains(key) || (field is not null && Math.Abs(field.Size - pixelSize) < 0.5f))
            {
                return;
            }

            fontsBeingUpdated.Add(key);
            try
            {
                var oldFont = field;
                var newFont = new Font(family, pixelSize, style, GraphicsUnit.Pixel);
                field = newFont;

                foreach (var label in targets)
                {
                    label.Font = newFont;
                }

                oldFont?.Dispose(); // only after no label references it
            }
            finally
            {
                fontsBeingUpdated.Remove(key);
            }
        }
    }
}
