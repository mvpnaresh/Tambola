namespace Tambola;

/// <summary>
/// Check a player's claim: pick their ticket and the prize, and see whether the numbers called so far
/// satisfy it. Valid claims can be awarded; each prize can only be awarded once.
/// </summary>
internal sealed class ClaimsForm : Form
{
    private readonly IReadOnlyList<Ticket> tickets;
    private readonly IReadOnlyList<int> called;
    private readonly IReadOnlySet<int> calledSet;
    private readonly PrizeLog prizes;

    private readonly NumericUpDown nudTicket = new() { Minimum = 1, Width = 70, Margin = new Padding(3, 7, 3, 3) };
    private readonly ComboBox cmbClaim = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Margin = new Padding(3, 6, 3, 3) };
    private readonly Button btnCheck = new() { Text = "Check claim", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
    private readonly Panel ticketHost = new() { Dock = DockStyle.Top, Height = 190, Padding = new Padding(8) };
    private readonly Label lblResult = new() { Dock = DockStyle.Top, AutoSize = false, Height = 110, Font = new Font("Segoe UI", 12f, FontStyle.Bold), Padding = new Padding(8) };
    private readonly Button btnAward = new() { Text = "Award prize", AutoSize = true, Padding = new Padding(12, 4, 12, 4), Enabled = false };
    private readonly ListBox lstAwards = new() { Dock = DockStyle.Fill, IntegralHeight = false };

    private ClaimResult? lastResult;
    private int lastTicketNumber;

    public ClaimsForm(IReadOnlyList<Ticket> tickets, IReadOnlyList<int> called, PrizeLog prizes)
    {
        this.tickets = tickets;
        this.called = called;
        this.prizes = prizes;
        calledSet = called.ToHashSet();

        Text = "Check a claim";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 640);
        MinimumSize = new Size(620, 560);

        nudTicket.Maximum = tickets.Count;
        foreach (ClaimType claim in Enum.GetValues<ClaimType>())
        {
            cmbClaim.Items.Add(new ClaimItem(claim));
        }

        cmbClaim.SelectedIndex = 0;

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        toolbar.Controls.Add(new Label { Text = "Ticket number:", AutoSize = true, Margin = new Padding(3, 10, 3, 0) });
        toolbar.Controls.Add(nudTicket);
        toolbar.Controls.Add(new Label { Text = "Claim:", AutoSize = true, Margin = new Padding(16, 10, 3, 0) });
        toolbar.Controls.Add(cmbClaim);
        toolbar.Controls.Add(btnCheck);
        toolbar.Controls.Add(btnAward);
        toolbar.Controls.Add(new Label
        {
            Text = $"{called.Count} number(s) called so far",
            AutoSize = true,
            Margin = new Padding(16, 10, 3, 0),
        });

        var awardsGroup = new GroupBox { Text = "Prizes awarded this game", Dock = DockStyle.Fill, Padding = new Padding(8) };
        awardsGroup.Controls.Add(lstAwards);

        // Added bottom-up so docking stacks them top-to-bottom: toolbar, ticket, result, then the awards list.
        Controls.Add(awardsGroup);
        Controls.Add(lblResult);
        Controls.Add(ticketHost);
        Controls.Add(toolbar);

        btnCheck.Click += (_, _) => CheckClaim();
        btnAward.Click += (_, _) => AwardPrize();
        AcceptButton = btnCheck;

        RefreshAwards();
        lblResult.Text = "Pick the player's ticket number and the prize they claim, then click Check claim.";
    }

    private ClaimType SelectedClaim => ((ClaimItem)cmbClaim.SelectedItem!).Claim;

    private void CheckClaim()
    {
        int ticketNumber = (int)nudTicket.Value;
        Ticket ticket = tickets[ticketNumber - 1];
        ClaimType claim = SelectedClaim;

        ClaimResult result = ClaimChecker.Check(ticket, claim, called);
        lastResult = result;
        lastTicketNumber = ticketNumber;

        // Show the ticket with the called numbers highlighted so the host can see what the player sees.
        foreach (Control old in ticketHost.Controls.Cast<Control>().ToList())
        {
            ticketHost.Controls.Remove(old);
            old.Dispose();
        }

        ticketHost.Controls.Add(new TicketControl(ticket) { MarkedNumbers = calledSet, Dock = DockStyle.Fill });

        lblResult.ForeColor = result.IsValid ? Color.ForestGreen : Color.Firebrick;
        lblResult.Text = Describe(ticketNumber, result);

        Award? winner = prizes.WinnerOf(claim);
        btnAward.Enabled = result.IsValid && winner is null;
        if (result.IsValid && winner is not null)
        {
            lblResult.Text += $"\n{claim.DisplayName()} was already awarded to Ticket {winner.TicketNumber}.";
        }
    }

    private static string Describe(int ticketNumber, ClaimResult result)
    {
        string prize = result.Claim.DisplayName();

        if (!result.IsValid)
        {
            string need = result.Claim == ClaimType.EarlyFive
                ? $"Only {result.MarkedOnTicket} of the ticket's numbers have been called; it needs {result.StillNeeded} more."
                : $"Still missing: {string.Join(", ", result.Missing)}.";

            return $"Ticket {ticketNumber}: {prize} is NOT valid.\n{need}";
        }

        string text = $"Ticket {ticketNumber}: {prize} is VALID.\n"
            + $"Completed by number {result.CompletedByNumber} (call {result.CompletedAfterCalls} of {result.TotalCalls}).";

        if (result.CallsSinceCompleted is > 0)
        {
            int late = result.CallsSinceCompleted.Value;
            text += $"\nNote: {late} number(s) were called after it was completed, so this may be a late claim.";
        }

        return text;
    }

    private void AwardPrize()
    {
        if (lastResult is not { IsValid: true })
        {
            return;
        }

        if (prizes.TryAward(lastResult.Claim, lastTicketNumber))
        {
            btnAward.Enabled = false;
            RefreshAwards();
            lblResult.Text += $"\nAwarded to Ticket {lastTicketNumber}.";
        }
    }

    private void RefreshAwards()
    {
        lstAwards.Items.Clear();
        foreach (Award award in prizes.Awards)
        {
            lstAwards.Items.Add($"{award.Claim.DisplayName()}  -  Ticket {award.TicketNumber}");
        }

        if (lstAwards.Items.Count == 0)
        {
            lstAwards.Items.Add("(none yet)");
        }
    }

    /// <summary>Shows a claim's friendly name in the drop-down.</summary>
    private sealed record ClaimItem(ClaimType Claim)
    {
        public override string ToString() => Claim.DisplayName();
    }
}
