using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows.HiddenSettingsWindows;

internal sealed class HiddenUnlockMethodWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private InfoWindow InfoWindow => UIManager.InfoWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => InfoWindow.CurrentInfo;

    private readonly Dictionary<ForumObject, HiddenUnlockMethod> ButtonsMethods;

    internal override void Show()
    {
        UpdateContent(Utils.GetNiceLine("Current Hidden Unlock Method", CurrentInfo.HiddenUnlockMethod.ToString(), Palette.Pink1, Color.white));
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnMethodSelected(ForumObject button)
    {
        if (!ButtonsMethods.TryGetValue(button, out var method)) return;

        if (CurrentInfo != null)
        {
            CurrentInfo.HiddenUnlockMethod = method;
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Set to {method}");
        }

        Close();
        UIManager.HiddenSettingsWindow.Show();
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
        foreach (var method_ in Enum.GetValues(typeof(HiddenUnlockMethod)))
        {
            var method = (HiddenUnlockMethod)method_;

            var button = AddButton(method.ToString(), OnMethodSelected);
            ButtonsMethods.Add(button, method);
        }
    }

    internal HiddenUnlockMethodWindow() : base("Hidden Unlock Method", null, UIManager.HiddenSettingsWindow)
    {
        ButtonsMethods = new();
    }
}
