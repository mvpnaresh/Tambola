namespace Tambola;

/// <summary>
/// A standard Tambola ticket: 3 rows by 9 columns, 5 numbers per row (15 in total).
/// Column 1 holds 1-9, columns 2-8 hold 10-19 ... 70-79, and column 9 holds 80-90.
/// Each column has 1-3 numbers, increasing from top to bottom.
/// </summary>
public sealed class Ticket
{
    public const int RowCount = 3;
    public const int ColumnCount = 9;
    public const int NumbersPerRow = 5;
    public const int NumbersPerTicket = RowCount * NumbersPerRow;

    private readonly int?[,] cells;

    public Ticket(int number, int?[,] cells)
    {
        if (cells.GetLength(0) != RowCount || cells.GetLength(1) != ColumnCount)
        {
            throw new ArgumentException($"A ticket must be {RowCount}x{ColumnCount}.", nameof(cells));
        }

        Number = number;
        this.cells = (int?[,])cells.Clone();
    }

    /// <summary>1-based position of this ticket in a generated batch.</summary>
    public int Number { get; }

    public int? this[int row, int column] => cells[row, column];

    /// <summary>All 15 numbers, row by row.</summary>
    public IEnumerable<int> Numbers
    {
        get
        {
            for (int r = 0; r < RowCount; r++)
            {
                foreach (int n in RowNumbers(r))
                {
                    yield return n;
                }
            }
        }
    }

    /// <summary>The 5 numbers of one row, left to right.</summary>
    public IReadOnlyList<int> RowNumbers(int row)
    {
        var result = new List<int>(NumbersPerRow);
        for (int c = 0; c < ColumnCount; c++)
        {
            if (cells[row, c] is int n)
            {
                result.Add(n);
            }
        }

        return result;
    }

    /// <summary>The inclusive range of numbers allowed in a column (0-based).</summary>
    public static (int Min, int Max) ColumnRange(int column) => column switch
    {
        0 => (1, 9),
        ColumnCount - 1 => (80, 90),
        _ => (column * 10, column * 10 + 9),
    };

    /// <summary>Checks every Tambola ticket rule; on failure, <paramref name="error"/> says which one.</summary>
    public bool IsValid(out string error)
    {
        for (int r = 0; r < RowCount; r++)
        {
            int inRow = RowNumbers(r).Count;
            if (inRow != NumbersPerRow)
            {
                error = $"Row {r + 1} has {inRow} numbers, expected {NumbersPerRow}.";
                return false;
            }
        }

        for (int c = 0; c < ColumnCount; c++)
        {
            var (min, max) = ColumnRange(c);
            int? previous = null;
            int count = 0;

            for (int r = 0; r < RowCount; r++)
            {
                if (cells[r, c] is not int n)
                {
                    continue;
                }

                count++;
                if (n < min || n > max)
                {
                    error = $"{n} is outside column {c + 1}'s range {min}-{max}.";
                    return false;
                }

                if (previous is int p && n <= p)
                {
                    error = $"Column {c + 1} is not strictly increasing top to bottom.";
                    return false;
                }

                previous = n;
            }

            if (count is < 1 or > 3)
            {
                error = $"Column {c + 1} has {count} numbers, expected 1-3.";
                return false;
            }
        }

        error = string.Empty;
        return true;
    }
}
