using System.Diagnostics;
using System.Text;

namespace Tambola;

/// <summary>Generate Tambola tickets, look at them, and export them as a printable page.</summary>
internal sealed class TicketsForm : Form
{
    private readonly NumericUpDown nudCount = new()
    {
        Minimum = 1,
        Maximum = 600,
        Value = 6,
        Width = 70,
        Margin = new Padding(3, 7, 3, 3),
    };

    private readonly Button btnGenerate = new() { Text = "Generate", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
    private readonly Button btnExport = new() { Text = "Export for printing...", AutoSize = true, Padding = new Padding(12, 4, 12, 4), Enabled = false };
    private readonly Label lblInfo = new() { AutoSize = true, Margin = new Padding(16, 10, 3, 0) };
    private readonly FlowLayoutPanel ticketsPanel = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.LightGray };

    private IReadOnlyList<Ticket> tickets;

    /// <summary>The tickets shown when the window was closed (the same list if nothing was generated).</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<Ticket> Tickets => tickets;

    /// <param name="existing">Tickets generated earlier; they are shown straight away so they aren't lost.</param>
    public TicketsForm(IReadOnlyList<Ticket> existing)
    {
        tickets = existing;

        Text = "Tambola tickets";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1040, 720);
        MinimumSize = new Size(560, 400);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        toolbar.Controls.Add(new Label { Text = "Number of tickets:", AutoSize = true, Margin = new Padding(3, 10, 3, 0) });
        toolbar.Controls.Add(nudCount);
        toolbar.Controls.Add(btnGenerate);
        toolbar.Controls.Add(btnExport);
        toolbar.Controls.Add(lblInfo);

        Controls.Add(ticketsPanel);
        Controls.Add(toolbar);

        btnGenerate.Click += (_, _) => GenerateTickets();
        btnExport.Click += (_, _) => ExportTickets();
        AcceptButton = btnGenerate;

        lblInfo.Text = "Tickets come in sets of 6 that use every number 1-90 exactly once.";

        if (tickets.Count > 0)
        {
            nudCount.Value = Math.Clamp(tickets.Count, (int)nudCount.Minimum, (int)nudCount.Maximum);
            DisplayTickets();
        }
    }

    private void GenerateTickets()
    {
        tickets = new TicketGenerator().Generate((int)nudCount.Value);
        DisplayTickets();
    }

    private void DisplayTickets()
    {
        ticketsPanel.SuspendLayout();
        foreach (Control old in ticketsPanel.Controls.Cast<Control>().ToList())
        {
            ticketsPanel.Controls.Remove(old);
            old.Dispose();
        }

        foreach (Ticket ticket in tickets)
        {
            ticketsPanel.Controls.Add(new TicketControl(ticket));
        }

        ticketsPanel.ResumeLayout(true);
        ticketsPanel.AutoScrollPosition = Point.Empty;

        int fullSets = tickets.Count / TicketGenerator.TicketsPerSet;
        int remainder = tickets.Count % TicketGenerator.TicketsPerSet;
        lblInfo.Text = $"{tickets.Count} tickets: {fullSets} full set(s) of 6"
            + (remainder > 0 ? $" + {remainder} from one more set" : string.Empty)
            + ". Each full set uses every number 1-90 once.";

        btnExport.Enabled = true;
    }

    private void ExportTickets()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Export tickets",
            Filter = "Web page (*.html)|*.html",
            FileName = "tambola-tickets.html",
            DefaultExt = "html",
            AddExtension = true,
            OverwritePrompt = true,
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, TicketHtml.Render(tickets, "Tambola tickets"), Encoding.UTF8);

            // Opens in the default browser; print from there (Ctrl+P), or "Save as PDF".
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(this, $"Could not export the tickets:\n{ex.Message}", "Export failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
