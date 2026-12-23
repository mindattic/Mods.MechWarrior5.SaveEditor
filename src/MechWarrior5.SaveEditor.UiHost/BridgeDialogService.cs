using System.Globalization;

namespace MechWarrior5.SaveEditor.UiHost;

public enum DialogKind
{
    Message,
    Confirm,
    SaveChanges,
    OpenFile,
    SaveFile,
    Folder,
}

public enum DialogChoice
{
    Confirm,
    Discard,
    Cancel,
}

/// <summary>A file type of a picker, in Electron's form: extensions without the dot, <c>*</c> for any.</summary>
public sealed record DialogFilter(string Name, IReadOnlyList<string> Extensions);

/// <summary>A question for the player: the <c>dialog</c> slice. The renderer shows it and calls <c>dialog.answer</c> with its id.</summary>
public sealed record DialogRequest(
    string Id,
    DialogKind Kind,
    string Title,
    string? Message = null,
    DialogTone Tone = DialogTone.Info,
    IReadOnlyList<DialogSection>? Sections = null,
    string? ConfirmText = null,
    string? DiscardText = null,
    string? CancelText = null,
    string? DefaultPath = null,
    IReadOnlyList<DialogFilter>? Filters = null);

/// <summary>
/// Asks through the Bridge. The protocol has no host-to-client calls, so the open question is a state slice, which also
/// brings it back after the renderer reloads. Used on the editor thread only.
/// </summary>
public sealed class BridgeDialogService : IDialogService
{
    private static readonly object PathError = new { fields = new[] { "path" } };

    private readonly Queue<(DialogRequest Request, TaskCompletionSource<Answered> Answer)> _open = new();
    private int _lastId;

    /// <summary>The question on screen; later ones wait their turn.</summary>
    public DialogRequest? Current => _open.TryPeek(out var first) ? first.Request : null;

    private static string SaveFilter => Loc.Text("dlg_save_filter", "MW5 campaign save (*.sav)|*.sav|All files (*.*)|*.*");

    public void Answer(string id, DialogChoice choice, string? path)
    {
        if (Current?.Id != id)
        {
            throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That dialog is no longer open.", new { id });
        }

        if (path is not null && !Path.IsPathFullyQualified(path))
        {
            throw new HostMethodException(JsonRpcErrorCodes.InvalidParams, "path must be a full path.", PathError);
        }

        _open.Dequeue().Answer.SetResult(new Answered(choice, path));
    }

    public Task<string?> PickSaveToOpen(string? initialFolder) =>
        Pick(DialogKind.OpenFile, Loc.Text("dlg_open_save", "Open MW5 campaign save"), SaveFilter, Directory.Exists(initialFolder) ? initialFolder : null);

    public Task<string?> PickSaveAs(string currentPath) =>
        Pick(DialogKind.SaveFile, Loc.Text("dlg_save_copy_as", "Save campaign copy as"), SaveFilter, currentPath);

    public Task<string?> PickFileToOpen(string title, string filter) => Pick(DialogKind.OpenFile, title, filter, null);

    public Task<string?> PickFileToSave(string title, string defaultName, string filter) => Pick(DialogKind.SaveFile, title, filter, defaultName);

    public Task<string?> PickFolder(string title) => Pick(DialogKind.Folder, title, null, null);

    public Task Show(string title, string message, DialogTone tone = DialogTone.Info, params DialogSection[] sections) =>
        Ask(id => new DialogRequest(id, DialogKind.Message, title, message, tone, sections, Loc.Text("dlg_ok", "OK")));

    public async Task<bool> Confirm(string title, string message, string confirmText, DialogTone tone = DialogTone.Warning)
    {
        var answer = await Ask(id => new DialogRequest(id, DialogKind.Confirm, title, message, tone, ConfirmText: confirmText,
            CancelText: Loc.Text("dlg_cancel", "Cancel")));
        return answer.Choice == DialogChoice.Confirm;
    }

    public async Task<bool?> AskSaveChanges(string fileName)
    {
        var answer = await Ask(id => new DialogRequest(id, DialogKind.SaveChanges,
            Loc.Text("dlg_unsaved_changes", "Unsaved changes"),
            string.Format(CultureInfo.CurrentCulture, Loc.Text("dlg_save_changes_first", "Save your changes to {0} first?"), fileName),
            DialogTone.Warning,
            ConfirmText: Loc.Text("dlg_save", "Save"),
            DiscardText: Loc.Text("dlg_discard", "Discard"),
            CancelText: Loc.Text("dlg_cancel", "Cancel")));
        return answer.Choice switch
        {
            DialogChoice.Confirm => true,
            DialogChoice.Discard => false,
            _ => null,
        };
    }

    private async Task<string?> Pick(DialogKind kind, string title, string? filter, string? defaultPath)
    {
        var answer = await Ask(id => new DialogRequest(id, kind, title, DefaultPath: defaultPath, Filters: filter is null ? null : Filters(filter)));
        return answer.Choice == DialogChoice.Confirm ? answer.Path : null;
    }

    private Task<Answered> Ask(Func<string, DialogRequest> request)
    {
        // Continuations are posted, so answering never runs the asker's code inside Answer.
        var answer = new TaskCompletionSource<Answered>(TaskCreationOptions.RunContinuationsAsynchronously);
        _open.Enqueue((request($"d{++_lastId}"), answer));
        return answer.Task;
    }

    /// <summary>Turns <c>Label|*.a;*.b|Label|*.*</c> into Electron's filters, which know extensions but no name patterns.</summary>
    private static List<DialogFilter> Filters(string filter) =>
        [.. filter.Split('|').Chunk(2).Where(pair => pair.Length == 2).Select(pair => new DialogFilter(
            pair[0],
            [.. pair[1].Split(';').Select(pattern => Path.GetExtension(pattern.Trim()).TrimStart('.'))]))];

    private sealed record Answered(DialogChoice Choice, string? Path);
}
