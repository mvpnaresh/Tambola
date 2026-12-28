using Tambola;

namespace Tambola.Tests;

public class TicketHtmlTests
{
    [Fact]
    public void RendersEveryTicketAndEveryNumber()
    {
        var tickets = new TicketGenerator(new Random(4)).Generate(6);

        string html = TicketHtml.Render(tickets, "Friday game");

        Assert.StartsWith("<!DOCTYPE html>", html);
        for (int n = 1; n <= 6; n++)
        {
            Assert.Contains($"Ticket {n}</div>", html);
        }

        // 6 tickets x 27 cells = 162: 6 x 15 = 90 numbered cells and 72 blanks.
        Assert.Equal(90, CountOf(html, "<td>"));
        Assert.Equal(72, CountOf(html, "<td class=\"empty\">"));
    }

    [Fact]
    public void StartsANewPageSectionPerSet()
    {
        var tickets = new TicketGenerator(new Random(4)).Generate(13); // 2 full sets + 1 ticket

        string html = TicketHtml.Render(tickets, "Game");

        Assert.Equal(3, CountOf(html, "<section class=\"set\">"));
        Assert.Equal(3, CountOf(html, "</section>"));
    }

    [Fact]
    public void EncodesTheTitle()
    {
        var tickets = new TicketGenerator(new Random(4)).Generate(1);

        string html = TicketHtml.Render(tickets, "<script>alert(1)</script> & co");

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.Contains("&amp; co", html);
    }

    private static int CountOf(string text, string value)
    {
        int count = 0;
        for (int i = text.IndexOf(value, StringComparison.Ordinal); i >= 0; i = text.IndexOf(value, i + value.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }
}
