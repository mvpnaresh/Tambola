using Tambola;

namespace Tambola.Tests;

public class PrizeLogTests
{
    [Fact]
    public void StartsEmpty()
    {
        var log = new PrizeLog();

        Assert.Empty(log.Awards);
        Assert.False(log.IsAwarded(ClaimType.FullHouse));
        Assert.Null(log.WinnerOf(ClaimType.FullHouse));
    }

    [Fact]
    public void AwardsAPrizeOnce()
    {
        var log = new PrizeLog();

        Assert.True(log.TryAward(ClaimType.EarlyFive, 14));

        Assert.True(log.IsAwarded(ClaimType.EarlyFive));
        Assert.Equal(new Award(ClaimType.EarlyFive, 14), log.WinnerOf(ClaimType.EarlyFive));
    }

    [Fact]
    public void RefusesToAwardTheSamePrizeTwice_AndKeepsTheFirstWinner()
    {
        var log = new PrizeLog();
        log.TryAward(ClaimType.TopLine, 3);

        Assert.False(log.TryAward(ClaimType.TopLine, 9));

        Assert.Single(log.Awards);
        Assert.Equal(3, log.WinnerOf(ClaimType.TopLine)!.TicketNumber);
    }

    [Fact]
    public void DifferentPrizesCanGoToTheSameTicket()
    {
        var log = new PrizeLog();

        Assert.True(log.TryAward(ClaimType.TopLine, 5));
        Assert.True(log.TryAward(ClaimType.FullHouse, 5));

        Assert.Equal(2, log.Awards.Count);
    }

    [Fact]
    public void ClearForgetsEverything()
    {
        var log = new PrizeLog();
        log.TryAward(ClaimType.BottomLine, 1);

        log.Clear();

        Assert.Empty(log.Awards);
        Assert.True(log.TryAward(ClaimType.BottomLine, 2));
    }
}
