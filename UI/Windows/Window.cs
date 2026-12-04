using ChartManager.Data;
using ChartManager.Managers;
using ChartManager.UI.Extensions;
using Il2CppAssets.Scripts.UI.Tips;
using LocalizeLib;
using PopupLib.UI.Components;
using PopupLib.UI.Windows;
using PopupLib.UI.Windows.Abstract;

namespace ChartManager.UI.Windows;

internal abstract class Window
{
    internal LocalString Title { get; set; }
    internal LocalString Content { get; private set; }
    internal ForumWindow Base { get; private set; }
    internal Window PreviousWindow { get; private set; }
    internal Dictionary<ForumObject, Action<ForumObject>> ButtonsActions { get; private set; }
    internal ImageAsset Banner { get; private set; }

    protected void UpdateContent(string text)
    {
        Content = new(text);
        foreach (var button in Base.ForumObjects)
        {
            button.Contents = Content;
        }
    }

    internal void UpdateBanner(string bannerName)
    {
        UpdateBanner(AssetManager.GetImageAsset("Banners." + bannerName));
    }

    internal void UpdateBanner(ImageAsset banner)
    {
        Banner = banner;
        foreach (var button in Base.ForumObjects)
        {
            button.Texture = Banner.Texture;
        }
    }

    internal abstract void CreateButtons();

    protected void RemoveButtons()
    {
        while (Base.ForumObjects.Count > 0)
        {
            _ = RemoveButton(Base.ForumObjects[0]);
        }
    }

    protected ForumObject AddButton(string name, object windowToOpen)
    {
        Action<ForumObject>? openAction = null;
        switch (windowToOpen)
        {
            case Confirmation:
                openAction = (_) =>
                {
                    Base.ForceClose();
                    ((Confirmation)windowToOpen).Show();
                };
                break;
            case Window:
                openAction = (_) =>
                {
                    Base.ForceClose();
                    ((Window)windowToOpen).Show();
                };
                break;
            case BaseWindow:
                openAction = (_) =>
                {
                    Base.ForceClose();
                    ((BaseWindow)windowToOpen).Show();
                };
                break;
            case AbstractMessageBox:
                openAction = (_) =>
                {
                    Base.ForceClose();
                    ((AbstractMessageBox)windowToOpen).Show();
                };
                break;
        }

        return AddButton(name, openAction);
    }

    protected ForumObject AddButton(string name, Action<ForumObject>? clickAction = null)
    {
        ForumObject button = new(new(name), Content);
        if (Banner != null)
        {
            button.Texture = Banner.Texture;
        }

        Base.ForumObjects.Add(button);
        if (clickAction != null) ButtonsActions.Add(button, clickAction);

        return button;
    }

    /// <summary>
    /// Removes the <see cref="ForumObject"/> <paramref name="button"/>.
    /// </summary>
    /// <returns><see langword="true"/> if it was removed, otherwise <see langword="false"/>.</returns>
    protected bool RemoveButton(ForumObject button)
    {
        return button is not null && Base.ForumObjects.Remove(button) && ButtonsActions.Remove(button);
    }

    internal virtual void Show()
    {
        _ = Base.Show();
    }

    internal virtual void Close()
    {
        Base.ForceClose();
    }

    internal virtual void Refresh()
    {
        Close();
        Show();
    }

    internal virtual void OnClick(PopupLib.UI.Windows.Interfaces.IListWindow _, int objectIndex)
    {
        if (!Base.Activated) return;

        var button = Base.ForumObjects[objectIndex];
        if (!ButtonsActions.TryGetValue(button, out var clickAction)) return;

        clickAction.Invoke(button);
    }

    internal virtual void OnShow(BaseWindow _)
    {
        BulletinExtension.SetWindow(this, Title.ToString(), PreviousWindow != null);
    }

    internal virtual void OnClose(BaseWindow _)
    {
        BulletinExtension.CloseWindow();
    }

    /// <summary>
    /// Creates a new multiplayer window.
    /// </summary>
    /// <param name="title">Title of the window.</param>
    /// <param name="bannerName">(Optional) Path of the banner image asset.</param>
    internal Window(string title, string? bannerName = null, Window? previousWindow = null)
    {
        Title = new(title);
        Content = new();
        PreviousWindow = previousWindow;
        ButtonsActions = new();

        if (bannerName != null) UpdateBanner(bannerName);

        Base = new()
        {
            AutoReset = true
        };

        Base.OnSelectionChanged += OnClick;
        Base.OnInternalShow += OnShow;
        Base.OnCompletion += OnClose;
    }
}
