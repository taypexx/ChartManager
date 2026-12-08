using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows;
using PopupLib.UI.Windows.Abstract;

namespace ChartManager.UI.Windows;

internal sealed class MapWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => CurrentChart?.Info;
    private ChartMap? CurrentMap;

    private ForumObject DifficultyButton;
    private ForumObject LevelDesignerButton;
    private ForumObject EditButton;
    private ForumObject LoadButton;
    private ForumObject DeleteButton;

    private readonly InputWindow DifficultyInput;
    private readonly InputWindow LevelDesignerInput;

    private readonly Confirmation DeleteConfirmation;

    internal override void Show()
    {
        Show(null);
    }

    internal void Show(ChartMap? map = null)
    {
        if (map != null)
        {
            CurrentMap = map;
        }
        if (CurrentMap == null) return;

        Title = new(CurrentMap.BmsName);
        UpdateContent(CurrentMap.ToString());
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnLevelDesignerInput(BaseWindow _)
    {
        var result = LevelDesignerInput.Result?.Trim();
        if (CurrentInfo != null && CurrentMap != null && !string.IsNullOrWhiteSpace(result))
        {
            CurrentInfo.LevelDesigners[CurrentMap.Difficulty] = result;
            CurrentInfo.SaveToTemp();
        }

        Show();
    }

    private void OnDifficultyInput(BaseWindow _)
    {
        var result = DifficultyInput.Result?.Trim();
        if (CurrentInfo != null && CurrentMap != null && !string.IsNullOrWhiteSpace(result) && result != "0")
        {
            CurrentInfo.Difficulties[CurrentMap.Difficulty] = result;
            CurrentInfo.SaveToTemp();
        }

        Show();
    }

    private void OnEdit(ForumObject _)
    {
        if (CurrentChart == null || CurrentMap == null) return;

        PopupUtils.ShowInfo($"Opening {CurrentMap.BmsName}...");
        CurrentChart.CopyHitsounds();
        SystemManager.StartProcess(Path.Combine(CurrentMap.Chart.GetTempFolder().FullName, CurrentMap.BmsName));
    }

    private void OnMapLoad(ForumObject _)
    {
        if (CurrentChart == null || CurrentMap == null) return;

        FileDialog.OpenFile((string path) => 
        {
            try
            {
                File.Copy(path, Path.Combine(CurrentChart.GetTempFolder().FullName, CurrentMap.BmsName), overwrite: true);
                CurrentMap.RefreshFromTemp();
                Refresh();
            }
            catch (Exception ex)
            {
                var msg = "Failed to load a map from file";
                Log.Error(msg, ex);
                PopupUtils.ShowInfo(msg);
            }
        },       
        FormatGroup.Map, $"Select a map for the {Utils.DifficultyNames[CurrentMap.Difficulty]} difficulty");
    }

    private void OnDelete()
    {
        if (CurrentChart == null || CurrentMap == null) return;

        CurrentChart.RemoveTempMap(CurrentMap.Difficulty);
        UIManager.MapsWindow.Show();
    }

    private void OnDeleteClicked(ForumObject _)
    {
        if (CurrentMap == null) return;

        if (CurrentMap.Difficulty == 2)
        {
            PopupUtils.ShowInfo("Cannot delete Hard difficulty");
            return;
        }

        Close();
        DeleteConfirmation.Base.Text = new($"Are you sure you want to delete {CurrentMap.BmsName}?");
        DeleteConfirmation.Show();
    }

    internal override void OnShow(BaseWindow _)
    {
        BulletinExtension.ToggleCover(true, CurrentChart.Assets.GetCover());
        base.OnShow(_);
    }

    internal override void OnClose(BaseWindow _)
    {
        BulletinExtension.ToggleCover(false);
        base.OnClose(_);
    }

    internal override void CreateButtons()
    {
        DifficultyButton = AddButton("Difficulty", DifficultyInput);
        LevelDesignerButton = AddButton("Level Designer", LevelDesignerInput);
        EditButton = AddButton(Utils.PaintText("< Edit >", Palette.Yellow1), OnEdit);
        LoadButton = AddButton(Utils.PaintText("< Load from file >", Palette.Yellow1), OnMapLoad);
        DeleteButton = AddButton(Utils.PaintText("< Delete >", Palette.Pink2), OnDeleteClicked);
    }

    internal MapWindow() : base("map.bms", null, UIManager.MapsWindow)
    {
        DifficultyInput = new() { AutoReset = true };
        LevelDesignerInput = new() { AutoReset = true };

        DifficultyInput.OnCompletion += OnDifficultyInput;
        LevelDesignerInput.OnCompletion += OnLevelDesignerInput;

        DeleteConfirmation = new("Deleting", string.Empty, OnDelete, Show);
    }
}
