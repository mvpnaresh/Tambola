namespace Tambola;

/// <summary>The standard Tambola prizes.</summary>
public enum ClaimType
{
    /// <summary>Any five numbers on the ticket have been called.</summary>
    EarlyFive,
    TopLine,
    MiddleLine,
    BottomLine,
    /// <summary>The first and last number of the top row and of the bottom row have all been called.</summary>
    FourCorners,
    /// <summary>All 15 numbers on the ticket have been called.</summary>
    FullHouse,
}

public static class ClaimTypeExtensions
{
    public static string DisplayName(this ClaimType claim) => claim switch
    {
        ClaimType.EarlyFive => "Early Five",
        ClaimType.TopLine => "Top Line",
        ClaimType.MiddleLine => "Middle Line",
        ClaimType.BottomLine => "Bottom Line",
        ClaimType.FourCorners => "Four Corners",
        ClaimType.FullHouse => "Full House",
        _ => claim.ToString(),
    };
}

/// <summary>The outcome of checking one ticket against the numbers called so far.</summary>
/// <param name="Claim">The prize that was claimed.</param>
/// <param name="IsValid">True if the called numbers satisfy the claim.</param>
/// <param name="MarkedOnTicket">How many of the ticket's 15 numbers have been called.</param>
/// <param name="Missing">For lines and Full House: the numbers still not called. Empty for Early Five.</param>
/// <param name="StillNeeded">How many more of the ticket's numbers must be called to satisfy the claim.</param>
/// <param name="CompletedAfterCalls">How many calls had been made when the claim first became valid, if it did.</param>
/// <param name="CompletedByNumber">The number whose call completed the claim, if it is valid.</param>
/// <param name="TotalCalls">How many numbers have been called in all.</param>
public sealed record ClaimResult(
    ClaimType Claim,
    bool IsValid,
    int MarkedOnTicket,
    IReadOnlyList<int> Missing,
    int StillNeeded,
    int? CompletedAfterCalls,
    int? CompletedByNumber,
    int TotalCalls)
{
    /// <summary>
    /// How many calls were made after the claim became valid. 0 means the latest call completed it;
    /// more than 0 means the claimant may have been late.
    /// </summary>
    public int? CallsSinceCompleted => CompletedAfterCalls is int calls ? TotalCalls - calls : null;
}

/// <summary>Decides whether a ticket wins a prize, given the numbers called so far.</summary>
public static class ClaimChecker
{
    public const int EarlyFiveCount = 5;

    /// <param name="calledInOrder">Every number called so far, in the order it was called.</param>
    public static ClaimResult Check(Ticket ticket, ClaimType claim, IReadOnlyList<int> calledInOrder)
    {
        HashSet<int> onTicket = ticket.Numbers.ToHashSet();
        IReadOnlyList<int>? required = RequiredNumbers(ticket, claim);

        var marked = new HashSet<int>();
        int? completedAfter = null;
        int? completedBy = null;

        for (int i = 0; i < calledInOrder.Count; i++)
        {
            int number = calledInOrder[i];
            if (onTicket.Contains(number))
            {
                marked.Add(number);
            }

            if (completedAfter is null && IsSatisfied(required, marked))
            {
                completedAfter = i + 1;
                completedBy = number;
            }
        }

        bool valid = completedAfter is not null;
        List<int> missing = required?.Where(n => !marked.Contains(n)).ToList() ?? [];
        int stillNeeded = required is null
            ? Math.Max(0, EarlyFiveCount - marked.Count)
            : missing.Count;

        return new ClaimResult(
            claim, valid, marked.Count, missing, stillNeeded, completedAfter, completedBy, calledInOrder.Count);
    }

    /// <summary>The specific numbers a claim needs, or null for Early Five (any five will do).</summary>
    private static IReadOnlyList<int>? RequiredNumbers(Ticket ticket, ClaimType claim) => claim switch
    {
        ClaimType.EarlyFive => null,
        ClaimType.TopLine => ticket.RowNumbers(0),
        ClaimType.MiddleLine => ticket.RowNumbers(1),
        ClaimType.BottomLine => ticket.RowNumbers(2),
        ClaimType.FourCorners => CornerNumbers(ticket),
        ClaimType.FullHouse => ticket.Numbers.ToList(),
        _ => throw new ArgumentOutOfRangeException(nameof(claim), claim, "Unknown claim type."),
    };

    /// <summary>The first and last numbers of the top row and of the bottom row.</summary>
    private static IReadOnlyList<int> CornerNumbers(Ticket ticket)
    {
        IReadOnlyList<int> top = ticket.RowNumbers(0);
        IReadOnlyList<int> bottom = ticket.RowNumbers(Ticket.RowCount - 1);
        return [top[0], top[^1], bottom[0], bottom[^1]];
    }

    private static bool IsSatisfied(IReadOnlyList<int>? required, HashSet<int> marked) =>
        required is null ? marked.Count >= EarlyFiveCount : required.All(marked.Contains);
}
