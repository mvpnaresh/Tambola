namespace Tambola;

/// <summary>
/// Holds the state of a Tambola game: a shuffled pool of 1..90 and the numbers drawn so far.
/// </summary>
public sealed class NumberDrawer
{
    public const int MaxNumber = 90;

    private readonly Queue<int> remaining = new();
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
        drawn.Clear();
        foreach (int n in numbers)
        {
            remaining.Enqueue(n);
        }
    }

    /// <summary>Draws the next number; returns false when all numbers have been drawn.</summary>
    public bool TryDraw(out int number)
    {
        if (!remaining.TryDequeue(out number))
        {
            return false;
        }

        drawn.Add(number);
        return true;
    }
}
