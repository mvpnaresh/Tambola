using Tambola;

namespace Tambola.Tests;

public class ClaimCheckerTests
{
    private static Ticket SampleTicket() => new TicketGenerator(new Random(42)).GenerateSet()[0];

    /// <summary>Numbers that are not on the ticket, so they never help a claim.</summary>
    private static List<int> Others(Ticket ticket) =>
        Enumerable.Range(1, NumberDrawer.MaxNumber).Except(ticket.Numbers).ToList();

    // ---- Early Five ----

    [Fact]
    public void EarlyFive_IsValidAtExactlyFiveMarkedNumbers()
    {
        var ticket = SampleTicket();
        var all = ticket.Numbers.ToList();

        var four = ClaimChecker.Check(ticket, ClaimType.EarlyFive, all.Take(4).ToList());
        var five = ClaimChecker.Check(ticket, ClaimType.EarlyFive, all.Take(5).ToList());

        Assert.False(four.IsValid);
        Assert.Equal(1, four.StillNeeded);
        Assert.True(five.IsValid);
        Assert.Equal(0, five.StillNeeded);
        Assert.Equal(5, five.MarkedOnTicket);
    }

    [Fact]
    public void EarlyFive_IgnoresNumbersNotOnTheTicket()
    {
        var ticket = SampleTicket();
        var called = Others(ticket).Take(30).Concat(ticket.Numbers.Take(4)).ToList();

        var result = ClaimChecker.Check(ticket, ClaimType.EarlyFive, called);

        Assert.False(result.IsValid);
        Assert.Equal(4, result.MarkedOnTicket);
    }

    // ---- Lines ----

    [Theory]
    [InlineData(ClaimType.TopLine, 0)]
    [InlineData(ClaimType.MiddleLine, 1)]
    [InlineData(ClaimType.BottomLine, 2)]
    public void Line_IsValidWhenAllFiveNumbersOfThatRowAreCalled(ClaimType claim, int row)
    {
        var ticket = SampleTicket();

        var result = ClaimChecker.Check(ticket, claim, ticket.RowNumbers(row).ToList());

        Assert.True(result.IsValid);
        Assert.Empty(result.Missing);
    }

    [Theory]
    [InlineData(ClaimType.TopLine, 0)]
    [InlineData(ClaimType.MiddleLine, 1)]
    [InlineData(ClaimType.BottomLine, 2)]
    public void Line_ListsTheMissingNumber_WhenOneIsNotCalled(ClaimType claim, int row)
    {
        var ticket = SampleTicket();
        var rowNumbers = ticket.RowNumbers(row);

        var result = ClaimChecker.Check(ticket, claim, rowNumbers.Take(4).ToList());

        Assert.False(result.IsValid);
        Assert.Equal(new[] { rowNumbers[4] }, result.Missing);
        Assert.Equal(1, result.StillNeeded);
    }

    [Fact]
    public void Line_IsNotSatisfiedByNumbersFromOtherRows()
    {
        var ticket = SampleTicket();
        // Everything except the top row has been called.
        var called = ticket.RowNumbers(1).Concat(ticket.RowNumbers(2)).ToList();

        Assert.False(ClaimChecker.Check(ticket, ClaimType.TopLine, called).IsValid);
        Assert.True(ClaimChecker.Check(ticket, ClaimType.MiddleLine, called).IsValid);
        Assert.True(ClaimChecker.Check(ticket, ClaimType.BottomLine, called).IsValid);
        Assert.False(ClaimChecker.Check(ticket, ClaimType.FullHouse, called).IsValid);
    }

    // ---- Four Corners ----

    /// <summary>The first and last number of the top row and of the bottom row.</summary>
    private static int[] Corners(Ticket ticket)
    {
        var top = ticket.RowNumbers(0);
        var bottom = ticket.RowNumbers(2);
        return [top[0], top[4], bottom[0], bottom[4]];
    }

    [Fact]
    public void FourCorners_IsValidWhenTheFourCornerNumbersAreCalled()
    {
        var ticket = SampleTicket();

        var result = ClaimChecker.Check(ticket, ClaimType.FourCorners, Corners(ticket));

        Assert.True(result.IsValid);
        Assert.Empty(result.Missing);
    }

    [Fact]
    public void FourCorners_ListsTheMissingCorner()
    {
        var ticket = SampleTicket();
        var corners = Corners(ticket);

        var result = ClaimChecker.Check(ticket, ClaimType.FourCorners, corners.Take(3).ToList());

        Assert.False(result.IsValid);
        Assert.Equal(new[] { corners[3] }, result.Missing);
    }

    [Fact]
    public void FourCorners_IgnoresTheMiddleRowAndTheInnerNumbersOfTheOuterRows()
    {
        var ticket = SampleTicket();
        var corners = Corners(ticket);
        var inner = ticket.RowNumbers(0).Skip(1).Take(3)
            .Concat(ticket.RowNumbers(2).Skip(1).Take(3))
            .Concat(ticket.RowNumbers(1))
            .ToList();

        Assert.False(ClaimChecker.Check(ticket, ClaimType.FourCorners, inner).IsValid);
        Assert.True(ClaimChecker.Check(ticket, ClaimType.FourCorners, inner.Concat(corners).ToList()).IsValid);
    }

