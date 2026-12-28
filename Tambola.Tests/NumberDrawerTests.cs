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
