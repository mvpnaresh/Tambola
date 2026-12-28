using Tambola;

namespace Tambola.Tests;

/// <summary>Each test gets its own throwaway folder, removed afterwards.</summary>
public sealed class GameStorageTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "tambola-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private GameStorage Storage() => new(folder);

    private static IReadOnlyList<Ticket> SomeTickets() => new TicketGenerator(new Random(5)).Generate(8);

    // ---- Game ----

    [Fact]
    public void NoSavedGame_LoadsAsNull()
    {
        Assert.Null(Storage().LoadGame());
    }

    [Fact]
    public void SavedGameRoundTrips_TicketsDrawnNumbersAndWinners()
    {
        var tickets = SomeTickets();
        var drawn = new List<int> { 44, 3, 71, 20 };
        var prizes = new PrizeLog();
        prizes.TryAward(new Prize(ClaimType.TopLine), 2);
        prizes.TryAward(new Prize(ClaimType.FullHouse, 1), 5);
        prizes.TryAward(new Prize(ClaimType.FullHouse, 2), 6);

        Storage().SaveGame(SavedGame.From(tickets, drawn, prizes));
        SavedGame? loaded = Storage().LoadGame();

        Assert.NotNull(loaded);
        Assert.True(loaded.TryRestore(out var restoredTickets, out var restoredDrawn, out var restoredAwards));

        Assert.Equal(tickets.Count, restoredTickets.Count);
        for (int i = 0; i < tickets.Count; i++)
        {
            Assert.Equal(tickets[i].Number, restoredTickets[i].Number);
            Assert.Equal(tickets[i].Numbers, restoredTickets[i].Numbers);
            for (int r = 0; r < Ticket.RowCount; r++)
            {
                for (int c = 0; c < Ticket.ColumnCount; c++)
                {
                    Assert.Equal(tickets[i][r, c], restoredTickets[i][r, c]);
                }
            }
        }

        Assert.Equal(drawn, restoredDrawn); // order preserved
        Assert.Equal(prizes.Awards, restoredAwards);
    }

    [Fact]
    public void SavingCreatesTheFolderAndLeavesNoTemporaryFile()
    {
        Assert.False(Directory.Exists(folder));

        Storage().SaveGame(SavedGame.From(SomeTickets(), [], new PrizeLog()));

        Assert.True(File.Exists(Path.Combine(folder, "game.json")));
        Assert.Empty(Directory.GetFiles(folder, "*.tmp"));
    }

    [Fact]
    public void SavingAgainOverwritesThePreviousGame()
    {
        var storage = Storage();
        storage.SaveGame(SavedGame.From(SomeTickets(), [1, 2, 3], new PrizeLog()));

        storage.SaveGame(SavedGame.From(SomeTickets(), [9], new PrizeLog()));

        Assert.Equal(new[] { 9 }, storage.LoadGame()!.Drawn);
    }

    [Fact]
    public void DeleteGameRemovesIt_AndIsHarmlessWhenThereIsNone()
    {
        var storage = Storage();
        storage.DeleteGame(); // nothing there yet: must not throw

        storage.SaveGame(SavedGame.From(SomeTickets(), [], new PrizeLog()));
        storage.DeleteGame();

        Assert.Null(storage.LoadGame());
    }

    [Theory]
    [InlineData("")]
    [InlineData("this is not json")]
    [InlineData("{ \"Tickets\": [ { \"Number\": \"abc\" } ] }")]
    [InlineData("[1, 2, 3]")]
    public void DamagedGameFile_LoadsAsNull_InsteadOfCrashing(string contents)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "game.json"), contents);

        Assert.Null(Storage().LoadGame());
    }

    [Fact]
    public void ATicketThatBreaksTheRulesIsRejected()
    {
        var game = SavedGame.From(SomeTickets(), [], new PrizeLog());
        game.Tickets[0].Rows[0][0] = 77; // 77 can't be in column 1

        Assert.False(game.TryRestore(out var tickets, out _, out _));
        Assert.Empty(tickets);
    }

    [Fact]
    public void ATicketWithTheWrongShapeIsRejected()
    {
        var game = SavedGame.From(SomeTickets(), [], new PrizeLog());
        game.Tickets[1].Rows = game.Tickets[1].Rows.Take(2).ToArray();

        Assert.False(game.TryRestore(out _, out _, out _));
    }

    [Fact]
    public void DuplicateTicketNumbersAreRejected()
    {
        var game = SavedGame.From(SomeTickets(), [], new PrizeLog());
        game.Tickets[1].Number = game.Tickets[0].Number;

        Assert.False(game.TryRestore(out _, out _, out _));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    public void OutOfRangeDrawnNumbersAreRejected(int bad)
    {
        var game = SavedGame.From(SomeTickets(), [5], new PrizeLog());
        game.Drawn.Add(bad);

        Assert.False(game.TryRestore(out _, out _, out _));
    }

    [Fact]
    public void RepeatedDrawnNumbersAreRejected()
    {
        var game = SavedGame.From(SomeTickets(), [5, 6], new PrizeLog());
        game.Drawn.Add(5);

        Assert.False(game.TryRestore(out _, out _, out _));
    }

    [Fact]
    public void AwardsForTicketsThatDoNotExistAreDropped()
    {
        var prizes = new PrizeLog();
        prizes.TryAward(new Prize(ClaimType.TopLine), 1);
        prizes.TryAward(new Prize(ClaimType.MiddleLine), 99); // there are only 8 tickets
        var game = SavedGame.From(SomeTickets(), [], prizes);

        Assert.True(game.TryRestore(out _, out _, out var awards));

        Assert.Equal(new[] { new Award(new Prize(ClaimType.TopLine), 1) }, awards);
    }

    [Fact]
    public void AnEmptyGameRestoresCleanly()
    {
        var game = SavedGame.From([], [], new PrizeLog());

        Assert.True(game.TryRestore(out var tickets, out var drawn, out var awards));
        Assert.Empty(tickets);
        Assert.Empty(drawn);
        Assert.Empty(awards);
    }

    // ---- Settings ----

    [Fact]
    public void NoSavedSettings_GivesTheDefaults()
    {
        var settings = Storage().LoadSettings();

        Assert.True(settings.RememberGame);
        Assert.False(settings.DarkTheme);
        Assert.False(settings.Muted);
        Assert.True(settings.PhrasesEnabled);
        Assert.Equal(10, settings.AutoDrawSeconds);
        Assert.False(settings.Prizes.FourCorners);
        Assert.Equal(1, settings.Prizes.FullHouseCount);
    }

    [Fact]
    public void SettingsRoundTrip()
    {
        var settings = new AppSettings
        {
            RememberGame = false,
            DarkTheme = true,
            Muted = true,
            PhrasesEnabled = false,
            AutoDrawSeconds = 25,
            Prizes = new PrizeSettings { EarlyFive = false, TopLine = false, FourCorners = true, FullHouseCount = 3 },
        };

        Storage().SaveSettings(settings);
        var loaded = Storage().LoadSettings();

        Assert.False(loaded.RememberGame);
        Assert.True(loaded.DarkTheme);
        Assert.True(loaded.Muted);
        Assert.False(loaded.PhrasesEnabled);
        Assert.Equal(25, loaded.AutoDrawSeconds);
        Assert.False(loaded.Prizes.EarlyFive);
        Assert.False(loaded.Prizes.TopLine);
        Assert.True(loaded.Prizes.MiddleLine);
        Assert.True(loaded.Prizes.FourCorners);
        Assert.Equal(3, loaded.Prizes.FullHouseCount);
    }

    [Fact]
    public void DamagedSettingsFile_GivesTheDefaults()
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "settings.json"), "{ not valid");

        var settings = Storage().LoadSettings();

        Assert.Equal(1, settings.Prizes.FullHouseCount);
        Assert.True(settings.RememberGame);
    }

    [Fact]
    public void HandEditedNonsenseValuesAreClamped()
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(
            Path.Combine(folder, "settings.json"),
            "{ \"AutoDrawSeconds\": 9999, \"Prizes\": { \"FullHouseCount\": 50 } }");

        var settings = Storage().LoadSettings();

        Assert.Equal(60, settings.AutoDrawSeconds);
        Assert.Equal(3, settings.Prizes.FullHouseCount);
    }

    [Fact]
    public void DefaultDirectoryCanBeOverriddenWithAnEnvironmentVariable()
    {
        string? original = Environment.GetEnvironmentVariable("TAMBOLA_DATA_DIR");
        try
        {
            Environment.SetEnvironmentVariable("TAMBOLA_DATA_DIR", folder);
            Assert.Equal(folder, GameStorage.DefaultDirectory);

            Environment.SetEnvironmentVariable("TAMBOLA_DATA_DIR", null);
            Assert.EndsWith("Tambola", GameStorage.DefaultDirectory);
        }
        finally
        {
            Environment.SetEnvironmentVariable("TAMBOLA_DATA_DIR", original);
        }
    }
}
