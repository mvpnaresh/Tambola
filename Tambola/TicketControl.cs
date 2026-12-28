namespace Tambola;

/// <summary>Draws one Tambola ticket: a title and a 3x9 grid with blanks shaded.</summary>
internal sealed class TicketControl : Control
{
    private readonly Ticket ticket;

    public TicketControl(Ticket ticket)
    {
        this.ticket = ticket;
        DoubleBuffered = true;
        Size = new Size(470, 150);
        Margin = new Padding(8);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.Clear(Color.White);

        const int titleHeight = 24;
        var grid = new RectangleF(1, titleHeight, Width - 3, Height - titleHeight - 2);
        float cellWidth = grid.Width / Ticket.ColumnCount;
        float cellHeight = grid.Height / Ticket.RowCount;

        using var titleFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        using var numberFont = new Font("Segoe UI", Math.Min(cellWidth, cellHeight) * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var blankBrush = new SolidBrush(Color.FromArgb(217, 217, 217));
        using var gridPen = new Pen(Color.FromArgb(85, 85, 85));
        using var framePen = new Pen(Color.FromArgb(51, 51, 51), 2f);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        g.DrawString($"Ticket {ticket.Number}", titleFont, Brushes.Black, 2, 2);

        for (int r = 0; r < Ticket.RowCount; r++)
        {
            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                var cell = new RectangleF(grid.X + c * cellWidth, grid.Y + r * cellHeight, cellWidth, cellHeight);

                if (ticket[r, c] is int number)
                {
                    g.DrawString(number.ToString(), numberFont, Brushes.Black, cell, format);
                }
                else
                {
                    g.FillRectangle(blankBrush, cell);
                }

                g.DrawRectangle(gridPen, cell.X, cell.Y, cell.Width, cell.Height);
            }
        }

        g.DrawRectangle(framePen, grid.X, grid.Y, grid.Width, grid.Height);
    }
}
