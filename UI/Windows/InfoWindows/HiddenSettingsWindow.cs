using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI.Components;
using PopupLib.UI.Windows;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows;

internal sealed class HiddenSettingsWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private InfoWindow InfoWindow => UIManager.InfoWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => InfoWindow.CurrentInfo;

    private ForumObject MethodButton;
    private ForumObject TypeButton;
    private ForumObject MessageButton;

    private readonly InputWindow MessageInput;

    internal override void Show()
    {
        var content = Utils.GetNiceLine("Unlock Method", CurrentInfo.HiddenUnlockMethod.ToString(), Palette.Pink1, Color.white) + "\n"
            + Utils.GetNiceLine("Unlock Type", $"{(sbyte)CurrentInfo.HiddenUnlockType} ({CurrentInfo.HiddenUnlockType})", Palette.Pink1, Color.white) + "\n"
            + Utils.GetNiceLine("Unlock Message", CurrentInfo.HiddenUnlockMessage, Palette.Pink1, Color.white);
        UpdateContent(content);
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnMessageInput(BaseWindow _)
    {
        if (CurrentInfo != null)
        {
            CurrentInfo.HiddenUnlockMessage = string.IsNullOrWhiteSpace(MessageInput.Result) ? "Hidden difficulty!" : (MessageInput.Result?.Trim());
            CurrentInfo.SaveToTemp();
        }
        Show();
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
        MethodButton = AddButton("Unlock Method", UIManager.HiddenUnlockMethodWindow);
        TypeButton = AddButton("Unlock Type", UIManager.HiddenUnlockTypeWindow);
        MessageButton = AddButton("Unlock Message", MessageInput);
    }

    internal HiddenSettingsWindow() : base("Hidden Settings", null, UIManager.InfoWindow)
    {
        MessageInput = new() { AutoReset = true };
        MessageInput.OnCompletion += OnMessageInput;
    }
}
