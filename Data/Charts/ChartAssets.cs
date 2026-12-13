using ChartManager.Static;
using CustomAlbums.Managers;
using UnityEngine;

namespace ChartManager.Data.Charts;

internal sealed class ChartAssets
{
    internal const string CoverFile = "cover.png";
    internal static readonly string[] DemoFiles = { "demo.ogg", "demo.mp3" };
    internal static readonly string[] MusicFiles = { "music.ogg", "music.mp3" };
    internal static readonly string[] AssetNames = DemoFiles.Concat(MusicFiles).Append(CoverFile).ToArray();

    internal readonly Chart Chart;

    internal Sprite? AlbumCover => Chart.Album == null ? CustomAlbums.Data.Album.DefaultCover : Chart.Album.Cover;
    private Sprite? Cover;
    internal Sprite? GetCover()
    {
        if (Cover == null)
        {
            Cover = AlbumCover;
        }
        return Cover;
    }

    internal AudioClip? AlbumDemo => Chart.Album?.Demo;
    private AudioClip? Demo;
    internal AudioClip? GetDemo()
    {
        if (Demo == null)
        {
            Demo = AlbumDemo;
        }
        return Demo;
    }

    internal AudioClip? AlbumMusic => Chart.Album?.Music;
    private AudioClip? Music;
    internal AudioClip? GetMusic()
    {
        if (Music == null)
        {
            Music = AlbumMusic;
        }
        return Music;
    }

    private Sprite? BuildCoverFromPath(string path)
    {
        try
        {
            var bytes = File.ReadAllBytes(path);
            var tex = new Texture2D(2, 2, TextureFormat.ARGB32, false);

            if (!tex.LoadImage(bytes))
            {
                Texture2D.Destroy(tex);
                throw new Exception("Couldn't create a texture");
            }

            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            sprite.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            return sprite;
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to build the cover from {path}", ex);
        }
        return null;
    }

    private AudioClip? BuildAudioFromPath(string path)
    {
        try
        {
            var isOgg = path.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase);
            var bytes = File.ReadAllBytes(path);
            var ms = new MemoryStream(bytes);
            var name = $"{(Chart.Album != null ? Chart.Album.AlbumName : Guid.NewGuid().ToString())}_ChartManagerAudio";

            var clip = isOgg ? AudioManager.LoadClipFromOgg(ms, name) : AudioManager.LoadClipFromMp3(ms, name);
            return clip;
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to build the audio from {path}", ex);
        }
        return null;
    }

    internal void FromPathToTemp(string assetName, string path)
    {
        var targetPath = Path.Combine(Chart.GetTempFolder().FullName, $"{assetName}{Path.GetExtension(path)}");
        File.Copy(path, targetPath, overwrite: true);

        switch (assetName)
        {
            case "cover":
                var cover = BuildCoverFromPath(path);
                if (cover != null)
                {
                    if (Cover != null && Cover != AlbumCover)
                    {
                        Sprite.Destroy(Cover);
                    }
                    Cover = cover;
                }
                break;
            case "demo":
                var demo = BuildAudioFromPath(path);
                if (demo != null)
                {
                    if (Demo != null && Demo != AlbumDemo)
                    {
                        AudioClip.Destroy(Demo);
                    }
                    Demo = demo;
                }
                break;
            case "music":
                var music = BuildAudioFromPath(path);
                if (music != null)
                {
                    if (Music != null && Music != AlbumMusic)
                    {
                        AudioClip.Destroy(Music);
                    }
                    Music = music;
                }
                break;
            default:
                Log.Warning($"Unknown asset: {assetName}");
                break;
        }
    }

    internal void FromAlbumToTemp()
    {
        if (Chart.Album == null) return;

        // Cover
        var cover = Chart.GetBytesFromAlbum(CoverFile);
        if (cover != null)
        {
            Chart.WriteBytesToTemp(CoverFile, cover);
        }
        Cover = null;

        // Demo
        foreach (var demoFile in DemoFiles)
        {
            var demo = Chart.GetBytesFromAlbum(demoFile, true);
            if (demo != null)
            {
                Chart.WriteBytesToTemp(demoFile, demo);
                break;
            }
        }
        Demo = null;

        // Music
        foreach (var musicFile in MusicFiles)
        {
            var music = Chart.GetBytesFromAlbum(musicFile, true);
            if (music != null)
            {
                Chart.WriteBytesToTemp(musicFile, music);
                break;
            }
        }
        Music = null;
    }

    internal void FromTempToAlbum()
    {
        if (Chart.Album == null) return;

        // Cover
        var cover = Chart.GetBytesFromTemp(CoverFile);
        if (cover != null)
        {
            Chart.WriteBytesToAlbum(CoverFile, cover);
        }

        // Demo
        foreach (var demoFile in DemoFiles)
        {
            var demo = Chart.GetBytesFromTemp(demoFile, true);
            if (demo != null)
            {
                Chart.WriteBytesToAlbum(demoFile, demo);
                break;
            }
        }

        // Music
        foreach (var musicFile in MusicFiles)
        {
            var music = Chart.GetBytesFromTemp(musicFile, true);
            if (music != null)
            {
                Chart.WriteBytesToAlbum(musicFile, music);
                break;
            }
        }
    }

    internal ChartAssets(Chart chart)
    {
        Chart = chart;
    }
}
