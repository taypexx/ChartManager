using ChartManager.Managers;
using ChartManager.Static;
using UnityEngine;

namespace ChartManager.Data.Charts;

internal sealed class ChartMap
{
    internal readonly Chart Chart;
    internal string BmsData;
    internal string? TalkData;
    internal string BmsName => $"map{Difficulty}.bms";
    internal string TalkName => $"map{Difficulty}.talk";
    internal byte Difficulty;
    internal string Level => Chart.Info.Difficulties[Difficulty];
    internal string LevelDesigner => Chart.Info.LevelDesigners[Difficulty];
    internal NoteSpeed InitialSpeed;
    internal Scene InitialScene;
    internal float InitialBPM;

    public override string ToString()
    {
        return $"<color={Utils.ColorToHex(Color.white)}>map{Difficulty}.bms</color>\n"
                + Utils.GetNiceLine("Difficulty", $"{Utils.DifficultyNames[Difficulty]} {Level}★", Palette.Pink1, Color.white)
                + Utils.GetNiceLine("Level Designer", LevelDesigner, Palette.Pink1, Color.white)
                + Utils.GetNiceLine("Initial Speed", ((byte)InitialSpeed).ToString(), Palette.Pink1, Color.white);
    }

    internal void Edit()
    {
        Chart.CopyHitsounds();
        SystemManager.StartProcess(Path.Combine(Chart.GetTempFolder().FullName, BmsName));
    }

    private void RefreshExtra()
    {
        var lines = BmsData.Split('\n');

        try
        {
            var speedLine = lines.First((l) => l.StartsWith("#PLAYER"));
            InitialSpeed = Enum.TryParse(speedLine.Split(' ')[1], out NoteSpeed speed)
                ? speed
                : NoteSpeed.Speed2;
        }
        catch { InitialSpeed = NoteSpeed.Speed2; }

        try
        {
            var sceneLine = lines.First((l) => l.StartsWith("#GENRE"));
            InitialScene = Enum.TryParse(sceneLine.Split(' ')[1], out Scene scene)
                ? scene
                : Scene.SpaceStation;
        }
        catch { InitialScene = Scene.SpaceStation; }

        try
        {
            var bpmLine = lines.First((l) => l.StartsWith("#BPM"));
            InitialBPM = float.TryParse(bpmLine.Split(' ')[1], out var bpm)
                ? bpm
                : 120f;
        }
        catch { InitialBPM = 120f; }
    }

    internal void RefreshFromTemp()
    {
        try
        {
            BmsData = Chart.GetFromTemp(BmsName);
            RefreshExtra();

            TalkData = Chart.GetFromTemp(TalkName, true);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to refresh {Chart.Album.AlbumName} {BmsName} from the temp folder", ex);
        }
    }

    internal void RefreshFromAlbum()
    {
        try
        {
            BmsData = Chart.GetFromAlbum(BmsName);
            RefreshExtra();

            TalkData = Chart.GetFromAlbum(TalkName, true);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to refresh {Chart.Album.AlbumName} {BmsName} from the album", ex);
        }
    }

    internal void SaveToTemp()
    {
        try
        {
            Chart.WriteToTemp(BmsName, BmsData);

            if (TalkData != null)
            {
                Chart.WriteToTemp(TalkName, TalkData);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to save {Chart.Album.AlbumName} {BmsName} to the temp folder", ex);
        }
    }

    internal void SaveToAlbum()
    {
        try
        {
            Chart.WriteToAlbum(BmsName, BmsData);

            if (TalkData != null)
            {
                Chart.WriteToAlbum(TalkName, TalkData);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to save {Chart.Album.AlbumName} {BmsName} to the album", ex);
        }
    }

    internal ChartMap(Chart chart, byte difficulty, bool empty = false)
    {
        Chart = chart;
        Difficulty = difficulty;

        if (!empty) RefreshFromAlbum();
    }
}