    [Fact]
    public void FourCorners_IsCompletedByTheLastCornerCalled()
    {
        var ticket = SampleTicket();
        var corners = Corners(ticket);
        var called = Others(ticket).Take(5).Concat(corners).ToList();

        var result = ClaimChecker.Check(ticket, ClaimType.FourCorners, called);

        Assert.Equal(9, result.CompletedAfterCalls);
        Assert.Equal(corners[3], result.CompletedByNumber);
    }

    // ---- Full House ----

    [Fact]
    public void FullHouse_NeedsAllFifteenNumbers()
    {
        var ticket = SampleTicket();
        var all = ticket.Numbers.ToList();

        var fourteen = ClaimChecker.Check(ticket, ClaimType.FullHouse, all.Take(14).ToList());
        var fifteen = ClaimChecker.Check(ticket, ClaimType.FullHouse, all);

        Assert.False(fourteen.IsValid);
        Assert.Equal(new[] { all[14] }, fourteen.Missing);
        Assert.True(fifteen.IsValid);
        Assert.Empty(fifteen.Missing);
    }

    // ---- Timing: was the claim made on time? ----

    [Fact]
    public void ReportsWhichCallCompletedTheClaim()
    {
        var ticket = SampleTicket();
        var top = ticket.RowNumbers(0);
        var called = Others(ticket).Take(10).Concat(top).ToList(); // top row completes on call 15

        var result = ClaimChecker.Check(ticket, ClaimType.TopLine, called);

        Assert.True(result.IsValid);
        Assert.Equal(15, result.CompletedAfterCalls);
        Assert.Equal(top[4], result.CompletedByNumber);
        Assert.Equal(0, result.CallsSinceCompleted); // the latest call completed it
    }

    [Fact]
    public void ReportsHowManyCallsAgoTheClaimWasCompleted_ForLateClaims()
    {
        var ticket = SampleTicket();
        var called = ticket.RowNumbers(0).Concat(Others(ticket).Take(3)).ToList();

        var result = ClaimChecker.Check(ticket, ClaimType.TopLine, called);

        Assert.True(result.IsValid);
        Assert.Equal(5, result.CompletedAfterCalls);
        Assert.Equal(3, result.CallsSinceCompleted);
    }

    [Fact]
    public void CallOrderDoesNotMatterForValidity()
    {
        var ticket = SampleTicket();
        var called = ticket.RowNumbers(2).Reverse().ToList();

        Assert.True(ClaimChecker.Check(ticket, ClaimType.BottomLine, called).IsValid);
    }

    // ---- Edge cases ----

    [Theory]
    [InlineData(ClaimType.EarlyFive)]
    [InlineData(ClaimType.TopLine)]
    [InlineData(ClaimType.MiddleLine)]
    [InlineData(ClaimType.BottomLine)]
    [InlineData(ClaimType.FourCorners)]
    [InlineData(ClaimType.FullHouse)]
    public void NothingCalledYet_NoClaimIsValid(ClaimType claim)
    {
        var result = ClaimChecker.Check(SampleTicket(), claim, []);

        Assert.False(result.IsValid);
        Assert.Equal(0, result.MarkedOnTicket);
        Assert.Null(result.CompletedAfterCalls);
        Assert.Null(result.CallsSinceCompleted);
        Assert.Equal(0, result.TotalCalls);
    }

    [Fact]
    public void WholeGameCalled_EveryClaimIsValid()
    {
        var ticket = SampleTicket();
        var everything = Enumerable.Range(1, NumberDrawer.MaxNumber).ToList();

        foreach (ClaimType claim in Enum.GetValues<ClaimType>())
        {
            Assert.True(ClaimChecker.Check(ticket, claim, everything).IsValid, claim.ToString());
        }
    }

    [Fact]
    public void WorksWithRealGameDraws()
    {
        // Draw a whole game and check every ticket in a set against a prefix of the draw.
        var set = new TicketGenerator(new Random(9)).GenerateSet();
        var drawer = new NumberDrawer();
        while (drawer.TryDraw(out _)) { }

        var all = drawer.Drawn.ToList();

        // After all 90 numbers every ticket must be a valid Full House, and no ticket can complete
        // a Full House before its own last number is called.
        foreach (Ticket ticket in set)
        {
            var result = ClaimChecker.Check(ticket, ClaimType.FullHouse, all);

            Assert.True(result.IsValid);
            int lastIndex = ticket.Numbers.Max(n => all.IndexOf(n)) + 1;
            Assert.Equal(lastIndex, result.CompletedAfterCalls);
        }
    }

    [Fact]
    public void DisplayNamesAreReadable()
    {
        Assert.Equal("Early Five", ClaimType.EarlyFive.DisplayName());
        Assert.Equal("Top Line", ClaimType.TopLine.DisplayName());
        Assert.Equal("Middle Line", ClaimType.MiddleLine.DisplayName());
        Assert.Equal("Bottom Line", ClaimType.BottomLine.DisplayName());
        Assert.Equal("Four Corners", ClaimType.FourCorners.DisplayName());
        Assert.Equal("Full House", ClaimType.FullHouse.DisplayName());
    }
}
