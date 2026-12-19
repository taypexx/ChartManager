using ChartManager.Data.Charts;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using CustomAlbums.Albums;
using CustomAlbums.Data;
using CustomAlbums.Managers;
using HarmonyLib;
using Il2CppAssets.Scripts.Database;
using PopupLib.UI;
using PopupLib.UI.Windows;
using System.IO.Compression;
using System.Reflection;

namespace ChartManager.Managers;

internal static class MainManager
{
    internal static Dictionary<string, Chart> Charts = new();
    internal static string CurrentUid => GlobalDataBase.dbMusicTag.CurMusicInfo().uid;

    // TODO: Remove later
    private static readonly MessageWindow RestartMessage = new(new("Done. Restart Muse Dash to access the chart.")) { AutoReset = true };

    internal static void ToFolderChart(Chart chart)
    {
        var oldAlbum = chart.Album;
        if (oldAlbum is PackAlbum)
        {
            PopupUtils.ShowInfo("Cannot convert a pack chart!");
            return;
        }

        var defPath = Path.Combine(AlbumManager.SearchPath, Path.GetFileNameWithoutExtension(oldAlbum != null ? oldAlbum.Path : chart.Info.Name));
        var path = defPath;
        var tries = 1;

        while (Directory.Exists(path))
        {
            path = $"{defPath} ({tries})";
            tries++;
        }

        PnlCloudExtension.Start("Saving...");

        _ = Task.Run(async () =>
        {
            var completion = new TaskCompletionSource<bool>();
            DirectoryInfo folder = null;

            Dispatcher.Do(() =>
            {
                try
                {
                    var tempPath = Path.Combine(SystemManager.TempDirectory.FullName, oldAlbum != null ? oldAlbum.AlbumName : Guid.NewGuid().ToString());
                    folder = SystemManager.CopyDirectoryRecursively(chart.GetTempFolder().FullName, tempPath);

                    chart.Delete();
                    completion.SetResult(true);
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to convert MDM to a folder", ex);
                    completion.SetResult(false);
                }
            });

            await completion.Task;

            Dispatcher.Do(() =>
            {
                folder?.MoveTo(path);

                PnlCloudExtension.Finish(completion.Task.Result);
                if (completion.Task.Result)
                    _ = RestartMessage.Show();
                else
                    PopupUtils.ShowInfo("Failed to convert the chart");
            });
        });
    }

    internal static void ToMDMChart(Chart chart)
    {
        var oldAlbum = chart.Album;
        if (oldAlbum is not FolderAlbum)
        {
            PopupUtils.ShowInfo("Cannot convert a non-folder chart!");
            return;
        }

        var defPath = Path.Combine(AlbumManager.SearchPath, Path.GetFileNameWithoutExtension(oldAlbum.Path));
        var path = defPath;
        var tries = 1;

        while (File.Exists(path + ".mdm"))
        {
            path = $"{defPath} ({tries})";
            tries++;
        }
        path += ".mdm";

        PnlCloudExtension.Start("Saving...");

        _ = Task.Run(async () =>
        {
            var completion = new TaskCompletionSource<bool>();
            string tempPath = null;

            Dispatcher.Do(() =>
            {
                try
                {
                    tempPath = Path.Combine(SystemManager.TempDirectory.FullName, $"{oldAlbum.AlbumName}.mdm");
                    ZipFile.CreateFromDirectory(chart.GetTempFolder().FullName, tempPath, CompressionLevel.NoCompression, includeBaseDirectory: false);

                    chart.Delete();
                    // HotReloadManaget.AlbumsToRemove.Enqueue(path)...
                    completion.SetResult(true);
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to convert folder to an MDM", ex);
                    completion.SetResult(false);
                }
            });

            await completion.Task;

            if (tempPath != null)
                File.Move(tempPath, path, overwrite: true);

            Dispatcher.Do(() =>
            {
                PnlCloudExtension.Finish(completion.Task.Result);
                if (completion.Task.Result)
                    _ = RestartMessage.Show();
                else
                    PopupUtils.ShowInfo("Failed to convert the chart");
            });
        });
    }

    internal static Chart? GetChart(string uid)
    {
        return Charts.TryGetValue(uid, out var chart) ? chart : null;
    }

    internal static void InitChart(Album album)
    {
        try
        {
            var chart = new Chart(album);
            Charts.Add(album.Uid, chart);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to initialize chart for {album.AlbumName}", ex);
        }
    }

    internal static void RemoveChart(Chart chart)
    {
        if (chart.Album == null) return;
        var key = chart.Album.Uid;
        if (!Charts.ContainsKey(key)) return;
        _ = Charts.Remove(key);
    }
}

[HarmonyPatch]
internal static class AlbumManagerLoadPatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        return typeof(AlbumManager).GetMethods().Where(m => m.Name == nameof(AlbumManager.LoadOne));
    }

    private static void Postfix(Album __result)
    {
        MainManager.InitChart(__result);
    }
}