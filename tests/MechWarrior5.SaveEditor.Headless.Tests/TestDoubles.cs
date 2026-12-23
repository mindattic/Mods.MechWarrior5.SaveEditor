using MechWarrior5.Shared.Ui.Services;

namespace MechWarrior5.SaveEditor.Headless.Tests;

/// <summary>
/// Answers every dialog without a person and records what was shown. By default it confirms, discards unsaved
/// changes and picks no files; a test sets the picks and the unsaved-changes answer it wants.
/// </summary>
internal sealed class FakeDialogs : IDialogService
{
    public List<string> Shown { get; } = [];

    public List<string> Errors { get; } = [];

    public string? SaveAsPick { get; set; }

    public string? OpenFilePick { get; set; }

    public string? SaveFilePick { get; set; }

    public string? FolderPick { get; set; }

    /// <summary>The unsaved-changes answer: true saves, false discards, null cancels.</summary>
    public bool? SaveChangesAnswer { get; set; } = false;

    public int SaveChangesAsked { get; private set; }

    public Task<string?> PickSaveToOpen(string? initialFolder) => Task.FromResult<string?>(null);

    public Task<string?> PickSaveAs(string currentPath) => Task.FromResult(SaveAsPick);

    public Task<string?> PickFileToOpen(string title, string filter) => Task.FromResult(OpenFilePick);

    public Task<string?> PickFileToSave(string title, string defaultName, string filter) => Task.FromResult(SaveFilePick);

    public Task<string?> PickFolder(string title) => Task.FromResult(FolderPick);

    public Task Show(string title, string message, DialogTone tone = DialogTone.Info, params DialogSection[] sections)
    {
        Shown.Add($"{title}: {message}");
        if (tone == DialogTone.Error)
        {
            Errors.Add($"{title}: {message}");
        }

        return Task.CompletedTask;
    }

    public Task<bool> Confirm(string title, string message, string confirmText, DialogTone tone = DialogTone.Warning) => Task.FromResult(true);

    public Task<bool?> AskSaveChanges(string fileName)
    {
        SaveChangesAsked++;
        return Task.FromResult(SaveChangesAnswer);
    }
}

/// <summary>Stands in for the Mech Lab window: makes the edit the test asked for, then applies it.</summary>
internal sealed class FakeEditorWindows(Action<LoadoutEditorViewModel> edit) : IEditorWindows
{
    public int Opened { get; private set; }

    public Task<bool> EditLoadout(LoadoutEditorViewModel editor)
    {
        Opened++;
        var applied = false;
        editor.CloseRequested += (_, ok) => applied = ok;
        edit(editor);
        editor.ApplyCommand.Execute(null);
        return Task.FromResult(applied);
    }
}
