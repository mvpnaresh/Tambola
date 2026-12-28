using System.Net;
using System.Text;

namespace Tambola;

/// <summary>Renders tickets as a self-contained HTML page that prints cleanly (six tickets per A4 page).</summary>
public static class TicketHtml
{
    public static string Render(IReadOnlyList<Ticket> tickets, string title)
    {
        string encodedTitle = WebUtility.HtmlEncode(title);
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\"><head><meta charset=\"utf-8\">");
        sb.AppendLine($"<title>{encodedTitle}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("@page { size: A4; margin: 8mm; }");
        sb.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 0; padding: 8mm; }");
        sb.AppendLine(".set { page-break-after: always; }");
        sb.AppendLine(".set:last-child { page-break-after: auto; }");
        sb.AppendLine(".ticket { border: 2px solid #333; border-radius: 6px; padding: 3px 6px 5px; margin: 0 0 4mm; max-width: 190mm; page-break-inside: avoid; }");
        sb.AppendLine(".label { font-weight: 700; font-size: 10pt; margin-bottom: 2px; }");
        sb.AppendLine("table { border-collapse: collapse; width: 100%; table-layout: fixed; }");
        sb.AppendLine("td { border: 1px solid #555; height: 8.5mm; text-align: center; font-size: 15pt; font-weight: 700; }");
        sb.AppendLine("td.empty { background: #d9d9d9; }");
        sb.AppendLine("</style></head><body>");

        for (int i = 0; i < tickets.Count; i++)
        {
            if (i % TicketGenerator.TicketsPerSet == 0)
            {
                sb.AppendLine("<section class=\"set\">");
            }

            AppendTicket(sb, tickets[i]);

            bool endOfSet = (i + 1) % TicketGenerator.TicketsPerSet == 0 || i == tickets.Count - 1;
            if (endOfSet)
            {
                sb.AppendLine("</section>");
            }
        }

        sb.AppendLine("</body></html>");
        return sb.ToString();
    }

    private static void AppendTicket(StringBuilder sb, Ticket ticket)
    {
        sb.AppendLine($"<div class=\"ticket\"><div class=\"label\">Ticket {ticket.Number}</div><table>");

        for (int r = 0; r < Ticket.RowCount; r++)
        {
            sb.Append("<tr>");
            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                sb.Append(ticket[r, c] is int n ? $"<td>{n}</td>" : "<td class=\"empty\"></td>");
            }

            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</table></div>");
    }
}
