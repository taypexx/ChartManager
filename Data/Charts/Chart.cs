using ChartManager.Managers;
using ChartManager.Static;
using CustomAlbums.Albums;
using CustomAlbums.Data;
using Il2CppAssets.Scripts.Database;
using PopupLib.UI;
using System.IO.Compression;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ChartManager.Data.Charts;

internal sealed class Chart
{
    private const string HitsoundsPath = $"{Main.ModName}.Assets.Template.WAVs.";

    private FileSystemWatcher MapWatcher;
    private FileSystemWatcher InfoWatcher;
    private FileSystemWatcher AssetWatcher;

    internal Album Album { get; private set; }
    internal MusicInfo MusicInfo => GlobalDataBase.dbMusicTag.GetMusicInfoFromAll(Album.Uid);

    internal ChartAssets Assets { get; private set; }
    internal ChartInfo Info { get; private set; }
    internal Dictionary<int, ChartMap> Maps { get; private set; }
    internal ChartCinema? Cinema { get; private set; }
    internal bool HasCinema => Cinema != null;

    private bool? OnWebsite;
    internal string? WebsiteId { get; private set; }
    internal bool IsRanked { get; private set; }

    private DirectoryInfo TempFolder;
    private bool HasTempHitsounds;
    internal bool Edited { get; private set; }
    private bool ListenToEdits;

