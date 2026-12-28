using Velopack;
using Velopack.Sources;

namespace Tambola;

/// <summary>Checks GitHub Releases for a newer installed version and offers to restart into it.</summary>
internal static class UpdateService
{
    private const string RepoUrl = "https://github.com/mvpnaresh/Tambola";

    public static async Task CheckForUpdatesAsync(IWin32Window owner)
    {
        try
        {
            var manager = new UpdateManager(new GithubSource(RepoUrl, accessToken: null, prerelease: false));

            // Only installed builds can update; skip when running from source or a plain folder.
            if (!manager.IsInstalled)
            {
                return;
            }

            UpdateInfo? update = await manager.CheckForUpdatesAsync();
            if (update is null)
            {
                return;
            }

            await manager.DownloadUpdatesAsync(update);

            var answer = MessageBox.Show(
                owner,
                $"Tambola {update.TargetFullRelease.Version} is ready to install. Restart now?",
                "Update available",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (answer == DialogResult.Yes)
            {
                manager.ApplyUpdatesAndRestart(update);
            }
        }
        catch (Exception)
        {
            // Updates are best-effort (offline, rate-limited, etc.); never disturb the game.
        }
    }
}
