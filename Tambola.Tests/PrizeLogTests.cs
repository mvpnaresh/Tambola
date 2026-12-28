using Tambola;

namespace Tambola.Tests;

public class PrizeLogTests
{
    private static readonly Prize EarlyFive = new(ClaimType.EarlyFive);
    private static readonly Prize TopLine = new(ClaimType.TopLine);
    private static readonly Prize FourCorners = new(ClaimType.FourCorners);
    private static readonly Prize FirstFullHouse = new(ClaimType.FullHouse, 1);
    private static readonly Prize SecondFullHouse = new(ClaimType.FullHouse, 2);
    private static readonly Prize ThirdFullHouse = new(ClaimType.FullHouse, 3);

    [Fact]
    public void StartsEmpty()
    {
        var log = new PrizeLog();

        Assert.Empty(log.Awards);
        Assert.False(log.IsAwarded(FirstFullHouse));
        Assert.Null(log.WinnerOf(FirstFullHouse));
    }

    [Fact]
    public void AwardsAPrizeOnce()
    {
        var log = new PrizeLog();

        Assert.True(log.TryAward(EarlyFive, 14));

        Assert.True(log.IsAwarded(EarlyFive));
        Assert.Equal(new Award(EarlyFive, 14), log.WinnerOf(EarlyFive));
    }

    [Fact]
    public void RefusesToAwardTheSamePrizeTwice_AndKeepsTheFirstWinner()
    {
        var log = new PrizeLog();
        log.TryAward(TopLine, 3);

        Assert.Equal(AwardCheck.AlreadyAwarded, log.CanAward(TopLine, 9));
        Assert.False(log.TryAward(TopLine, 9));

        Assert.Single(log.Awards);
        Assert.Equal(3, log.WinnerOf(TopLine)!.TicketNumber);
    }

    [Fact]
    public void DifferentPrizesCanGoToTheSameTicket()
    {
        var log = new PrizeLog();

        Assert.True(log.TryAward(TopLine, 5));
        Assert.True(log.TryAward(FourCorners, 5));
        Assert.True(log.TryAward(FirstFullHouse, 5));

        Assert.Equal(3, log.Awards.Count);
    }

    // ---- Several Full Houses ----

    [Fact]
    public void SecondFullHouseNeedsTheFirstAwardedFirst()
    {
        var log = new PrizeLog();

        Assert.Equal(AwardCheck.PreviousPlaceNotAwarded, log.CanAward(SecondFullHouse, 7));
        Assert.False(log.TryAward(SecondFullHouse, 7));
        Assert.Empty(log.Awards);

        log.TryAward(FirstFullHouse, 4);

        Assert.Equal(AwardCheck.Ok, log.CanAward(SecondFullHouse, 7));
    }

    [Fact]
    public void ThirdFullHouseNeedsTheSecond()
    {
        var log = new PrizeLog();
        log.TryAward(FirstFullHouse, 1);

        Assert.Equal(AwardCheck.PreviousPlaceNotAwarded, log.CanAward(ThirdFullHouse, 3));

        log.TryAward(SecondFullHouse, 2);

        Assert.Equal(AwardCheck.Ok, log.CanAward(ThirdFullHouse, 3));
    }

    [Fact]
    public void OneTicketCannotWinTwoFullHouses()
    {
        var log = new PrizeLog();
        log.TryAward(FirstFullHouse, 4);

        Assert.Equal(AwardCheck.TicketAlreadyWonThisPrize, log.CanAward(SecondFullHouse, 4));
        Assert.False(log.TryAward(SecondFullHouse, 4));
        Assert.True(log.TryAward(SecondFullHouse, 5));
    }

    [Fact]
    public void ThreeFullHousesGoToThreeDifferentTickets()
    {
        var log = new PrizeLog();

        Assert.True(log.TryAward(FirstFullHouse, 10));
        Assert.True(log.TryAward(SecondFullHouse, 20));
        Assert.True(log.TryAward(ThirdFullHouse, 30));

        Assert.Equal(new[] { 10, 20, 30 }, log.Awards.Select(a => a.TicketNumber));
    }

    // ---- Restoring and clearing ----

    [Fact]
    public void RestoreReplacesTheLog()
    {
        var log = new PrizeLog();
        log.TryAward(EarlyFive, 1);

        log.Restore([new Award(TopLine, 2), new Award(FirstFullHouse, 3)]);

        Assert.Equal(2, log.Awards.Count);
        Assert.False(log.IsAwarded(EarlyFive));
        Assert.Equal(2, log.WinnerOf(TopLine)!.TicketNumber);
    }

    [Fact]
    public void RestoreSkipsAwardsThatBreakTheRules()
    {
        var log = new PrizeLog();

        // 2nd Full House with no 1st, and a duplicate of the Top Line.
        log.Restore([new Award(SecondFullHouse, 5), new Award(TopLine, 1), new Award(TopLine, 2)]);

        Assert.Single(log.Awards);
        Assert.Equal(new Award(TopLine, 1), log.Awards[0]);
    }

    [Fact]
    public void ClearForgetsEverything()
    {
        var log = new PrizeLog();
        log.TryAward(new Prize(ClaimType.BottomLine), 1);

        log.Clear();

        Assert.Empty(log.Awards);
        Assert.True(log.TryAward(new Prize(ClaimType.BottomLine), 2));
    }
}
