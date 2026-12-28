using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tambola;

/// <summary>The app's saved preferences.</summary>
public sealed class AppSettings
{
    private int autoDrawSeconds = 10;

    public PrizeSettings Prizes { get; set; } = new();

    /// <summary>Keep the tickets, called numbers and winners between runs.</summary>
    public bool RememberGame { get; set; } = true;

    public bool DarkTheme { get; set; }

    public bool Muted { get; set; }

    public bool PhrasesEnabled { get; set; } = true;

    public int AutoDrawSeconds
    {
        get => autoDrawSeconds;
        set => autoDrawSeconds = Math.Clamp(value, 2, 60);
    }
}

public sealed class TicketDto
{
    public int Number { get; set; }

    /// <summary>3 rows of 9 cells; 0 means a blank cell.</summary>
    public int[][] Rows { get; set; } = [];
}

public sealed class AwardDto
{
    public ClaimType Claim { get; set; }

    public int Place { get; set; } = 1;

    public int TicketNumber { get; set; }
}

/// <summary>Everything needed to carry on a game: the tickets, the numbers called so far, and the winners.</summary>
public sealed class SavedGame
{
    public int Version { get; set; } = 1;

    public List<TicketDto> Tickets { get; set; } = [];

    /// <summary>Numbers called so far, in the order they were called.</summary>
    public List<int> Drawn { get; set; } = [];

    public List<AwardDto> Awards { get; set; } = [];

    public static SavedGame From(IReadOnlyList<Ticket> tickets, IReadOnlyList<int> drawn, PrizeLog prizes) => new()
    {
        Tickets = tickets.Select(ToDto).ToList(),
        Drawn = drawn.ToList(),
        Awards = prizes.Awards
            .Select(a => new AwardDto { Claim = a.Prize.Claim, Place = a.Prize.Place, TicketNumber = a.TicketNumber })
            .ToList(),
    };

    /// <summary>
    /// Turns the saved data back into game objects. Returns false if anything doesn't add up (a ticket that
    /// breaks the rules, repeated or out-of-range numbers), so a damaged file can never produce a bad game.
    /// Awards that point at tickets that no longer exist are dropped.
    /// </summary>
    public bool TryRestore(out IReadOnlyList<Ticket> tickets, out IReadOnlyList<int> drawn, out IReadOnlyList<Award> awards)
    {
        tickets = [];
        drawn = [];
        awards = [];

        var restoredTickets = new List<Ticket>();
        foreach (TicketDto dto in Tickets)
        {
            if (!TryFromDto(dto, out Ticket ticket))
            {
                return false;
            }

            restoredTickets.Add(ticket);
        }

        if (restoredTickets.Select(t => t.Number).Distinct().Count() != restoredTickets.Count)
        {
            return false;
        }

        if (Drawn.Any(n => n is < 1 or > NumberDrawer.MaxNumber) || Drawn.Distinct().Count() != Drawn.Count)
        {
            return false;
        }

        HashSet<int> known = restoredTickets.Select(t => t.Number).ToHashSet();

        tickets = restoredTickets;
        drawn = Drawn.ToList();
        awards = Awards
            .Where(a => known.Contains(a.TicketNumber) && Enum.IsDefined(a.Claim))
            .Select(a => new Award(new Prize(a.Claim, a.Place), a.TicketNumber))
            .ToList();
        return true;
    }

    private static TicketDto ToDto(Ticket ticket)
    {
        var rows = new int[Ticket.RowCount][];
        for (int r = 0; r < Ticket.RowCount; r++)
        {
            rows[r] = new int[Ticket.ColumnCount];
            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                rows[r][c] = ticket[r, c] ?? 0;
            }
        }

        return new TicketDto { Number = ticket.Number, Rows = rows };
    }

    private static bool TryFromDto(TicketDto dto, out Ticket ticket)
    {
        ticket = null!;

        bool shapeOk = dto.Rows is { Length: Ticket.RowCount }
            && dto.Rows.All(row => row is { Length: Ticket.ColumnCount });
        if (!shapeOk)
        {
            return false;
        }

        var cells = new int?[Ticket.RowCount, Ticket.ColumnCount];
        for (int r = 0; r < Ticket.RowCount; r++)
        {
            for (int c = 0; c < Ticket.ColumnCount; c++)
            {
                int value = dto.Rows[r][c];
                cells[r, c] = value == 0 ? null : value;
            }
        }

        var candidate = new Ticket(dto.Number, cells);
        if (!candidate.IsValid(out _))
        {
            return false;
        }

        ticket = candidate;
        return true;
    }
}

/// <summary>Reads and writes the saved game and settings as JSON files in one folder.</summary>
public sealed class GameStorage
{
    private const string GameFile = "game.json";
    private const string SettingsFile = "settings.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string directory;

    /// <param name="directory">Where to keep the files; defaults to <see cref="DefaultDirectory"/>.</param>
    public GameStorage(string? directory = null) => this.directory = directory ?? DefaultDirectory;

    /// <summary>
    /// <c>%LOCALAPPDATA%\Tambola</c>, unless the <c>TAMBOLA_DATA_DIR</c> environment variable names another
    /// folder (handy for a portable setup, or for trying the app without touching your saved data).
    /// </summary>
    public static string DefaultDirectory =>
        Environment.GetEnvironmentVariable("TAMBOLA_DATA_DIR") is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tambola");

    /// <summary>The saved game, or null if there is none or the file is unreadable.</summary>
    public SavedGame? LoadGame() => Read<SavedGame>(GameFile);

    public void SaveGame(SavedGame game) => Write(GameFile, game);

    public void DeleteGame()
    {
        string path = Path.Combine(directory, GameFile);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    /// <summary>The saved settings, or the defaults if there are none or the file is unreadable.</summary>
    public AppSettings LoadSettings() => Read<AppSettings>(SettingsFile) ?? new AppSettings();

    public void SaveSettings(AppSettings settings) => Write(SettingsFile, settings);

    private T? Read<T>(string fileName) where T : class
    {
        try
        {
            string path = Path.Combine(directory, fileName);
            return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions) : null;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return null; // a damaged or locked file must never stop the app from starting
        }
    }

    private void Write<T>(string fileName, T value)
    {
        Directory.CreateDirectory(directory);

        // Write to a temporary file first so a crash mid-save can't leave a half-written file behind.
        string path = Path.Combine(directory, fileName);
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(value, JsonOptions));
        File.Move(temp, path, overwrite: true);
    }
}
