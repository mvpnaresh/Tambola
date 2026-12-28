namespace Tambola;

/// <summary>
/// Generates valid Tambola tickets. Tickets come in sets of six that together use every number from
/// 1 to 90 exactly once, which is how printed Tambola books work.
/// </summary>
public sealed class TicketGenerator
{
    public const int TicketsPerSet = 6;

    // How many numbers each column holds across a full set: 1-9, 10-19 ... 70-79, 80-90.
    private static readonly int[] ColumnTotals = [9, 10, 10, 10, 10, 10, 10, 10, 11];

    private readonly Random rng;

    /// <param name="rng">Pass a seeded <see cref="Random"/> for reproducible tickets (used by tests).</param>
    public TicketGenerator(Random? rng = null) => this.rng = rng ?? Random.Shared;

    /// <summary>
    /// Generates <paramref name="count"/> tickets, numbered from 1. Complete sets of six are used where
    /// possible, and any remainder is the start of one more set.
    /// </summary>
    public IReadOnlyList<Ticket> Generate(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        var result = new List<Ticket>(count);
        while (result.Count < count)
        {
            IReadOnlyList<Ticket> set = GenerateSet(firstNumber: result.Count + 1);
            result.AddRange(set.Take(count - result.Count));
        }

        return result;
    }

    /// <summary>Six tickets that between them contain every number 1-90 exactly once.</summary>
    public IReadOnlyList<Ticket> GenerateSet(int firstNumber = 1)
    {
        while (true)
        {
            int[,] counts = BuildSetCounts();

            var placements = new bool[TicketsPerSet][,];
            bool ok = true;
            for (int t = 0; t < TicketsPerSet && ok; t++)
            {
                placements[t] = PlaceRows(counts, t)!;
                ok = placements[t] is not null;
            }

            if (!ok)
            {
                continue; // extremely rare; just draw a fresh layout
            }

            var cells = new int?[TicketsPerSet][,];
            for (int t = 0; t < TicketsPerSet; t++)
            {
                cells[t] = new int?[Ticket.RowCount, Ticket.ColumnCount];
            }

            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                var (min, max) = Ticket.ColumnRange(c);
                int[] pool = Enumerable.Range(min, max - min + 1).ToArray();
                rng.Shuffle(pool);

                int next = 0;
                for (int t = 0; t < TicketsPerSet; t++)
                {
                    int[] mine = pool[next..(next + counts[t, c])];
                    next += counts[t, c];
                    Array.Sort(mine); // numbers increase down a column

                    int i = 0;
                    for (int r = 0; r < Ticket.RowCount; r++)
                    {
                        if (placements[t][r, c])
                        {
                            cells[t][r, c] = mine[i++];
                        }
                    }
                }
            }

            return Enumerable.Range(0, TicketsPerSet)
                .Select(t => new Ticket(firstNumber + t, cells[t]))
                .ToArray();
        }
    }

    /// <summary>
    /// How many numbers each ticket of a set takes from each column. Every ticket needs 15 in total,
    /// every column 1-3, and each column's counts must add up to that column's size across the set.
    /// </summary>
    private int[,] BuildSetCounts()
    {
        // Each ticket starts with one number per column; the "extras" make up the difference.
        var extras = new List<int>();
        for (int c = 0; c < Ticket.ColumnCount; c++)
        {
            for (int i = 0; i < ColumnTotals[c] - TicketsPerSet; i++)
            {
                extras.Add(c);
            }
        }

        int extrasPerTicket = extras.Count / TicketsPerSet; // 36 / 6 = 6, so 9 + 6 = 15 per ticket

        while (true)
        {
            int[] shuffled = extras.ToArray();
            rng.Shuffle(shuffled);

            var counts = new int[TicketsPerSet, Ticket.ColumnCount];
            for (int t = 0; t < TicketsPerSet; t++)
            {
                for (int c = 0; c < Ticket.ColumnCount; c++)
                {
                    counts[t, c] = 1;
                }
            }

            bool valid = true;
            for (int i = 0; i < shuffled.Length && valid; i++)
            {
                valid = ++counts[i / extrasPerTicket, shuffled[i]] <= 3;
            }

            if (valid)
            {
                return counts;
            }
        }
    }

    /// <summary>
    /// Decides which rows each column's numbers sit in so that every row ends up with exactly five.
    /// Fills the busiest columns first, always using the rows with the most room left.
    /// </summary>
    private bool[,]? PlaceRows(int[,] counts, int ticket)
    {
        var placed = new bool[Ticket.RowCount, Ticket.ColumnCount];
        int[] capacity = [Ticket.NumbersPerRow, Ticket.NumbersPerRow, Ticket.NumbersPerRow];

        int[] columns = Enumerable.Range(0, Ticket.ColumnCount).ToArray();
        rng.Shuffle(columns); // random tie-breaking, then busiest columns first (OrderBy is stable)
        columns = columns.OrderByDescending(c => counts[ticket, c]).ToArray();

        foreach (int c in columns)
        {
            int[] rows = [0, 1, 2];
            rng.Shuffle(rows);

            foreach (int r in rows.OrderByDescending(r => capacity[r]).Take(counts[ticket, c]))
            {
                if (capacity[r] == 0)
                {
                    return null;
                }

                capacity[r]--;
                placed[r, c] = true;
            }
        }

        return capacity.All(left => left == 0) ? placed : null;
    }
}
