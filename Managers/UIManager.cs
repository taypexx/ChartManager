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
    internal static GameObject PnlCloudMessage => GameObject.Find("UI/Standerd/PnlCloudMessage");

    internal static ChartWindow ChartWindow;
    internal static AssetsWindow AssetsWindow;
    internal static InfoWindow InfoWindow;
    internal static SceneWindow SceneWindow;
    internal static TagsWindow TagsWindow;
    internal static SceneEggWindow SceneEggWindow;
    internal static HiddenSettingsWindow HiddenSettingsWindow;
    internal static HiddenUnlockMethodWindow HiddenUnlockMethodWindow;
    internal static HiddenUnlockTypeWindow HiddenUnlockTypeWindow;
    internal static MapsWindow MapsWindow;
    internal static MapWindow MapWindow;

    /// <summary>
    /// Loads the UI when the main UI scene loads.
    /// </summary>
    internal static void BuildUI()
    {
        BulletinExtension.Create();
        PnlStageExtension.CreateButtons();
        PnlCloudExtension.Create();
    }

    internal static void BuildWindows()
    {
        ChartWindow = new();

        AssetsWindow = new();

        InfoWindow = new();
        SceneWindow = new();
        TagsWindow = new();
        SceneEggWindow = new();

        HiddenSettingsWindow = new();
        HiddenUnlockMethodWindow = new();
        HiddenUnlockTypeWindow = new();

        MapsWindow = new();
        MapWindow = new();

        AssetsWindow.CreateButtons();

        InfoWindow.CreateButtons();
        SceneWindow.CreateButtons();
        SceneEggWindow.CreateButtons();

        HiddenSettingsWindow.CreateButtons();
        HiddenUnlockMethodWindow.CreateButtons();
        HiddenUnlockTypeWindow.CreateButtons();

        MapWindow.CreateButtons();
    }
}
