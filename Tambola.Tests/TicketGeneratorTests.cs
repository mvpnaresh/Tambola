using Tambola;

namespace Tambola.Tests;

public class TicketGeneratorTests
{
    [Fact]
    public void EverySetTicketIsValid_AcrossManySeeds()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            var generator = new TicketGenerator(new Random(seed));

            foreach (Ticket ticket in generator.GenerateSet())
            {
                Assert.True(ticket.IsValid(out string error), $"seed {seed}, ticket {ticket.Number}: {error}");
            }
        }
    }

    [Fact]
    public void ASetUsesEveryNumberFrom1To90ExactlyOnce()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            var set = new TicketGenerator(new Random(seed)).GenerateSet();

            Assert.Equal(TicketGenerator.TicketsPerSet, set.Count);
            Assert.Equal(
                Enumerable.Range(1, NumberDrawer.MaxNumber),
                set.SelectMany(t => t.Numbers).Order());
        }
    }

    [Fact]
    public void EachTicketHasFifteenDistinctNumbers_FiveInEveryRow()
    {
        var set = new TicketGenerator(new Random(1)).GenerateSet();

        foreach (Ticket ticket in set)
        {
            Assert.Equal(Ticket.NumbersPerTicket, ticket.Numbers.Distinct().Count());
            for (int r = 0; r < Ticket.RowCount; r++)
            {
                Assert.Equal(Ticket.NumbersPerRow, ticket.RowNumbers(r).Count);
            }
        }
    }

    [Fact]
    public void ColumnsHoldTheRightRangesAndEachColumnIsUsed()
    {
        var ticket = new TicketGenerator(new Random(7)).GenerateSet()[0];

        for (int c = 0; c < Ticket.ColumnCount; c++)
        {
            var (min, max) = Ticket.ColumnRange(c);
            var inColumn = Enumerable.Range(0, Ticket.RowCount)
                .Select(r => ticket[r, c])
                .OfType<int>()
                .ToList();

            Assert.InRange(inColumn.Count, 1, 3);
            Assert.All(inColumn, n => Assert.InRange(n, min, max));
            Assert.Equal(inColumn.Order(), inColumn); // increasing down the column
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(13)]
    [InlineData(60)]
    public void GenerateReturnsExactlyTheRequestedCountNumberedFrom1(int count)
    {
        var tickets = new TicketGenerator(new Random(3)).Generate(count);

        Assert.Equal(count, tickets.Count);
        Assert.Equal(Enumerable.Range(1, count), tickets.Select(t => t.Number));
        Assert.All(tickets, t => Assert.True(t.IsValid(out _)));
    }

    [Fact]
    public void FullSetsInsideALargerBatchStillCoverEveryNumber()
    {
        var tickets = new TicketGenerator(new Random(11)).Generate(18);

        for (int set = 0; set < 3; set++)
        {
            var numbers = tickets.Skip(set * 6).Take(6).SelectMany(t => t.Numbers).Order();
            Assert.Equal(Enumerable.Range(1, 90), numbers);
        }
    }

    [Fact]
    public void SameSeedGivesSameTickets_DifferentSeedsDiffer()
    {
        string Fingerprint(int seed) => string.Join(",",
            new TicketGenerator(new Random(seed)).GenerateSet().SelectMany(t => t.Numbers));

        Assert.Equal(Fingerprint(5), Fingerprint(5));
        Assert.NotEqual(Fingerprint(5), Fingerprint(6));
    }

    [Fact]
    public void GenerateRejectsNonPositiveCounts()
    {
        var generator = new TicketGenerator(new Random(1));

        Assert.Throws<ArgumentOutOfRangeException>(() => generator.Generate(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => generator.Generate(-3));
    }

    [Fact]
    public void IsValidCatchesBrokenTickets()
    {
        var good = new TicketGenerator(new Random(2)).GenerateSet()[0];

        // Row with a missing number.
        var cells = new int?[Ticket.RowCount, Ticket.ColumnCount];
        for (int r = 0; r < Ticket.RowCount; r++)
        {
            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                cells[r, c] = good[r, c];
            }
        }

        int removeColumn = Enumerable.Range(0, Ticket.ColumnCount).First(c => cells[0, c] is not null);
        cells[0, removeColumn] = null;
        Assert.False(new Ticket(1, cells).IsValid(out string error));
        Assert.Contains("Row 1", error);

        // Number in the wrong column.
        cells[0, removeColumn] = 90;
        Assert.False(new Ticket(1, cells).IsValid(out _));
    }

    [Fact]
    public void TicketRejectsWrongShape()
    {
        Assert.Throws<ArgumentException>(() => new Ticket(1, new int?[2, 9]));
    }
}
