using UnityEngine;

namespace ChartManager.Data.Charts;

internal sealed class ChartAssets
{
    private const string CoverFile = "cover.png";
    private static readonly string[] DemoFiles = { "demo.ogg", "demo.mp3" };
    private static readonly string[] MusicFiles = { "music.ogg", "music.mp3" };

    internal readonly Chart Chart;

    internal Sprite? AlbumCover => Chart.Album == null ? null : Chart.Album.Cover;
    private Sprite? Cover;
    internal Sprite? GetCover()
    {
        return Cover == null ? AlbumCover : Cover;
    }

    internal AudioClip? AlbumDemo => Chart.Album == null ? null : Chart.Album.Demo;
    private AudioClip? Demo;
    internal AudioClip? GetDemo()
    {
        return Demo == null ? AlbumDemo : Demo;
    }

    internal AudioClip? AlbumMusic => Chart.Album == null ? null : Chart.Album.Music;
    private AudioClip? Music;
    internal AudioClip? GetMusic()
    {
        return Music == null ? AlbumMusic : Music;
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
