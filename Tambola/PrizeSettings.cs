namespace Tambola;

/// <summary>One prize that can be won in a game: a kind of claim and, for repeatable prizes, which place.</summary>
/// <param name="Claim">The kind of claim that wins it.</param>
/// <param name="Place">1 for most prizes; Full House can have places 1, 2 and 3 (first, second, third).</param>
public readonly record struct Prize(ClaimType Claim, int Place = 1);

/// <summary>Which prizes are played for in a game. Saved with the app's settings.</summary>
public sealed class PrizeSettings
{
    public const int MaxFullHouses = 3;

    private int fullHouseCount = 1;

    public bool EarlyFive { get; set; } = true;

    public bool TopLine { get; set; } = true;

    public bool MiddleLine { get; set; } = true;

    public bool BottomLine { get; set; } = true;

    public bool FourCorners { get; set; }

    /// <summary>How many Full House prizes are played for (0 to 3).</summary>
    public int FullHouseCount
    {
        get => fullHouseCount;
        set => fullHouseCount = Math.Clamp(value, 0, MaxFullHouses);
    }

    /// <summary>Every enabled prize, in the order they are usually played.</summary>
    public IReadOnlyList<Prize> Prizes()
    {
        var prizes = new List<Prize>();

        if (EarlyFive)
        {
            prizes.Add(new Prize(ClaimType.EarlyFive));
        }

        if (TopLine)
        {
            prizes.Add(new Prize(ClaimType.TopLine));
        }

        if (MiddleLine)
        {
            prizes.Add(new Prize(ClaimType.MiddleLine));
        }

        if (BottomLine)
        {
            prizes.Add(new Prize(ClaimType.BottomLine));
        }

        if (FourCorners)
        {
            prizes.Add(new Prize(ClaimType.FourCorners));
        }

        for (int place = 1; place <= FullHouseCount; place++)
        {
            prizes.Add(new Prize(ClaimType.FullHouse, place));
        }

        return prizes;
    }

    /// <summary>A readable name; Full Houses are numbered ("1st Full House") when there is more than one.</summary>
    public string NameOf(Prize prize)
    {
        if (prize.Claim != ClaimType.FullHouse || (prize.Place <= 1 && FullHouseCount <= 1))
        {
            return prize.Claim.DisplayName();
        }

        return $"{Ordinal(prize.Place)} Full House";
    }

    public PrizeSettings Clone() => (PrizeSettings)MemberwiseClone();

    private static string Ordinal(int place) => place switch
    {
        1 => "1st",
        2 => "2nd",
        3 => "3rd",
        _ => $"{place}th",
    };
}
