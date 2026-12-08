using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;

namespace ChartManager.UI.Windows;

internal sealed class AssetsWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    internal ChartAssets? CurrentAssets => CurrentChart?.Assets;

    private ForumObject CoverButton;
    private ForumObject DemoButton;
    private ForumObject MusicButton;

    internal override void Show()
    {
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnCoverSelect(ForumObject _)
    {
        FileDialog.OpenFile(new ((string path) => 
        {
            if (CurrentAssets == null || !File.Exists(path)) return;

            File.Copy(path, Path.Combine(CurrentChart.GetTempFolder().FullName, $"cover{Path.GetExtension(path)}"));
        }), 
        FormatGroup.Cover);
    }

    private void OnDemoSelect(ForumObject _)
    {
        FileDialog.OpenFile(new((string path) =>
        {
            if (CurrentAssets == null || !File.Exists(path)) return;

            File.Copy(path, Path.Combine(CurrentChart.GetTempFolder().FullName, $"demo{Path.GetExtension(path)}"));
        }),
        FormatGroup.Demo);
    }

    private void OnMusicSelect(ForumObject _)
    {
        FileDialog.OpenFile(new((string path) =>
        {
            if (CurrentAssets == null || !File.Exists(path)) return;

            File.Copy(path, Path.Combine(CurrentChart.GetTempFolder().FullName, $"music{Path.GetExtension(path)}"));
        }),
        FormatGroup.Music);
    }

    internal override void OnShow(BaseWindow _)
    {
        BulletinExtension.ToggleCover(true, CurrentAssets?.GetCover());
        base.OnShow(_);
    }

    internal override void OnClose(BaseWindow _)
    {
        BulletinExtension.ToggleCover(false);
        base.OnClose(_);
    }

    internal override void CreateButtons()
    {
        CoverButton = AddButton("Cover", OnCoverSelect);
        DemoButton = AddButton("Demo", OnDemoSelect);
        MusicButton = AddButton("Music", OnMusicSelect);
    }

    internal AssetsWindow() : base("Assets", null, UIManager.ChartWindow)
    {

    }
}
