using ChartManager.Static;
using CustomAlbums.Managers;
using Harmony;
using UnityEngine;

namespace ChartManager.Data.Charts;

internal sealed class ChartAssets
{
    private const string CoverFile = "cover.png";
    private static readonly string[] DemoFiles = { "demo.ogg", "demo.mp3" };
    private static readonly string[] MusicFiles = { "music.ogg", "music.mp3" };
    internal static readonly string[] AssetNames = DemoFiles.Concat(MusicFiles).Append(CoverFile).ToArray();

    internal readonly Chart Chart;

    internal Sprite? AlbumCover => Chart.Album == null ? null : Chart.Album.Cover;
    private Sprite? Cover;
    internal Sprite? GetCover()
    {
        if (Cover == null)
        {
            Cover = AlbumCover;
        }
        return Cover;
    }

    internal AudioClip? AlbumDemo => Chart.Album == null ? null : Chart.Album.Demo;
    private AudioClip? Demo;
    internal AudioClip? GetDemo()
    {
        if (Demo == null)
        {
            Demo = AlbumDemo;
        }
        return Demo;
    }

    internal AudioClip? AlbumMusic => Chart.Album == null ? null : Chart.Album.Music;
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
            var name = $"{Chart.Album.AlbumName}_ChartManagerAudio";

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
        if (Chart.Album == null) return;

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
        var cover = Chart.GetFromAlbum(CoverFile);
        if (cover != null)
        {
            Chart.WriteToTemp(CoverFile, cover);
        }
        Cover = AlbumCover;

        // Demo
        foreach (var demoFile in DemoFiles)
        {
            var demo = Chart.GetFromAlbum(demoFile, true);
            if (demo != null)
            {
                Chart.WriteToTemp(demoFile, demo);
                break;
            }
        }
        Demo = AlbumDemo;

        // Music
        foreach (var musicFile in MusicFiles)
        {
            var music = Chart.GetFromAlbum(musicFile, true);
            if (music != null)
            {
                Chart.WriteToTemp(musicFile, music);
                break;
            }
        }
        Music = AlbumMusic;
    }

    internal void FromTempToAlbum()
    {
        if (Chart.Album == null) return;

        // Cover
        var cover = Chart.GetFromTemp(CoverFile);
        if (cover != null)
        {
            Chart.WriteToAlbum(CoverFile, cover);
        }

        // Demo
        foreach (var demoFile in DemoFiles)
        {
            var demo = Chart.GetFromTemp(demoFile, true);
            if (demo != null)
            {
                Chart.WriteToAlbum(demoFile, demo);
                break;
            }
        }

        // Music
        foreach (var musicFile in MusicFiles)
        {
            var music = Chart.GetFromTemp(musicFile, true);
            if (music != null)
            {
                Chart.WriteToAlbum(musicFile, music);
                break;
            }
        }
    }

    internal ChartAssets(Chart chart)
    {
        Chart = chart;
    }
}
