using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows.HiddenSettingsWindows;

internal sealed class HiddenUnlockTypeWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private InfoWindow InfoWindow => UIManager.InfoWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => InfoWindow.CurrentInfo;

    private readonly Dictionary<ForumObject, HiddenUnlockType> ButtonsTypes;

    internal override void Show()
    {
        UpdateContent(Utils.GetNiceLine("Current Hidden Unlock Type", $"{(sbyte)CurrentInfo.HiddenUnlockType} ({CurrentInfo.HiddenUnlockType})", Palette.Pink1, Color.white));
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnTypeSelected(ForumObject button)
    {
        if (!ButtonsTypes.TryGetValue(button, out var type)) return;

        if (CurrentInfo != null)
        {
            CurrentInfo.HiddenUnlockType = type;
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Set to {(sbyte)type} ({type})");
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
        foreach (var type_ in Enum.GetValues(typeof(HiddenUnlockType)))
        {
            var type = (HiddenUnlockType)type_;

            var button = AddButton($"{(sbyte)type} ({type})", OnTypeSelected);
            ButtonsTypes.Add(button, type);
        }
    }

    internal HiddenUnlockTypeWindow() : base("Hidden Unlock Type", null, UIManager.HiddenSettingsWindow)
    {
        ButtonsTypes = new();
    }
}
