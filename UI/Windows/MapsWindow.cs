using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI.Components;
using PopupLib.UI.Windows.Abstract;

namespace ChartManager.UI.Windows;

internal sealed class MapsWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    internal Chart? CurrentChart => ChartWindow.CurrentChart;
    private readonly Dictionary<ForumObject, ChartMap> ButtonsMaps;
    private readonly Dictionary<ForumObject, byte> AddButtonsDifficulties;

    internal override void Show()
    {
        RemoveButtons();
        CreateButtons();

        var content = string.Empty;
        for (byte diff = 1; diff <= 5; diff++)
        {
            if (CurrentChart.Maps.TryGetValue(diff, out var map))
            {
                content += map.ToString() + "\n";
            }
        }

        UpdateContent(content);
        UpdateBanner(ChartWindow.Banner);

        base.Show();
    }

    private void OnMapEdit(ForumObject button)
    {
        if (!ButtonsMaps.TryGetValue(button, out var map)) return;

        Close();
        UIManager.MapWindow.Show(map);
    }

    private void OnMapCreate(ForumObject button)
    {
        if (!AddButtonsDifficulties.TryGetValue(button, out var diff)) return;

        _ = CurrentChart.AddTempMap(diff);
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
        if (CurrentChart == null) return;

        ButtonsMaps.Clear();
        AddButtonsDifficulties.Clear();

        for (byte diff = 1; diff <= 5; diff++)
        {
            var color = Palette.DifficultyColors[diff];

            if (CurrentChart.Maps.TryGetValue(diff, out var map))
            {
                //var button = AddButton(Utils.PaintText($"{Utils.DifficultyNames[diff]} {map.Level}★", color), OnMapEdit);
                var button = AddButton($"{Utils.DifficultyNames[diff]} {map.Level}★", OnMapEdit);
                ButtonsMaps.Add(button, map);
            }
            else
            {
                var button = AddButton(Utils.PaintText($"< Add {Utils.DifficultyNames[diff]} difficulty >", color), OnMapCreate);
                AddButtonsDifficulties.Add(button, diff);
            }
        }
    }

    internal MapsWindow() : base("Maps", null, UIManager.ChartWindow)
    {
        ButtonsMaps = new();
        AddButtonsDifficulties = new();
    }
}
