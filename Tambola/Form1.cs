using System.Media;
using System.Speech.Synthesis;

namespace Tambola
{
    public partial class Form1 : Form
    {
        private readonly NumberDrawer drawer = new();
        private readonly Dictionary<int, Label> numberLabels = new();
        private SpeechSynthesizer? synthesizer;

        public Form1()
        {
            InitializeComponent();
            InitializeSpeech();
            GenerateGrid();
            ResetGame();
            FormClosed += (_, _) => synthesizer?.Dispose();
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
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    BackColor = Color.White,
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

            foreach (var label in numberLabels.Values)
            {
                label.BackColor = Color.White;
                label.ForeColor = Color.Black;
            }
        }

        private void btnDraw_Click(object? sender, EventArgs e) => DrawNextNumber();

        private void btnReset_Click(object? sender, EventArgs e) => ResetGame();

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

            Label label = numberLabels[drawn];
            label.BackColor = Color.Orange;
            label.ForeColor = Color.White;

            SystemSounds.Beep.Play(); // non-blocking, unlike Console.Beep
            synthesizer?.SpeakAsync($"Number {drawn}");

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
    }
}
