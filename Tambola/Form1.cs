using System.Speech.Synthesis;

namespace Tambola
{
    public partial class Form1 : Form
    {
        private List<int> numbers;
        private Random rng = new Random();
        private Dictionary<int, Label> numberLabels = new Dictionary<int, Label>();
        private bool autoDrawEnabled = false;
        private FlowLayoutPanel panelGrid = new FlowLayoutPanel();
        private SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        public Form1()
        {
            synthesizer.Rate = 1;  // -10 (slow) to 10 (fast)
            synthesizer.Volume = 100;  // 0 to 100
            synthesizer.SelectVoiceByHints(VoiceGender.Male);
            InitializeComponent();
            GenerateGrid();
            SetupForm();
            ResetGame();
        }

        private void SetupForm()
        {
            this.Text = "Tambola Grid";
            this.Size = new Size(800, 800);

            panelGrid.Width = 1000;
            panelGrid.Height = 900;
            panelGrid.Location = new Point(25, 100);
            panelGrid.BackColor = Color.LightGray;
            panelGrid.AutoScroll = true;
            panelGrid.WrapContents = true;
            panelGrid.FlowDirection = FlowDirection.LeftToRight;

            this.Controls.Add(panelGrid);
        }

        private void GenerateGrid()
        {
            panelGrid.Controls.Clear();
            numberLabels.Clear();


            int labelSize = 95;

            for (int i = 1; i <= 90; i++)
            {
                Label lbl = new Label
                {
                    Text = i.ToString(),
                    Width = labelSize,
                    Height = labelSize,
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    BackColor = Color.White,
                    Margin = new Padding(2)
                };

                panelGrid.Controls.Add(lbl);
                numberLabels[i] = lbl;
            }
        }

        private void ResetGame()
        {
            numbers = Enumerable.Range(1, 90).ToList();
            Shuffle(numbers);

            lblCurrentNumber.Text = "Ready!";
            btnDraw.Enabled = true;

            // Stop auto-draw and uncheck it
            autoDrawTimer.Stop();
            chkAutoDraw.Checked = false;


            foreach (var label in numberLabels.Values)
            {
                label.BackColor = Color.White;
                label.ForeColor = Color.Black;
            }
        }

        private void Shuffle(List<int> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            DrawNextNumber();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void AutoDrawTimer_Tick(object sender, EventArgs e)
        {
            DrawNextNumber();
        }

        private void ChkAutoDraw_CheckedChanged(object sender, EventArgs e)
        {
            autoDrawEnabled = chkAutoDraw.Checked;
            autoDrawTimer.Enabled = autoDrawEnabled;

            if (autoDrawEnabled && numbers.Count == 0)
            {
                chkAutoDraw.Checked = false;
            }
        }

        private void DrawNextNumber()
        {
            if (numbers.Count == 0)
            {
                lblCurrentNumber.Text = "Done!";
                btnDraw.Enabled = false;
                autoDrawTimer.Stop();
                chkAutoDraw.Checked = false;
                return;
            }

            int drawn = numbers[0];
            numbers.RemoveAt(0);

            lblCurrentNumber.Text = drawn.ToString();

            if (numberLabels.ContainsKey(drawn))
            {
                numberLabels[drawn].BackColor = Color.Orange;
                numberLabels[drawn].ForeColor = Color.White;
            }

            PlaySound(drawn);
            SpeakNumber(drawn);
        }

        private void PlaySound(int number)
        {
            Console.Beep(800, 200); // frequency, duration in ms
        }

        private void SpeakNumber(int number)
        {
            synthesizer.SpeakAsync($"Number {number}");
        }

       
    }
}

