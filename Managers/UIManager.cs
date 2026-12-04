using ChartManager.UI.Extensions;
using ChartManager.UI.Windows;
using ChartManager.UI.Windows.InfoWindows;
using ChartManager.UI.Windows.InfoWindows.HiddenSettingsWindows;
using Il2CppAssets.Scripts.UI.Panels;
using Il2CppAssets.Scripts.UI.Panels.PnlMusicTag;
using UnityEngine;

namespace ChartManager.Managers;

internal static class UIManager
{
    internal static PnlMusicTag PnlMusicTag => GameObject.Find("UI/Forward/PnlMusicTag").GetComponent<PnlMusicTag>();
    internal static PnlStage PnlStage => GameObject.Find("UI/Standerd/PnlStage").GetComponent<PnlStage>();

    internal static ChartWindow ChartWindow;
    internal static MapsWindow MapsWindow;
    internal static MapWindow MapWindow;
    internal static InfoWindow InfoWindow;
    internal static SceneWindow SceneWindow;
    internal static TagsWindow TagsWindow;
    internal static HiddenSettingsWindow HiddenSettingsWindow;
    internal static HiddenUnlockMethodWindow HiddenUnlockMethodWindow;
    internal static HiddenUnlockTypeWindow HiddenUnlockTypeWindow;

    internal static SceneEggWindow SceneEggWindow;

    /// <summary>
    /// Loads the UI when the main UI scene loads.
    /// </summary>
    internal static void BuildUI()
    {
        BulletinExtension.Create();
        PnlStageExtension.CreateButtons();
    }

    internal static void BuildWindows()
    {
        ChartWindow = new();
        MapsWindow = new();
        MapWindow = new();
        InfoWindow = new();
        SceneWindow = new();
        TagsWindow = new();
        HiddenSettingsWindow = new();
        HiddenUnlockMethodWindow = new();
        HiddenUnlockTypeWindow = new();
        SceneEggWindow = new();

        MapWindow.CreateButtons();
        InfoWindow.CreateButtons();
        SceneWindow.CreateButtons();
        HiddenSettingsWindow.CreateButtons();
        HiddenUnlockMethodWindow.CreateButtons();
        HiddenUnlockTypeWindow.CreateButtons();
        SceneEggWindow.CreateButtons();
    }
}
