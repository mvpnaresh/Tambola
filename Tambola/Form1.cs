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
        private bool bigScreen;
        private FormBorderStyle borderStyleBeforeBigScreen;
        private FormWindowState windowStateBeforeBigScreen;
        private Font? gridFont;
        private Font? currentNumberFont;

        public Form1()
        {
            InitializeComponent();
            InitializeSpeech();
            GenerateGrid();
            ResetGame();
            ApplyTheme();
            UpdateTitle();

            panelGrid.SizeChanged += (_, _) => UpdateGridFont();
            lblCurrentNumber.SizeChanged += (_, _) => UpdateCurrentNumberFont();
            lblCurrentNumber.TextChanged += (_, _) => UpdateCurrentNumberFont();
            UpdateGridFont();
            UpdateCurrentNumberFont();

            FormClosed += (_, _) =>
            {
                synthesizer?.Dispose();
                gridFont?.Dispose();
                currentNumberFont?.Dispose();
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

        private void ResetGame()
        {
            drawer.Reset();
            synthesizer?.SpeakAsyncCancelAll();

            lblCurrentNumber.Text = "Ready!";
            btnDraw.Enabled = true;

            // Unchecking also stops the timer (see ChkAutoDraw_CheckedChanged).
            chkAutoDraw.Checked = false;

            foreach (var (number, label) in numberLabels)
            {
                StyleCell(number, label);
            }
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
            StyleCell(drawn, numberLabels[drawn]);

            if (!muted)
            {
                SystemSounds.Beep.Play(); // non-blocking, unlike Console.Beep
                synthesizer?.SpeakAsync($"Number {drawn}");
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
            SetFont(ref gridFont, size, FontStyle.Bold, "Segoe UI", numberLabels.Values);
        }

        private void UpdateCurrentNumberFont()
        {
            int chars = Math.Max(3, lblCurrentNumber.Text.Length);
            float size = Math.Min(lblCurrentNumber.Height * 0.5f, lblCurrentNumber.Width / (chars * 0.75f));
            SetFont(ref currentNumberFont, Math.Max(24f, size), FontStyle.Bold, "Segoe UI Black", [lblCurrentNumber]);
        }

        private bool updatingFonts;

        private void SetFont(ref Font? field, float pixelSize, FontStyle style, string family, IEnumerable<Label> targets)
        {
            // Changing a label's font triggers layout, which can raise SizeChanged and re-enter this
            // method mid-loop. A nested call would dispose a font the outer loop is still assigning.
            if (updatingFonts || (field is not null && Math.Abs(field.Size - pixelSize) < 0.5f))
            {
                return;
            }

            updatingFonts = true;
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
                updatingFonts = false;
            }
        }
    }
}
