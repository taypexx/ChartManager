using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows;
using PopupLib.UI.Windows.Abstract;
using UnityEngine;

namespace ChartManager.UI.Windows.InfoWindows;

internal sealed class TagsWindow : Window
{
    private Chart? CurrentChart => UIManager.ChartWindow.CurrentChart;
    private ChartInfo? CurrentInfo => UIManager.InfoWindow.CurrentInfo;
    private readonly Dictionary<ForumObject, int> ButtonsTagIndexes;

    private ForumObject AddTagButton;
    private readonly InputWindow AddTagInput;

    internal override void Show()
    {
        RemoveButtons();
        CreateButtons();

        var curTags = CurrentInfo.Tags;
        UpdateContent(Utils.GetNiceLine("Current Tags", string.Join(", ", curTags), Palette.Pink1, Color.white));
        UpdateBanner(UIManager.ChartWindow.Banner);

        base.Show();
    }

    private void OnTagAdded(BaseWindow _)
    {
        if (!string.IsNullOrWhiteSpace(AddTagInput.Result) && CurrentInfo != null)
        {
            var tag = AddTagInput.Result?.Trim();

            CurrentInfo.Tags = CurrentInfo.Tags.Append(tag).ToArray();
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Added \"{tag}\" tag");
        }
        Show();
    }

    private void OnTagRemoved(ForumObject button)
    {
        if (CurrentInfo != null)
        {
            var tagIndex = ButtonsTagIndexes[button];
            var tag = CurrentInfo.Tags[tagIndex];

            CurrentInfo.Tags = CurrentInfo.Tags.Where(t => t != tag).ToArray();
            CurrentInfo.SaveToTemp();

            PopupUtils.ShowInfo($"Removed \"{tag}\" tag");
        }
        Refresh();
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
        AddTagButton = AddButton(Utils.PaintText("< Add a tag >", Palette.Yellow1), AddTagInput);
        if (CurrentInfo == null) return;

        ButtonsTagIndexes.Clear();
        for (var i = 0; i < CurrentInfo.Tags.Length; i++)
        {
            var tag = CurrentInfo.Tags[i];
            var button = AddButton(tag, OnTagRemoved);
            ButtonsTagIndexes.Add(button, i);
        }
    }

    internal TagsWindow() : base("Tags", null, UIManager.InfoWindow)
    {
        ButtonsTagIndexes = new();

        AddTagInput = new() { AutoReset = true };
        AddTagInput.OnCompletion += OnTagAdded;
    }
}
