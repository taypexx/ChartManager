using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using CustomAlbums.Managers;
using PopupLib.UI;
using PopupLib.UI.Components;

namespace ChartManager.UI.Windows;

internal sealed class AddWindow : Window
{
    private ForumObject WebsiteButton;
    private ForumObject FileButton;
    private ForumObject EmptyButton;

    private void OnWebsiteClicked(ForumObject _)
    {
        Close();
        SystemManager.StartProcess("https://mdmc.moe/charts");
    }

    private void OnFileClicked(ForumObject _)
    {
        FileDialog.OpenFile((string path) =>
        {
            var dest = Path.Combine(AlbumManager.SearchPath, Path.GetFileName(path));
            if (File.Exists(dest))
            {
                PopupUtils.ShowInfo("Chart already exists!");
                return;
            }

            Close();
            File.Copy(path, dest);
            PopupUtils.ShowInfo($"Added {Path.GetFileNameWithoutExtension(path)}!");
        },
        new FormatGroup[] { FormatGroup.Chart, FormatGroup.ChartPack }, "Select a chart or a pack", AlbumManager.SearchPath);
    }

    private void OnEmptyClicked(ForumObject _)
    {
        Close();

        var chart = new Chart();
        UIManager.ChartWindow.Show(chart);
    }

    internal override void CreateButtons()
    {
        WebsiteButton = AddButton(Utils.PaintText("> From website", Palette.Pink1), OnWebsiteClicked);
        FileButton = AddButton(Utils.PaintText("> From file", Palette.Yellow1), OnFileClicked);
        EmptyButton = AddButton("> Create empty", OnEmptyClicked);
    }

    internal AddWindow() : base("Add a chart", null, null)
    {

    }
}
