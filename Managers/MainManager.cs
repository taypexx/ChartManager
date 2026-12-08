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
using System.Security;

namespace ChartManager.Managers;

internal static class MainManager
{
    internal static Dictionary<string, Chart> Charts = new();
    internal static string CurrentUid => GlobalDataBase.dbMusicTag.CurMusicInfo().uid;

    // TODO: Remove later
    private static MessageWindow RestartMessage = new(new("Done. Restart Muse Dash to access the chart.")) { AutoReset = true };

    internal static void ToFolderChart(Chart chart)
    {
        var oldAlbum = chart.Album;
        if (oldAlbum is PackAlbum)
        {
            PopupUtils.ShowInfo("Cannot convert a pack chart!");
            return;
        }

        var defPath = Path.Combine(AlbumManager.SearchPath, Path.GetFileNameWithoutExtension(oldAlbum.Path));
        var path = defPath;
        var tries = 1;

        while (Directory.Exists(path))
        {
            path = $"{defPath} ({tries})";
            tries++;
        }

        var success = true;
        PnlCloudExtension.Start("Converting...");

        Task.Run(async () =>
        {
            try
            {
                DirectoryInfo folder = null;
                Dispatcher.Do(() =>
                {
                    try
                    {
                        var tempPath = Path.Combine(SystemManager.TempDirectory.FullName, oldAlbum.AlbumName);
                        folder = SystemManager.CopyDirectoryRecursively(chart.GetTempFolder().FullName, tempPath);

                        chart.Delete();
                    }
                    catch (Exception ex)
                    {
                        success = false;
                        Log.Error("Failed to convert MDM to a folder", ex);
                    }
                });

                await Task.Delay(1500);

                if (folder != null)
                {
                    folder.MoveTo(path);
                    // HotReloadManaget.AlbumsToAdd.Enqueue(path)...
                }
            }
            catch (Exception ex)
            {
                success = false;
                Log.Error("Failed to convert MDM to a folder", ex);
            }

            Dispatcher.Do(() =>
            {
                PnlCloudExtension.Finish(success);
                if (success)
                    RestartMessage.Show();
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

        var success = true;
        PnlCloudExtension.Start("Converting...");

        Task.Run(async () => 
        {
            try
            {
                string tempPath = null;
                Dispatcher.Do(() =>
                {
                    try
                    {
                        tempPath = Path.Combine(SystemManager.TempDirectory.FullName, $"{oldAlbum.AlbumName}.mdm");
                        ZipFile.CreateFromDirectory(chart.GetTempFolder().FullName, tempPath, CompressionLevel.NoCompression, includeBaseDirectory: false);

                        chart.Delete();
                        // HotReloadManaget.AlbumsToRemove.Enqueue(path)...
                    }
                    catch (Exception ex)
                    {
                        success = false;
                        Log.Error("Failed to convert folder to an MDM", ex);
                    }
                });

                await Task.Delay(1500);

                if (tempPath != null) 
                    File.Move(tempPath, path, overwrite: true);
            }
            catch (Exception ex)
            {
                success = false;
                Log.Error("Failed to convert folder to an MDM", ex);
            }

            Dispatcher.Do(() =>
            {
                PnlCloudExtension.Finish(success);
                if (success)
                    RestartMessage.Show();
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
            var info = new Chart(album);
            Charts.Add(album.Uid, info);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to initialize the info for {album.AlbumName}", ex);
        }
    }

    internal static void RemoveChart(Chart chart)
    {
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