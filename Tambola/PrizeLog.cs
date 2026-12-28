namespace Tambola;

/// <summary>A prize that has been given to a ticket.</summary>
public sealed record Award(Prize Prize, int TicketNumber);

/// <summary>Whether a prize can be given to a ticket right now, and if not, why.</summary>
public enum AwardCheck
{
    Ok,
    AlreadyAwarded,
    /// <summary>A 2nd or 3rd Full House can only be awarded after the one before it.</summary>
    PreviousPlaceNotAwarded,
    /// <summary>One ticket can't win two places of the same prize (e.g. both 1st and 2nd Full House).</summary>
    TicketAlreadyWonThisPrize,
}

/// <summary>Records who won what in the current game.</summary>
public sealed class PrizeLog
{
    private readonly List<Award> awards = new();

    public IReadOnlyList<Award> Awards => awards;

    public bool IsAwarded(Prize prize) => awards.Any(a => a.Prize == prize);

    /// <summary>The winner of a prize, or null if it hasn't been awarded yet.</summary>
    public Award? WinnerOf(Prize prize) => awards.FirstOrDefault(a => a.Prize == prize);

    public AwardCheck CanAward(Prize prize, int ticketNumber)
    {
        if (IsAwarded(prize))
        {
            return AwardCheck.AlreadyAwarded;
        }

        if (prize.Place > 1 && !IsAwarded(prize with { Place = prize.Place - 1 }))
        {
            return AwardCheck.PreviousPlaceNotAwarded;
        }

        if (awards.Any(a => a.Prize.Claim == prize.Claim && a.TicketNumber == ticketNumber))
        {
            return AwardCheck.TicketAlreadyWonThisPrize;
        }

        return AwardCheck.Ok;
    }

    /// <summary>Awards a prize. Returns false (and changes nothing) if <see cref="CanAward"/> says no.</summary>
    public bool TryAward(Prize prize, int ticketNumber)
    {
        if (CanAward(prize, ticketNumber) != AwardCheck.Ok)
        {
            return false;
        }

        awards.Add(new Award(prize, ticketNumber));
        return true;
    }

    /// <summary>Replaces the log with previously saved awards, skipping any that break the rules.</summary>
    public void Restore(IEnumerable<Award> saved)
    {
        awards.Clear();
        foreach (Award award in saved)
        {
            TryAward(award.Prize, award.TicketNumber);
        }
    }

    public void Clear() => awards.Clear();
}
