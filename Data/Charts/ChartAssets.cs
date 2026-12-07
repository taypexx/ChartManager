using UnityEngine;

namespace ChartManager.Data.Charts;

internal class ChartAssets
{
    private const string CoverFile = "cover.png";
    private static readonly string[] DemoFiles = { "demo.ogg", "demo.mp3" };
    private static readonly string[] MusicFiles = { "music.ogg", "music.mp3" };

    internal Chart Chart;
    internal Sprite Cover;
    internal AudioClip Demo;
    internal AudioClip Music;

    internal void RefreshFromTemp()
    {

    }

    internal void RefreshFromAlbum()
    {
        var album = Chart.Album;
        if (album == null) return;

        Cover = album.Cover;
        Demo = album.Demo;
        Music = album.Music;
    }

    internal void SaveToTemp()
    {

    }

    internal void SaveToAlbum()
    {
        
    }

    internal ChartAssets(Chart chart)
    {
        Chart = chart;
        RefreshFromAlbum();
    }
}
