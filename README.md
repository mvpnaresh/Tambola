# Tambola

A Windows desktop number caller for Tambola (Housie/Bingo), built with WinForms on .NET 10.

## Features

- Draws numbers 1–90 in random order, each exactly once
- Highlights drawn numbers on a 10×9 grid and shows the current number
- Announces each number aloud (Windows speech; the game still works silently if no voice is installed)
- Optional auto-draw with a configurable interval (2–60 seconds)
- Resizable window

## Requirements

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

## Project layout

- `Tambola/` – the WinForms app (`NumberDrawer` holds the game logic, `Form1` is the UI)
- `Tambola.Tests/` – xUnit tests for `NumberDrawer`
