namespace Tambola;

/// <summary>A prize that has been given to a ticket.</summary>
public sealed record Award(ClaimType Claim, int TicketNumber);

/// <summary>Records who won what in the current game. Each prize can be awarded only once.</summary>
public sealed class PrizeLog
{
    private readonly List<Award> awards = new();

    public IReadOnlyList<Award> Awards => awards;

    public bool IsAwarded(ClaimType claim) => awards.Any(a => a.Claim == claim);

    /// <summary>The winner of a prize, or null if it hasn't been awarded yet.</summary>
    public Award? WinnerOf(ClaimType claim) => awards.FirstOrDefault(a => a.Claim == claim);

    /// <summary>Awards a prize. Returns false (and changes nothing) if it has already been awarded.</summary>
    public bool TryAward(ClaimType claim, int ticketNumber)
    {
        if (IsAwarded(claim))
        {
            return false;
        }

        awards.Add(new Award(claim, ticketNumber));
        return true;
    }

    public void Clear() => awards.Clear();
}
