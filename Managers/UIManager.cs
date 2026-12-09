using ChartManager.UI.Extensions;
using ChartManager.UI.Windows;
using ChartManager.UI.Windows.InfoWindows;
using ChartManager.UI.Windows.InfoWindows.HiddenSettingsWindows;
using Il2Cpp;
using Il2CppAssets.Scripts.UI.Panels;
using Il2CppAssets.Scripts.UI.Panels.PnlMusicTag;
using UnityEngine;

namespace ChartManager.Managers;

internal static class UIManager
{
    internal static PnlMusicTag PnlMusicTag => GameObject.Find("UI/Forward/PnlMusicTag").GetComponent<PnlMusicTag>();
    internal static PnlStage PnlStage => GameObject.Find("UI/Standerd/PnlStage").GetComponent<PnlStage>();
    internal static GameObject PnlCloudMessage => GameObject.Find("UI/Standerd/PnlCloudMessage");
    internal static GameMainPnlPause PnlPause => GameObject.Find("Tips/PnlPause").GetComponent<GameMainPnlPause>();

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
    internal static AddWindow AddWindow;

    /// <summary>
    /// Builds the UI every time the main UI scene loads.
    /// </summary>
    internal static void BuildMainUI()
    {
        BulletinExtension.Create();
        PnlStageExtension.CreateButtons();
        PnlCloudExtension.Create();
    }

    internal static void InitWindows()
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

        AddWindow = new();

        AssetsWindow.CreateButtons();

        InfoWindow.CreateButtons();
        SceneWindow.CreateButtons();
        SceneEggWindow.CreateButtons();

        HiddenSettingsWindow.CreateButtons();
        HiddenUnlockMethodWindow.CreateButtons();
        HiddenUnlockTypeWindow.CreateButtons();

        MapWindow.CreateButtons();

        AddWindow.CreateButtons();
    }
}
