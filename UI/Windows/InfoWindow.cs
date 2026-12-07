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
        return;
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
        NameButton = AddButton("Name", NameInput);
        NameRomanizedButton = AddButton("Name Romanized", NameRomanizedInput);
        AuthorButton = AddButton("Author", AuthorInput);
        BPMButton = AddButton("BPM", BPMInput);
        SceneButton = AddButton("Scene", UIManager.SceneWindow);
        TagsButton = AddButton("Tags", UIManager.TagsWindow);
        HiddenButton = AddButton("Hidden Settings", UIManager.HiddenSettingsWindow);
        SceneEggButton = AddButton("Scene Egg", UIManager.SceneEggWindow);

        EditManuallyButton = AddButton(Utils.PaintText("< Edit manually >", Palette.Yellow1), OnManualEdit);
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
