using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Buttons;
using CustomAlbums.Albums;
using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts.Database;

namespace ChartManager.UI.Extensions;

internal static class PnlPauseExtension
{
    private static GameMainPnlPause Panel => UIManager.PnlPause;

    private static ImageButton EditMapButton;
    private static bool IsCreated => EditMapButton != null && EditMapButton.GameObject != null;

    internal static void Create()
    {
        EditMapButton = null;

        var dbStage = GlobalDataBase.dbBattleStage;
        var chart = MainManager.GetChart(dbStage.musicUid);
        if (chart == null || chart.Album is not FolderAlbum) return;
        if (!chart.Maps.TryGetValue(dbStage.selectedDifficulty, out var map)) return;

        EditMapButton = new(
            AssetManager.GetImageAsset("Icons.Pen.png").Sprite,
            "EditMap",
            Panel.transform,
            new(-40f, 40f),
            new(100f, 100f),
            new(1f, 0f),
            map.Edit
        );
        EditMapButton.Update(Palette.Yellow3, Palette.Yellow1);
        EditMapButton.CreateOutline(4, Palette.Yellow2);
    }

    [HarmonyPatch(typeof(GameMainPnlPause), nameof(GameMainPnlPause.Show))]
    private static class PnlPauseCreatePatch
    {
        private static void Postfix()
        {
            if (IsCreated) return;
            Create();
        }
    }
}