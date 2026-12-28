using Tambola;

namespace Tambola.Tests;

public class PrizeSettingsTests
{
    [Fact]
    public void Defaults_PlayEarlyFiveThreeLinesAndOneFullHouse()
    {
        var prizes = new PrizeSettings().Prizes();

        Assert.Equal(
            new[]
            {
                new Prize(ClaimType.EarlyFive),
                new Prize(ClaimType.TopLine),
                new Prize(ClaimType.MiddleLine),
                new Prize(ClaimType.BottomLine),
                new Prize(ClaimType.FullHouse, 1),
            },
            prizes);
    }

    [Fact]
    public void FourCornersIsOffByDefaultAndCanBeSwitchedOn()
    {
        var settings = new PrizeSettings();
        Assert.DoesNotContain(new Prize(ClaimType.FourCorners), settings.Prizes());

        settings.FourCorners = true;

        Assert.Contains(new Prize(ClaimType.FourCorners), settings.Prizes());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    public void FullHouseCountGivesThatManyFullHousePrizes(int count, int expected)
    {
        var settings = new PrizeSettings { FullHouseCount = count };

        Assert.Equal(expected, settings.Prizes().Count(p => p.Claim == ClaimType.FullHouse));
    }

    [Theory]
    [InlineData(-4, 0)]
    [InlineData(7, 3)]
    public void FullHouseCountIsKeptBetweenZeroAndThree(int requested, int expected)
    {
        Assert.Equal(expected, new PrizeSettings { FullHouseCount = requested }.FullHouseCount);
    }

    [Fact]
    public void EachPrizeCanBeSwitchedOff()
    {
        var settings = new PrizeSettings
        {
            EarlyFive = false,
            TopLine = false,
            MiddleLine = false,
            BottomLine = false,
            FourCorners = false,
            FullHouseCount = 0,
        };

        Assert.Empty(settings.Prizes());
    }

    [Fact]
    public void FullHousesAreNumberedOnlyWhenThereIsMoreThanOne()
    {
        var single = new PrizeSettings { FullHouseCount = 1 };
        var several = new PrizeSettings { FullHouseCount = 3 };

        Assert.Equal("Full House", single.NameOf(new Prize(ClaimType.FullHouse, 1)));
        Assert.Equal("1st Full House", several.NameOf(new Prize(ClaimType.FullHouse, 1)));
        Assert.Equal("2nd Full House", several.NameOf(new Prize(ClaimType.FullHouse, 2)));
        Assert.Equal("3rd Full House", several.NameOf(new Prize(ClaimType.FullHouse, 3)));
    }

    [Fact]
    public void OtherPrizesUseTheirPlainNames()
    {
        var settings = new PrizeSettings();

        Assert.Equal("Early Five", settings.NameOf(new Prize(ClaimType.EarlyFive)));
        Assert.Equal("Four Corners", settings.NameOf(new Prize(ClaimType.FourCorners)));
    }

    [Fact]
    public void CloneIsIndependent()
    {
        var original = new PrizeSettings { FourCorners = true, FullHouseCount = 2 };

        var copy = original.Clone();
        copy.FourCorners = false;
        copy.FullHouseCount = 3;

        Assert.True(original.FourCorners);
        Assert.Equal(2, original.FullHouseCount);
    }
}
