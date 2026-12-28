using Tambola;

namespace Tambola.Tests;

public class NumberCallsTests
{
    [Fact]
    public void EveryNumberFrom1To90HasAPhrase()
    {
        for (int n = 1; n <= NumberDrawer.MaxNumber; n++)
        {
            Assert.False(string.IsNullOrWhiteSpace(NumberCalls.Phrase(n)), $"No phrase for {n}");
        }
    }

    [Fact]
    public void PhrasesAreUnique()
    {
        var phrases = Enumerable.Range(1, NumberDrawer.MaxNumber).Select(n => NumberCalls.Phrase(n)!).ToList();

        Assert.Equal(phrases.Count, phrases.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Theory]
    [InlineData(1, "Kelly's eye")]
    [InlineData(11, "Legs eleven")]
    [InlineData(22, "Two little ducks")]
    [InlineData(90, "Top of the shop")]
    public void WellKnownCallsMatchTradition(int number, string expected)
    {
        Assert.Equal(expected, NumberCalls.Phrase(number));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    [InlineData(-5)]
    public void OutOfRangeNumbersHaveNoPhrase(int number)
    {
        Assert.Null(NumberCalls.Phrase(number));
    }
}
