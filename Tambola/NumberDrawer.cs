namespace Tambola;

/// <summary>
/// Holds the state of a Tambola game: a shuffled pool of 1..90 and the numbers drawn so far.
/// </summary>
public sealed class NumberDrawer
{
    public const int MaxNumber = 90;

    private readonly List<int> remaining = new();
    private readonly List<int> drawn = new();

    public NumberDrawer() => Reset();

    public int RemainingCount => remaining.Count;

    public IReadOnlyList<int> Drawn => drawn;

    public bool IsFinished => remaining.Count == 0;

    /// <summary>
    /// The numbers drawn immediately before the latest one, most recent first (at most <paramref name="count"/>).
    /// </summary>
    public IReadOnlyList<int> Previous(int count) =>
        drawn.AsEnumerable().Reverse().Skip(1).Take(count).ToArray();

    public void Reset()
    {
        int[] numbers = Enumerable.Range(1, MaxNumber).ToArray();
        Random.Shared.Shuffle(numbers);

        remaining.Clear();
        remaining.AddRange(numbers);
        drawn.Clear();
    }

    /// <summary>Draws the next number; returns false when all numbers have been drawn.</summary>
    public bool TryDraw(out int number)
    {
        if (remaining.Count == 0)
        {
            number = 0;
            return false;
        }

        number = remaining[0];
        remaining.RemoveAt(0);
        drawn.Add(number);
        return true;
    }

    /// <summary>
    /// Takes back the most recent draw (e.g. an accidental click). The number goes back into the pool at a
    /// random position, so the order of upcoming draws stays unpredictable. Returns false if nothing was drawn.
    /// </summary>
    public bool Undo(out int number)
    {
        if (drawn.Count == 0)
        {
            number = 0;
            return false;
        }

        number = drawn[^1];
        drawn.RemoveAt(drawn.Count - 1);
        remaining.Insert(Random.Shared.Next(remaining.Count + 1), number);
        return true;
    }
}
