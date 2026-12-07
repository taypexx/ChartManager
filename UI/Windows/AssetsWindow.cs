using ChartManager.Data.Charts;
using ChartManager.Managers;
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

    private void OnCoverSelect(ForumObject _)
    {

    }

    private void OnDemoSelect(ForumObject _)
    {

    }

    private void OnMusicSelect(ForumObject _)
    {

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
        CoverButton = AddButton("Cover", OnCoverSelect);
        DemoButton = AddButton("Demo", OnDemoSelect);
        MusicButton = AddButton("Music", OnMusicSelect);
    }

    internal AssetsWindow() : base("Assets", null, UIManager.ChartWindow)
    {

    }
}
