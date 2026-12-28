# Tambola

A Windows desktop number caller for Tambola (Housie/Bingo), built with WinForms on .NET 10.

## Features

- Draws numbers 1–90 in random order, each exactly once
- Highlights drawn numbers on a 10×9 grid and shows the current number
- Announces each number aloud (Windows speech; the game still works silently if no voice is installed)
- Traditional called-out phrases ("Two little ducks, 22"), shown on screen and spoken; toggle with `P`
- Optional auto-draw with a configurable interval (2–60 seconds)
- **Pause** freezes the whole game (manual and auto draws) while you check a claim, with a "PAUSED" banner on screen; **Undo** takes back an accidental draw
- **Ticket generator** (`Tickets...` button or `T`): creates valid standard Tambola tickets (3×9, five numbers per row, column ranges 1–9 … 80–90). Tickets come in sets of six that together use every number 1–90 exactly once, and can be exported as a print-ready web page (six tickets per A4 page; print or save as PDF from the browser)
- **Claim checking** (`Check claim...` button or `C`): enter a player's ticket number and the prize they claim. The app shows their ticket with the called numbers highlighted and says whether the claim is valid, which numbers are missing if not, and which call completed it, so a late claim is easy to spot. A valid claim can be awarded; each prize can be awarded only once per game
- **Configurable prizes** (`Options...` or `O`): choose which prizes are played for: Early Five, Top/Middle/Bottom Line, **Four Corners** (first and last number of the top and bottom rows), and **0–3 Full Houses**. With several Full Houses they are awarded in order (1st, 2nd, 3rd) and one ticket can't win two of them
- **Saved between runs:** your tickets, the numbers called so far and the winners are saved after every change, so closing the app (or a crash) doesn't lose the game; it picks up where you left off. Your preferences (prizes, dark theme, mute, phrases, auto-draw interval) are remembered too. Turn off "Remember the game" in Options to start fresh each time
- "Previous numbers" strip under the current number, showing the last 5 calls so nobody misses one
- Resizable window; numbers scale with the window
- Big-screen mode (borderless fullscreen, controls hidden) and a dark theme, for projectors and TVs

## Keyboard shortcuts

| Key | Action |
| --- | --- |
| `Space` | Draw the next number |
| `U` | Undo the last draw (the number goes back into the pool) |
| `H` | Pause/resume the game (hold) |
| `A` | Start/stop auto-draw |
| `R` | Reset the game (asks for confirmation) |
| `D` | Toggle dark theme |
| `P` | Turn called-out phrases on/off |
| `T` | Open the ticket generator |
| `C` | Check a claim against a ticket |
| `O` | Options: prizes and saving |
| `M` | Mute/unmute sound and speech |
| `F11` | Toggle big-screen mode (`Esc` also exits it) |

## Install

Download `Tambola-win-Setup.exe` from the [latest release](https://github.com/mvpnaresh/Tambola/releases/latest) and run it. No .NET install needed. The app checks for updates on startup and offers to restart into new versions.

> The installer is not code-signed yet, so Windows SmartScreen may show an "unknown publisher" warning. Click **More info → Run anyway**.

## Where your data is kept

The saved game (`game.json`) and preferences (`settings.json`) live in `%LOCALAPPDATA%\Tambola`. To keep them somewhere else (for example on a USB stick, or to try the app without touching your saved game), set the `TAMBOLA_DATA_DIR` environment variable to a folder before starting it. Delete the folder to reset everything. A damaged file is ignored rather than crashing the app.

## Requirements (to build from source)

- Windows (uses WinForms and `System.Speech`)
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run

```powershell
dotnet run --project Tambola
```

## Test

```powershell
dotnet test
```

## Releasing

GitHub Actions tests the code, builds a self-contained installer with [Velopack](https://velopack.io), and publishes it to GitHub Releases. Start it either way:

**In the browser (no git needed):** open the repo's **Actions** tab, choose **Release** in the left list, click **Run workflow**, type the new version (for example `1.0.1`, without a leading `v`) and run it. It must be run from the `master` branch, and it stops if that version already exists. The workflow creates the `v1.0.1` tag and the release for you.

**From a terminal:** push a version tag.

```powershell
git tag v1.0.1
git push origin v1.0.1
```

Either way, installed copies of the app find the new release the next time they start and offer to update.

## Project layout

- `Tambola/` – the WinForms app (`NumberDrawer` holds the game logic, `NumberCalls` the called-out phrases, `Ticket`/`TicketGenerator`/`TicketHtml` the tickets, `ClaimChecker`/`PrizeLog`/`PrizeSettings` the claim rules and prizes, `GameStorage` the saving, `Form1` is the UI)
- `Tambola.Tests/` – xUnit tests for the game logic, phrases and tickets
