using Tambola;

namespace Tambola.Tests;

public class NumberDrawerTests
{
    [Fact]
    public void NewGame_HasAllNumbersRemaining()
    {
        var drawer = new NumberDrawer();

        Assert.Equal(NumberDrawer.MaxNumber, drawer.RemainingCount);
        Assert.Empty(drawer.Drawn);
        Assert.False(drawer.IsFinished);
    }

    [Fact]
    public void DrawingEverything_YieldsEachNumberOnceInRange()
    {
        var drawer = new NumberDrawer();

        while (drawer.TryDraw(out _)) { }

        Assert.True(drawer.IsFinished);
        Assert.Equal(NumberDrawer.MaxNumber, drawer.Drawn.Count);
        Assert.Equal(Enumerable.Range(1, NumberDrawer.MaxNumber), drawer.Drawn.Order());
    }

    [Fact]
    public void TryDraw_ReturnsFalseWhenExhausted()
    {
        var drawer = new NumberDrawer();
        while (drawer.TryDraw(out _)) { }

        Assert.False(drawer.TryDraw(out _));
    }

    [Fact]
    public void Previous_IsEmptyUntilTwoNumbersDrawn()
    {
        var drawer = new NumberDrawer();
        Assert.Empty(drawer.Previous(5));

        drawer.TryDraw(out _);
        Assert.Empty(drawer.Previous(5));
    }

    [Fact]
    public void Previous_ReturnsEarlierDrawsMostRecentFirst_ExcludingLatest()
    {
        var drawer = new NumberDrawer();
        for (int i = 0; i < 7; i++)
        {
            drawer.TryDraw(out _);
        }

        var drawn = drawer.Drawn;
        // Latest is drawn[6]; previous 5 are drawn[5], [4], [3], [2], [1].
        Assert.Equal(new[] { drawn[5], drawn[4], drawn[3], drawn[2], drawn[1] }, drawer.Previous(5));
    }

    [Fact]
    public void Previous_ReturnsFewerWhenNotEnoughDrawn()
    {
        var drawer = new NumberDrawer();
        drawer.TryDraw(out _);
        drawer.TryDraw(out _);
        drawer.TryDraw(out _);

        var drawn = drawer.Drawn;
        Assert.Equal(new[] { drawn[1], drawn[0] }, drawer.Previous(5));
    }

    [Fact]
    public void Reset_RestoresFullPool()
    {
        var drawer = new NumberDrawer();
        drawer.TryDraw(out _);
        drawer.TryDraw(out _);

        drawer.Reset();

        Assert.Equal(NumberDrawer.MaxNumber, drawer.RemainingCount);
        Assert.Empty(drawer.Drawn);
    }
}
