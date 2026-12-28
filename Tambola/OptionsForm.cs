namespace Tambola;

/// <summary>Choose which prizes are played for, and whether the game is remembered between runs.</summary>
internal sealed class OptionsForm : Form
{
    private readonly CheckBox chkEarlyFive = new() { Text = "Early Five", AutoSize = true };
    private readonly CheckBox chkTopLine = new() { Text = "Top Line", AutoSize = true };
    private readonly CheckBox chkMiddleLine = new() { Text = "Middle Line", AutoSize = true };
    private readonly CheckBox chkBottomLine = new() { Text = "Bottom Line", AutoSize = true };
    private readonly CheckBox chkFourCorners = new() { Text = "Four Corners (first and last number of the top and bottom rows)", AutoSize = true };
    private readonly NumericUpDown nudFullHouses = new() { Minimum = 0, Maximum = PrizeSettings.MaxFullHouses, Width = 60 };
    private readonly CheckBox chkRemember = new() { Text = "Remember the tickets, called numbers and winners between runs", AutoSize = true };

    private readonly PrizeSettings prizes;

    /// <summary>The prize choices when OK was clicked.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public PrizeSettings Prizes => prizes;

    /// <summary>Whether to remember the game, when OK was clicked.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool RememberGame => chkRemember.Checked;

    public OptionsForm(PrizeSettings current, bool rememberGame)
    {
        prizes = current.Clone();

        Text = "Options";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        chkEarlyFive.Checked = prizes.EarlyFive;
        chkTopLine.Checked = prizes.TopLine;
        chkMiddleLine.Checked = prizes.MiddleLine;
        chkBottomLine.Checked = prizes.BottomLine;
        chkFourCorners.Checked = prizes.FourCorners;
        nudFullHouses.Value = prizes.FullHouseCount;
        chkRemember.Checked = rememberGame;

        var fullHouseRow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 6, 0, 6) };
        fullHouseRow.Controls.Add(new Label { Text = "Number of Full Houses (0 to 3):", AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
        fullHouseRow.Controls.Add(nudFullHouses);

        var prizesGroup = new GroupBox { Text = "Prizes to play for", AutoSize = true, Padding = new Padding(12, 6, 12, 8) };
        var prizesLayout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        prizesLayout.Controls.AddRange([chkEarlyFive, chkTopLine, chkMiddleLine, chkBottomLine, chkFourCorners, fullHouseRow]);
        prizesGroup.Controls.Add(prizesLayout);

        var hint = new Label
        {
            Text = "With more than one Full House they are awarded in order (1st, 2nd, 3rd), and one ticket can't win two of them.",
            AutoSize = true,
            MaximumSize = new Size(440, 0),
            ForeColor = SystemColors.GrayText,
        };

        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, AutoSize = true, Padding = new Padding(16, 4, 16, 4) };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, Padding = new Padding(16, 4, 16, 4) };
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
        buttons.Controls.Add(btnCancel);
        buttons.Controls.Add(btnOk);

        var root = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(14),
        };
        root.Controls.AddRange([prizesGroup, hint, chkRemember, buttons]);
        chkRemember.Margin = new Padding(3, 10, 3, 6);
        Controls.Add(root);

        AcceptButton = btnOk;
        CancelButton = btnCancel;

        btnOk.Click += (_, _) => CollectChoices();
    }

    private void CollectChoices()
    {
        prizes.EarlyFive = chkEarlyFive.Checked;
        prizes.TopLine = chkTopLine.Checked;
        prizes.MiddleLine = chkMiddleLine.Checked;
        prizes.BottomLine = chkBottomLine.Checked;
        prizes.FourCorners = chkFourCorners.Checked;
        prizes.FullHouseCount = (int)nudFullHouses.Value;
    }
}
