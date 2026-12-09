using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Buttons;
using CustomAlbums.Managers;
using HarmonyLib;
using Il2CppAssets.Scripts.UI.Panels;
using PopupLib.UI;
using UnityEngine;

namespace ChartManager.UI.Extensions;

internal static class PnlStageExtension
{
    internal static PnlStage Panel => UIManager.PnlStage;
    internal static GameObject PnlInfo => GameObject.Find("UI/Standerd/PnlStage/StageUi/Info");

    internal static ImageButton CreateButton;
    internal static ImageButton ManageButton;
    internal static ImageButton EditButton;
    internal static ImageButton InfoButton;

    internal static void JumpToChart(string uid)
    {
        Panel.SelectAllTagAndJumpToAssginIndex(uid);
    }

    internal static void CreateButtons()
    {
        // Create
        CreateButton = new(
            AssetManager.GetImageAsset("Icons.Plus.png").Sprite, "Create",
            PnlInfo.transform,
            new Vector2(-148f, -64f),
            new Vector2(80f, 80f),
            new Vector2(1f, 1f),
            () =>
            {
                UIManager.AddWindow.Show();
            }
        );
        CreateButton.Update(Palette.Yellow3, Palette.Yellow1);
        CreateButton.CreateOutline(4, Palette.Yellow2);

        // Manage
        ManageButton = new(
            AssetManager.GetImageAsset("Icons.List.png").Sprite, "Manage",
            PnlInfo.transform,
            new Vector2(-32f, -64f),
            new Vector2(80f, 80f),
            new Vector2(1f, 1f),
            () =>
            {
                PnlMusicTagExtension.ShowModified();
            }
        );
        ManageButton.Update(Palette.Yellow3, Palette.Yellow1);
        ManageButton.CreateOutline(4, Palette.Yellow2);

        // Edit
        EditButton = new(
            AssetManager.GetImageAsset("Icons.Pen.png").Sprite, "Edit",
            PnlInfo.transform,
            new Vector2(350f, -100f),
            new Vector2(64f, 64f),
            new Vector2(0.5f, 1f),
            () =>
            {
                var chart = MainManager.GetChart(MainManager.CurrentUid);
                UIManager.ChartWindow.Show(chart);
            }
        );
        EditButton.Update(Palette.Purple3, Palette.Purple1);
        EditButton.CreateOutline(4, Palette.Purple2);

        InfoButton = new(
            AssetManager.GetImageAsset("Icons.BtnInfo.png").Sprite, "CustomInfo",
            PnlInfo.transform,
            new Vector2(170f, 65f),
            new Vector2(80f, 80f),
            new Vector2(0.5f, 0.5f),
            () =>
            {
                var chart = MainManager.GetChart(MainManager.CurrentUid);
                if (chart.WebsiteId == null) return;

                SystemManager.StartProcess($"https://mdmc.moe/chart/{chart.WebsiteId}");
            }
        );
        InfoButton.BaseImage.enabled = false;

        // Move the vanilla copy button
        var btnCopyRect = PnlInfo.transform.Find("BtnCopy").GetComponent<RectTransform>();
        btnCopyRect.anchoredPosition = new(-1300f, 125f);
    }

    [HarmonyPatch(typeof(PnlStage), nameof(PnlStage.OnBtnPlayClicked))]
    private static class PnlStagePlayPatch
    {
        private static void SaveAndPlay()
        {
            var chart = MainManager.GetChart(MainManager.CurrentUid);
            if (chart != null)
            {
                if (chart.SaveChanges())
                    PopupUtils.ShowInfo("Saved!");
                else
                    PopupUtils.ShowInfo("Failed to save!");
            }
            Panel.OnBtnPlayClicked();
        }

        private static readonly Confirmation UnsavedConfirmation = new("Unsaved progress", "You have unsaved changes. Would you like to save them first?", SaveAndPlay);

        private static bool Prefix(PnlStage __instance)
        {
            var chart = MainManager.GetChart(MainManager.CurrentUid);
            if (chart == null || !chart.Edited) return true;

            UnsavedConfirmation.Show();
            return false;
        }
    }

    private static GameObject StageAchievementButton;
    private static GameObject EmptyAchievementButton;

    [HarmonyPatch(typeof(PnlStage), nameof(PnlStage.Awake))]
    private static class PnlStageAwakePatch
    {
        private static void Postfix()
        {
            StageAchievementButton = GameObject.Find("UI/Standerd/PnlStage/StageUi/Info/BtnStageAchievement");
            EmptyAchievementButton = GameObject.Find("UI/Standerd/PnlStage/StageUi/Info/ImgEmptyAchievement");
        }
    }

    [HarmonyPatch(typeof(PnlStage), nameof(PnlStage.Update))]
    private static class PnlStageUpdatePatch
    {
        private static string LastUid;

        private static void Postfix(PnlStage __instance)
        {
            var uid = MainManager.CurrentUid;
            if (LastUid == uid) return;
            LastUid = uid;

            var isCustom = uid.StartsWith(AlbumManager.Uid.ToString());
            EditButton?.GameObject.SetActive(isCustom);

            if (isCustom)
            {
                StageAchievementButton.SetActive(false);

                var chart = MainManager.GetChart(uid);
                _ = Task.Run(async () =>
                {
                    var onWebsite = await chart.IsOnWebsiteAsync();
                    Dispatcher.Do(() =>
                    {
                        EmptyAchievementButton.SetActive(!onWebsite);
                        InfoButton.GameObject.SetActive(onWebsite);
                    });
                });
            }
            else
            {
                InfoButton.GameObject.SetActive(false);
            }
        }
    }

}