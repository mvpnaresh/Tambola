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
        private bool bigScreen;
        private FormBorderStyle borderStyleBeforeBigScreen;
        private FormWindowState windowStateBeforeBigScreen;
        private const int RecentCount = 5;

        private readonly List<Label> recentLabels = new();
        private Font? gridFont;
        private Font? currentNumberFont;
        private Font? recentFont;
        private Font? phraseFont;

        public Form1()
        {
            InitializeComponent();
            InitializeSpeech();
            GenerateGrid();
            GenerateRecentStrip();
            ResetGame();
            ApplyTheme();
            UpdateTitle();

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

            FormClosed += (_, _) =>
            {
                synthesizer?.Dispose();
                gridFont?.Dispose();
                currentNumberFont?.Dispose();
                recentFont?.Dispose();
                phraseFont?.Dispose();
            };
            Shown += async (_, _) => await UpdateService.CheckForUpdatesAsync(this);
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
            synthesizer?.SpeakAsyncCancelAll();

            lblCurrentNumber.Text = "Ready!";
            lblPhrase.Text = string.Empty;
            btnDraw.Enabled = true;

            // Unchecking also stops the timer (see ChkAutoDraw_CheckedChanged).
            chkAutoDraw.Checked = false;

            foreach (var (number, label) in numberLabels)
            {
                StyleCell(number, label);
            }

            UpdateRecentStrip();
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

        private void AutoDrawTimer_Tick(object? sender, EventArgs e) => DrawNextNumber();

        private void ChkAutoDraw_CheckedChanged(object? sender, EventArgs e)
        {
            autoDrawTimer.Enabled = chkAutoDraw.Checked && !drawer.IsFinished;
        }

        private void NudInterval_ValueChanged(object? sender, EventArgs e)
        {
            autoDrawTimer.Interval = (int)nudInterval.Value * 1000;
        }

        private void DrawNextNumber()
        {
            if (!drawer.TryDraw(out int drawn))
            {
                FinishGame();
                return;
            }

            lblCurrentNumber.Text = drawn.ToString();
            string? phrase = phrasesEnabled ? NumberCalls.Phrase(drawn) : null;
            lblPhrase.Text = phrase ?? string.Empty;
            StyleCell(drawn, numberLabels[drawn]);
            UpdateRecentStrip();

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
            btnDraw.Enabled = false;
            chkAutoDraw.Checked = false;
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
                    return true;

                case Keys.P:
                    phrasesEnabled = !phrasesEnabled;
                    // Show or hide the phrase for the number already on screen.
                    lblPhrase.Text = phrasesEnabled && int.TryParse(lblCurrentNumber.Text, out int current)
                        ? NumberCalls.Phrase(current) ?? string.Empty
                        : string.Empty;
                    return true;

                case Keys.M:
                    muted = !muted;
                    if (muted)
                    {
                        synthesizer?.SpeakAsyncCancelAll();
                    }
                    UpdateTitle();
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

        private void UpdateTitle() => Text = muted ? "Tambola (muted)" : "Tambola";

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
