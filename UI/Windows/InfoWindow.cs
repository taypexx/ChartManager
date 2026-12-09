using ChartManager.Data.Charts;
using ChartManager.Managers;
using ChartManager.Static;
using ChartManager.UI.Extensions;
using PopupLib.UI;
using PopupLib.UI.Components;
using PopupLib.UI.Windows;
using PopupLib.UI.Windows.Abstract;

namespace ChartManager.UI.Windows;

internal sealed class InfoWindow : Window
{
    private ChartWindow ChartWindow => UIManager.ChartWindow;
    private Chart? CurrentChart => ChartWindow.CurrentChart;
    internal ChartInfo? CurrentInfo => CurrentChart?.Info;

    private ForumObject NameButton;
    private ForumObject NameRomanizedButton;
    private ForumObject AuthorButton;
    private ForumObject BPMButton;
    private ForumObject SceneButton;
    private ForumObject TagsButton;
    private ForumObject HiddenButton;
    private ForumObject SceneEggButton;
    private ForumObject EditManuallyButton;
    private ForumObject LoadButton;

    private readonly InputWindow NameInput;
    private readonly InputWindow NameRomanizedInput;
    private readonly InputWindow AuthorInput;
    private readonly InputWindow BPMInput;

    internal override void Show()
    {
        if (CurrentInfo != null)
        {
            UpdateContent(CurrentInfo.ToString());
            UpdateBanner(ChartWindow.Banner);
        }

        base.Show();
    }

    private void OnNameInput(BaseWindow _)
    {
        if (!string.IsNullOrWhiteSpace(NameInput.Result) && CurrentInfo != null)
        {
            CurrentInfo.Name = NameInput.Result?.Trim();
            CurrentInfo.SaveToTemp();
        }
        Show();
    }

    private void OnNameRomanizedInput(BaseWindow _)
    {
        if (CurrentInfo != null)
        {
            CurrentInfo.NameRomanized = string.IsNullOrWhiteSpace(NameRomanizedInput.Result) ? null : (NameRomanizedInput.Result?.Trim());
            CurrentInfo.SaveToTemp();
        }
        Show();
    }

    private void OnAuthorInput(BaseWindow _)
    {
        if (!string.IsNullOrWhiteSpace(AuthorInput.Result) && CurrentInfo != null)
        {
            CurrentInfo.Author = AuthorInput.Result?.Trim();
            CurrentInfo.SaveToTemp();
        }
        Show();
    }

    private void OnBPMInput(BaseWindow _)
    {
        if (!string.IsNullOrWhiteSpace(BPMInput.Result) && CurrentInfo != null)
        {
            CurrentInfo.BPM = BPMInput.Result?.Trim();
            CurrentInfo.SaveToTemp();
        }
        Show();
    }

    private void OnManualEdit(ForumObject _)
    {
        PopupUtils.ShowInfo("Opening info.json...");
        SystemManager.StartProcess(Path.Combine(CurrentChart.GetTempFolder().FullName, "info.json"));
    }

    private void OnLoadFile(ForumObject _)
    {
        if (CurrentInfo == null) return;

        FileDialog.OpenFile((string path) =>
        {
            try
            {
                File.Copy(path, Path.Combine(CurrentChart.GetTempFolder().FullName, "info.json"), overwrite: true);
                CurrentInfo.RefreshFromTemp();
            }
            catch (Exception ex)
            {
                var msg = "Failed to load info from file";
                Log.Error(msg, ex);
                PopupUtils.ShowInfo(msg);
            }
        },
        FormatGroup.Info, $"Select an info file");
    }

    internal override void OnShow(BaseWindow _)
    {
        BulletinExtension.ToggleCover(true, CurrentChart.Assets.GetCover());
        base.OnShow(_);
    }

    internal override void CreateButtons()
    {
        NameButton = AddButton("Name", NameInput);
        NameRomanizedButton = AddButton("Name Romanized", NameRomanizedInput);
        AuthorButton = AddButton("Author", AuthorInput);
        BPMButton = AddButton("BPM", BPMInput);
        SceneButton = AddButton("Scene", UIManager.SceneWindow);
        TagsButton = AddButton("Tags", UIManager.TagsWindow);
        HiddenButton = AddButton("Hidden Settings", UIManager.HiddenSettingsWindow);
        SceneEggButton = AddButton("Scene Egg", UIManager.SceneEggWindow);

        EditManuallyButton = AddButton(Utils.PaintText("< Edit manually >", Palette.Yellow1), OnManualEdit);
        LoadButton = AddButton(Utils.PaintText("< Load from file >", Palette.Yellow1), OnLoadFile);
    }

    internal InfoWindow() : base("Info", null, UIManager.ChartWindow)
    {
        NameInput = new() { AutoReset = true };
        NameRomanizedInput = new() { AutoReset = true };
        AuthorInput = new() { AutoReset = true };
        BPMInput = new() { AutoReset = true };

        NameInput.OnCompletion += OnNameInput;
        NameRomanizedInput.OnCompletion += OnNameRomanizedInput;
        AuthorInput.OnCompletion += OnAuthorInput;
        BPMInput.OnCompletion += OnBPMInput;
    }
}
