namespace MechWarrior5.Shared.Ui.Services;

public enum DialogTone
{
    Info,
    Success,
    Warning,
    Error,
}

public sealed record DialogSection(string Header, DialogTone Tone, IReadOnlyList<string> Lines);

/// <summary>
/// Asks and tells the player things. Each task completes when the player has answered, so a UI in another process can
/// implement it too. A dialog is modal: callers may rely on nothing else being edited while they await one.
/// </summary>
public interface IDialogService
{
    Task<string?> PickSaveToOpen(string? initialFolder);

    Task<string?> PickSaveAs(string currentPath);

    /// <summary>Open-file picker; <paramref name="filter"/> uses the <c>Label|*.ext</c> form.</summary>
    Task<string?> PickFileToOpen(string title, string filter);

    Task<string?> PickFileToSave(string title, string defaultName, string filter);

    Task<string?> PickFolder(string title);

    Task Show(string title, string message, DialogTone tone = DialogTone.Info, params DialogSection[] sections);

    Task<bool> Confirm(string title, string message, string confirmText, DialogTone tone = DialogTone.Warning);

    /// <summary>Yes = true, No = false, Cancel = null.</summary>
    Task<bool?> AskSaveChanges(string fileName);
}