    internal DirectoryInfo GetTempFolder()
    {
        if (TempFolder == null || !TempFolder.Exists)
        {
            try
            {
                var folder = SystemManager.MainDirectory.CreateSubdirectory(Album != null ? Album.Uid : Guid.NewGuid().ToString());

                if (Album != null)
                {
                    switch (Album)
                    {
                        case ArchiveAlbum:
                            ZipFile.ExtractToDirectory(Album.Path, folder.FullName, overwriteFiles: true);
                            break;
                        case PackAlbum:
                            using (var mdp = ZipFile.OpenRead(Album.Path))
                            {
                                using var openedMdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Read);
                                openedMdm.ExtractToDirectory(folder.FullName, overwriteFiles: true);
                            }
                            break;
                        case FolderAlbum:
                            foreach (var file in Directory.GetFiles(Album.Path))
                            {
                                var destination = Path.Combine(folder.FullName, Path.GetFileName(file));
                                File.Copy(file, destination, overwrite: true);
                            }
                            break;
                        default:
                            throw new Exception("Unknown album type.");
                    }
                }

                TempFolder = folder;

                InfoWatcher?.Dispose();
                InfoWatcher = new(TempFolder.FullName)
                {
                    NotifyFilter = NotifyFilters.LastWrite
                };
                InfoWatcher.Changed += OnTempInfoUpdated;
                InfoWatcher.Filter = "info.json";
                InfoWatcher.EnableRaisingEvents = true;

                MapWatcher?.Dispose();
                MapWatcher = new(TempFolder.FullName)
                {
                    NotifyFilter = NotifyFilters.LastWrite
                };
                MapWatcher.Changed += OnTempMapUpdated;
                MapWatcher.Filter = "map?.bms";
                MapWatcher.EnableRaisingEvents = true;

                AssetWatcher?.Dispose();
                AssetWatcher = new(TempFolder.FullName)
                {
                    NotifyFilter = NotifyFilters.LastWrite
                };
                AssetWatcher.Changed += OnTempAssetUpdated;
                AssetWatcher.Filter = "*.*";
                AssetWatcher.EnableRaisingEvents = true;
            }
            catch (Exception ex)
            {
                Log.Error($"Failed to copy album files of the {Album.AlbumName}", ex);
            }
        }
        return TempFolder;
    }

    private void OnTempAssetUpdated(object sender, FileSystemEventArgs args)
    {
        if (!ListenToEdits) return;

        var fileName = Path.GetFileName(args.FullPath).ToLowerInvariant();
        if (!ChartAssets.AssetNames.Contains(fileName)) return;

        Edited = true;
    }

    private void OnTempInfoUpdated(object sender, FileSystemEventArgs args)
    {
        if (!ListenToEdits) return;
        Info.RefreshFromTemp();
        Edited = true;

        if (UIManager.InfoWindow.Base.Activated)
        {
            UIManager.InfoWindow.Refresh();
        }
    }

    private void OnTempMapUpdated(object sender, FileSystemEventArgs args)
    {
        if (!ListenToEdits) return;
        try
        {
            var map = Maps.Values.First(m => m.BmsName == args.Name);
            map.RefreshFromTemp();

            if (Main.CurrentScene == "GameMain")
            {
                // Auto save edits during battle
                map.SaveToAlbum();
                PopupUtils.ShowInfo("Saved!");
            }
            else
            {
                Edited = true;
                if (UIManager.MapWindow.Base.Activated)
                {
                    UIManager.MapWindow.Refresh();
                }
            }
        }
        catch { }
    }

    internal ChartMap AddTempMap(byte difficulty)
    {
        if (Maps.ContainsKey(difficulty)) return null;

        using var stream = Main.CurrentAssembly.GetManifestResourceStream($"{Main.ModName}.Assets.Template.map.bms");
        if (stream == null) return null;

        using var reader = new StreamReader(stream);
        var templateData = reader.ReadToEnd();

        templateData = templateData
        .Replace("{NAME}", Info.Name)
        .Replace("{AUTHOR}", Info.Author)
        .Replace("{BPM}", Info.BPM)
        .Replace("{LEVEL}", "?")
        .Replace("{LEVELDESIGNER}", Info.LevelDesigners[0])
        .Replace("{SCENE}", Utils.StringFromScene(Info.BaseScene))
        .Replace("{DIFFICULTY}", Math.Clamp(difficulty, (byte)1, (byte)3).ToString())
        .Replace("{NOTESPEED}", "2");

        var map = new ChartMap(this, difficulty, true);
        Maps.Add(difficulty, map);

        WriteToTemp(map.BmsName, templateData);
        map.RefreshFromTemp();

        Info.Difficulties[difficulty] = "?";
        Info.LevelDesigners[difficulty] = "?";
        Info.SaveToTemp();

        Edited = true;
        return map;
    }

    internal void RemoveTempMap(byte difficulty)
    {
        if (!Maps.TryGetValue(difficulty, out var map)) return;

        if (difficulty == 2)
        {
            Log.Error($"Cannot remove map{difficulty}.bms!");
            return;
        }

        _ = Maps.Remove(difficulty);
        DeleteFromTemp(map.BmsName);
        DeleteFromTemp(map.TalkName);

        Info.Difficulties[difficulty] = "0";
        Info.LevelDesigners[difficulty] = Info.LevelDesigners[0];
        Info.SaveToTemp();

        Edited = true;
    }

    private bool SaveEmpty()
    {
        if (GetFromTemp(ChartAssets.CoverFile, silent: true) == null)
        {
            PopupUtils.ShowInfo("Chart doesn't have the cover");
            return false;
        }
        if (ChartAssets.DemoFiles.All(f => GetFromTemp(f, silent: true) == null))
        {
            PopupUtils.ShowInfo("Chart doesn't have the demo");
            return false;
        }
        if (ChartAssets.MusicFiles.All(f => GetFromTemp(f, silent: true) == null))
        {
            PopupUtils.ShowInfo("Chart doesn't have the music");
            return false;
        }
        if (!Maps.ContainsKey(2))
        {
            PopupUtils.ShowInfo("Chart doesn't have the Hard difficulty");
            return false;
        }
        MainManager.ToFolderChart(this);
        return true;
    }

    internal bool SaveChanges()
    {
        if (Album == null)
        {
            if (!SaveEmpty())
            {
                UIManager.ChartWindow.Show(this);
            }
            return false;
        }

        Assets.FromTempToAlbum();

        Info.RefreshFromTemp();
        Info.SaveToAlbum();

        for (byte diff = 1; diff <= 5; diff++)
        {
            if (Maps.TryGetValue(diff, out var map))
            {
                map.RefreshFromTemp();
                map.SaveToAlbum();
            }
            else
            {
                var mapName = $"map{diff}.bms";
                if (Album.HasFile(mapName))
                {
                    DeleteFromAlbum(mapName);
                }
            }
        }

        if (HasCinema)
        {
            Cinema.RefreshFromTemp();
            Cinema.SaveToAlbum();
        }

        Edited = false;
        return true;
    }

    internal void RevertChanges()
    {
        ListenToEdits = false;

        Assets.FromAlbumToTemp();

        Info.RefreshFromAlbum();
        Info.SaveToTemp();

        for (byte diff = 1; diff <= 5; diff++)
        {
            if (Album.HasFile($"map{diff}.bms"))
            {
                var map = Maps.ContainsKey(diff) ? Maps[diff] : AddTempMap(diff);
                map.RefreshFromAlbum();
                map.SaveToTemp();
            }
            else if (Maps.TryGetValue(diff, out var map))
            {
                RemoveTempMap(diff);
            }
        }

        if (HasCinema)
        {
            Cinema.RefreshFromAlbum();
            Cinema.SaveToTemp();
        }

        Edited = false;

        _ = Task.Run(async () =>
        {
            await Task.Delay(2000);
            Dispatcher.Do(() => { ListenToEdits = true; });
        });
    }

    internal void CopyHitsounds()
    {
        if (HasTempHitsounds) return;

        var tempFolder = GetTempFolder();

        foreach (var resourceName in Main.CurrentAssembly.GetManifestResourceNames().Where(n => n.StartsWith(HitsoundsPath)))
        {
            using var stream = Main.CurrentAssembly.GetManifestResourceStream(resourceName);
            if (stream == null) continue;

            var path = Path.Combine(tempFolder.FullName, resourceName[HitsoundsPath.Length..]);
            using var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
            stream.CopyTo(fileStream);
        }

        HasTempHitsounds = true;
    }

    internal string? GetFromTemp(string fileName, bool silent = false)
    {
        try
        {
            var path = Path.Combine(GetTempFolder().FullName, fileName);
            if (!File.Exists(path)) throw new FileNotFoundException("File doesn't exist.");

            return File.ReadAllText(path, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to get {fileName} from the {Album.AlbumName} temp folder", ex);
        }
        return null;
    }

    internal byte[]? GetBytesFromTemp(string fileName, bool silent = false)
    {
        try
        {
            var path = Path.Combine(GetTempFolder().FullName, fileName);
            if (!File.Exists(path)) throw new FileNotFoundException("File doesn't exist.");

            return File.ReadAllBytes(path);
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to get {fileName} from the {Album.AlbumName} temp folder", ex);
        }
        return null;
    }

    internal void WriteToTemp(string fileName, string data)
    {
        try
        {
            var path = Path.Combine(GetTempFolder().FullName, fileName);
            File.WriteAllText(path, data, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to write {fileName} to the {Album.AlbumName} temp folder", ex);
        }
    }

    internal void WriteBytesToTemp(string fileName, byte[] data)
    {
        try
        {
            var path = Path.Combine(GetTempFolder().FullName, fileName);
            File.WriteAllBytes(path, data);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to write {fileName} to the {Album.AlbumName} temp folder", ex);
        }
    }

    internal void DeleteFromTemp(string fileName, bool silent = false)
    {
        try
        {
            var path = Path.Combine(GetTempFolder().FullName, fileName);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File doesn't exist.");
            }

            File.Delete(path);
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to delete {fileName} from the {Album.AlbumName} temp folder", ex);
        }
    }

    internal string? GetFromAlbum(string fileName, bool silent = false)
    {
        if (Album == null) return null;
        try
        {
            if (!Album.HasFile(fileName))
            {
                throw new FileNotFoundException("File doesn't exist.");
            }

            switch (Album)
            {
                case ArchiveAlbum:
                    using (var mdm = ZipFile.Open(Album.Path, ZipArchiveMode.Read))
                    {
                        return SystemManager.GetFromZip(mdm, fileName);
                    }
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Read))
                    {
                        using var mdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Read);
                        return SystemManager.GetFromZip(mdm, fileName);
                    }
                case FolderAlbum:
                    var path = Path.Combine(Album.Path, fileName);
                    return File.ReadAllText(path, Encoding.UTF8);
                default:
                    throw new Exception("Unknown album type.");
            }
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to get {fileName} to the {Album.AlbumName}", ex);
        }
        return null;
    }

    internal byte[]? GetBytesFromAlbum(string fileName, bool silent = false)
    {
        if (Album == null) return null;
        try
        {
            if (!Album.HasFile(fileName))
            {
                throw new FileNotFoundException("File doesn't exist.");
            }

            switch (Album)
            {
                case ArchiveAlbum:
                    using (var mdm = ZipFile.Open(Album.Path, ZipArchiveMode.Read))
                    {
                        return SystemManager.GetBytesFromZip(mdm, fileName);
                    }
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Read))
                    {
                        using var mdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Read);
                        return SystemManager.GetBytesFromZip(mdm, fileName);
                    }
                case FolderAlbum:
                    var path = Path.Combine(Album.Path, fileName);
                    return File.ReadAllBytes(path);
                default:
                    throw new Exception("Unknown album type.");
            }
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to get {fileName} to the {Album.AlbumName}", ex);
        }
        return null;
    }

    internal void WriteToAlbum(string fileName, string data)
    {
        if (Album == null) return;
        try
        {
            switch (Album)
            {
                case ArchiveAlbum:
                    using (var mdm = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        SystemManager.WriteToZip(mdm, fileName, data);
                    }
                    break;
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        using var mdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Update);
                        SystemManager.WriteToZip(mdm, fileName, data);
                    }
                    break;
                case FolderAlbum:
                    var path = Path.Combine(Album.Path, fileName);
                    File.WriteAllText(path, data, Encoding.UTF8);
                    break;
                default:
                    throw new Exception("Unknown album type.");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to write {fileName} to the {Album.AlbumName}", ex);
        }
    }

    internal void WriteBytesToAlbum(string fileName, byte[] data)
    {
        if (Album == null) return;
        try
        {
            switch (Album)
            {
                case ArchiveAlbum:
                    using (var mdm = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        SystemManager.WriteBytesToZip(mdm, fileName, data);
                    }
                    break;
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        using var mdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Update);
                        SystemManager.WriteBytesToZip(mdm, fileName, data);
                    }
                    break;
                case FolderAlbum:
                    var path = Path.Combine(Album.Path, fileName);
                    File.WriteAllBytes(path, data);
                    break;
                default:
                    throw new Exception("Unknown album type.");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to write {fileName} to the {Album.AlbumName}", ex);
        }
    }

    internal void DeleteFromAlbum(string fileName, bool silent = false)
    {
        if (Album == null) return;
        try
        {
            switch (Album)
            {
                case ArchiveAlbum:
                    using (var mdm = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        mdm.GetEntry(fileName)?.Delete();
                    }
                    break;
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        using var mdm = Utils.GetNestedZip(mdp, ((PackAlbum)Album).PackAlbumName + ".mdm", ZipArchiveMode.Update);
                        mdm.GetEntry(fileName)?.Delete();
                    }
                    break;
                case FolderAlbum:
                    var path = Path.Combine(Album.Path, fileName);
                    File.Delete(path);
                    break;
                default:
                    throw new Exception("Unknown album type.");
            }
        }
        catch (Exception ex)
        {
            if (!silent) Log.Error($"Failed to delete {fileName} from the {Album.AlbumName}", ex);
        }
    }

    internal bool IsOnWebsite()
    {
        return OnWebsite != null && (bool)OnWebsite;
    }

    internal async Task<bool> IsOnWebsiteAsync(bool forceUpdate = true)
    {
        if (forceUpdate || OnWebsite == null)
        {
            await UpdateWebsiteInfo();
        }
        return (bool)OnWebsite;
    }

    internal async Task UpdateWebsiteInfo()
    {
        OnWebsite = false;
        using var response = await Client.GetAsync("https://api.mdmc.moe/v3/sheets/" + Album.Sheets[2].Md5, false);

        // We check for the 404 specifically, because the server might be down or anything
        if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            OnWebsite = response.IsSuccessStatusCode;
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>();
                var chartData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(body["chart"]);
                WebsiteId = chartData["id"].GetString();
                IsRanked = chartData["ranked"].GetBoolean();
            }
        }
    }

    internal void Delete()
    {
        InfoWatcher?.Dispose();
        MapWatcher?.Dispose();

        MainManager.RemoveChart(this);
        GetTempFolder().Delete(true);

        if (Album != null)
        {
            switch (Album)
            {
                case ArchiveAlbum:
                    File.Delete(Album.Path);
                    break;
                case PackAlbum:
                    using (var mdp = ZipFile.Open(Album.Path, ZipArchiveMode.Update))
                    {
                        mdp.GetEntry(((PackAlbum)Album).PackAlbumName + ".mdm")?.Delete();
                    }
                    break;
                case FolderAlbum:
                    Directory.Delete(Album.Path, recursive: true);
                    break;
                default:
                    Log.Error($"Couldn't delete {Album.AlbumName}: Unknown album type");
                    break;
            }
        }
    }

    internal Chart(Album album)
    {
        Album = album;
        Assets = new(this);
        Info = new(this);

        Maps = new();
        foreach (var (diff, _) in album.Sheets)
        {
            Maps.Add(diff, new(this, (byte)diff));
        }

        if (album.HasFile("cinema.json"))
        {
            Cinema = new(this);
        }

        IsRanked = false;
        HasTempHitsounds = false;
        Edited = false;
        ListenToEdits = true;
    }

    internal Chart()
    {
        Assets = new(this);
        Info = new(this);
        Maps = new();

        IsRanked = false;
        HasTempHitsounds = false;
        Edited = false;
        ListenToEdits = true;
    }
}
