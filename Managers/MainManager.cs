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

        var tempFolder = chart.GetTempFolder();
        File.Delete(oldAlbum.Path);

        tempFolder.MoveTo(path);
        chart.Delete();
    }

    internal static void ToMDMChart(Chart chart)
    {
        var oldAlbum = chart.Album;
        if (oldAlbum is not FolderAlbum)
        {
            PopupUtils.ShowInfo("Cannot convert a non-folder chart!");
            return;
        }

        var defName = Path.GetFileNameWithoutExtension(oldAlbum.Path);
        var name = defName;
        var tries = 1;

        while (File.Exists(Path.Combine(AlbumManager.SearchPath, $"{name}.mdm")))
        {
            name = $"{defName} ({tries})";
            tries++;
        }

        var path = Path.Combine(AlbumManager.SearchPath, $"{name}.mdm");

        var tempFolder = chart.GetTempFolder();
        Directory.Delete(oldAlbum.Path, true);

        Task.Run(async () =>
        {
            await Task.Delay(4000);
            Dispatcher.Do(() =>
            {
                ZipFile.CreateFromDirectory(
                    tempFolder.FullName,
                    path,
                    CompressionLevel.Optimal,
                    includeBaseDirectory: false
                );

                chart.Delete();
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
            Log.Error($"Failed to initialize the info for {album.AlbumName}: {ex}");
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