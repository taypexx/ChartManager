using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows;

internal sealed class SceneWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private InfoWindow InfoWindow => UIManager.InfoWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => InfoWindow.CurrentInfo;
    private readonly Dictionary<ForumObject, Scene> ButtonsScenes;

    internal override void Show()
    {
        var curScene = CurrentInfo.BaseScene;
        UpdateContent(Utils.GetNiceLine("Current Scene", $"{Utils.StringFromScene(curScene)} ({curScene})", Palette.Pink1, Color.white));
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnSceneSelected(ForumObject button)
    {
        if (!ButtonsScenes.TryGetValue(button, out var scene)) return;

        if (CurrentInfo != null)
        {
            CurrentInfo.BaseScene = scene;
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Set to {Utils.StringFromScene(scene)}");
        }

        Close();
        ChartWindow.UpdateBanner($"{scene}.png");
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
        foreach (var scene_ in Enum.GetValues(typeof(Scene)))
        {
            var scene = (Scene)scene_;
            if (scene == Scene.Unknown) continue;

            var button = AddButton($"{Utils.StringFromScene(scene)} ({scene})", OnSceneSelected);
            ButtonsScenes.Add(button, scene);
        }
    }

    internal SceneWindow() : base("Scene", null, UIManager.InfoWindow)
    {
        ButtonsScenes = new();
    }
}
