using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using CustomAlbums.Data;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows;

internal sealed class SceneEggWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private InfoWindow InfoWindow => UIManager.InfoWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => InfoWindow.CurrentInfo;
    private readonly Dictionary<ForumObject, SceneEgg.SceneEggs> ButtonsSceneEggs;

    internal override void Show()
    {
        var curEgg = CurrentInfo.SceneEgg;
        UpdateContent(Utils.GetNiceLine("Current Scene Egg", curEgg.ToString(), Palette.Pink1, Color.white));
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnSceneEggSelected(ForumObject button)
    {
        if (!ButtonsSceneEggs.TryGetValue(button, out var sceneEgg)) return;

        if (CurrentInfo != null)
        {
            CurrentInfo.SceneEgg = sceneEgg;
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Scene Egg set to {sceneEgg}");
        }

        Close();
        InfoWindow.Show();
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
        foreach (var sceneEgg_ in Enum.GetValues(typeof(SceneEgg.SceneEggs)))
        {
            var sceneEgg = (SceneEgg.SceneEggs)sceneEgg_;
            var button = AddButton(sceneEgg.ToString(), OnSceneEggSelected);
            ButtonsSceneEggs.Add(button, sceneEgg);
        }
    }

    internal SceneEggWindow() : base("Scene Egg", null, UIManager.InfoWindow)
    {
        ButtonsSceneEggs = new();
    }
}
