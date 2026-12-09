using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using CustomAlbums.Albums;
using CustomAlbums.Managers;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;
using PopupLib.UI.Windows.Interfaces;

namespace ChartManager.UI.Windows;

internal sealed class ChartWindow : Window
{
    private ForumObject AssetsButton;
    private ForumObject InfoButton;
    private ForumObject MapsButton;
    private ForumObject CinemaButton;
    private ForumObject SaveButton;
    private ForumObject RevertButton;
    private ForumObject ShowInExplorerButton;
    private ForumObject SaveMDMButton;
    private ForumObject ConvertToFolderButton;
    private ForumObject DeleteButton;

    private readonly Confirmation SaveConfirmation;
    private readonly Confirmation RevertConfirmation;
    private readonly Confirmation NonFolderConfirmation;
    private readonly Confirmation SaveMDMConfirmation;
    private readonly Confirmation DeleteConfirmation;

    internal Chart? CurrentChart { get; private set; }

    internal override void Show()
    {
        Show(null);
    }

    internal void Show(Chart? chart = null)
    {
        if (chart != null) CurrentChart = chart;
        if (CurrentChart == null) return;

        RemoveButtons();
        CreateButtons();

        Title = new(CurrentChart.Info.Name + (CurrentChart.Edited ? "*" : string.Empty));
        UpdateContent(CurrentChart.Info.ToString());
        UpdateBanner(CurrentChart.Info.BaseScene.ToString() + ".png");

        base.Show();
    }

    private void OnSaveConfirm()
    {
        if (!CurrentChart.SaveChanges()) return;
        Show();
        PopupUtils.ShowInfo("Saved!");
    }

    private void OnRevertConfirm()
    {
        CurrentChart.RevertChanges();
        Show();
        PopupUtils.ShowInfo("Reverted!");
    }

    private void OnDeleteConfirm()
    {
        if (CurrentChart.Album != null)
        {
            var prevMusicIndex = CurrentChart.MusicInfo.musicIndex - 1;
            if (prevMusicIndex < 0) prevMusicIndex = 2;

            var prevUid = $"{AlbumManager.Uid}-{prevMusicIndex}";

            CurrentChart.Delete();
            PnlStageExtension.JumpToChart(prevUid);
        }
        CurrentChart = null;

        Close();
        PopupUtils.ShowInfo("Deleted!");
    }

    private void OnConvertToFolder()
    {
        if (CurrentChart == null) return;
        MainManager.ToFolderChart(CurrentChart);
    }

    private void OnConvertToMDM()
    {
        if (CurrentChart == null) return;
        _ = CurrentChart.SaveChanges();
        MainManager.ToMDMChart(CurrentChart);
    }

    private void OnShowInExplorer(ForumObject _)
    {
        if (CurrentChart == null) return;
        SystemManager.StartProcess("explorer.exe", $"/select,\"{Path.GetFullPath(CurrentChart.Album.Path)}\"");
    }

    internal override void OnShow(BaseWindow _)
    {
        BulletinExtension.ToggleCover(true, CurrentChart.Assets.GetCover());
        base.OnShow(_);
    }

    internal override void OnClick(IListWindow _, int objectIndex)
    {
        var button = Base.ForumObjects[objectIndex];

        if (CurrentChart != null && CurrentChart.Album != null && CurrentChart.Album is not FolderAlbum)
        {
            if (!(button == ShowInExplorerButton || button == DeleteButton))
            {
                Close();
                NonFolderConfirmation.Show();
                return;
            }
        }

        base.OnClick(_, objectIndex);
    }

    internal override void CreateButtons()
    {
        var isFolder = CurrentChart != null && CurrentChart.Album is FolderAlbum;

        AssetsButton = AddButton("Assets", UIManager.AssetsWindow);
        InfoButton = AddButton("Info", UIManager.InfoWindow);
        MapsButton = AddButton("Maps", UIManager.MapsWindow);
        //CinemaButton = AddButton("Cinema");

        if (CurrentChart.Edited)
        {
            SaveButton = AddButton(Utils.PaintText("< Save >", Palette.Yellow1), SaveConfirmation);

            if (CurrentChart.Album != null)
            {
                RevertButton = AddButton(Utils.PaintText("< Revert >", Palette.Yellow1), RevertConfirmation);
            }
        }

        if (CurrentChart.Album != null)
        {
            ShowInExplorerButton = AddButton(Utils.PaintText("< Show in Explorer >", Palette.Yellow1), OnShowInExplorer);

            if (isFolder)
            {
                SaveMDMButton = AddButton(Utils.PaintText("< Save as MDM >", Palette.Yellow1), SaveMDMConfirmation);
            }
            else
            {
                ConvertToFolderButton = AddButton(Utils.PaintText("< Convert to Folder >", Palette.Yellow1), NonFolderConfirmation);
            }
        }

        DeleteButton = AddButton(Utils.PaintText("< Delete >", Palette.Pink2), DeleteConfirmation);
    }

    internal ChartWindow() : base("Chart Editor", null, null)
    {
        SaveConfirmation = new("Saving", "Save the chart? This action will overwrite existing data.", OnSaveConfirm, Show);
        RevertConfirmation = new("Reverting", "Revert changes? This action cannot be undone.", OnRevertConfirm, Show);
        NonFolderConfirmation = new("Converting", "This chart is not a folder chart. Would you like to convert it?", OnConvertToFolder, Show);
        SaveMDMConfirmation = new("Saving as MDM", "The chart will be saved as an MDM archive and will not be editable. Would you like to proceed?", OnConvertToMDM, Show);
        DeleteConfirmation = new("Deleting", "Delete the chart? This action cannot be undone.", OnDeleteConfirm, Show);
    }
}
