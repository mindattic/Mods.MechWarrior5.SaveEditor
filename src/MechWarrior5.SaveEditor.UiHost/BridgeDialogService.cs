using System.Globalization;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost;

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
        Ask(id => new DialogRequest(id, DialogKind.Message, title, tone.As<ToneName>(), message,
            [.. sections.Select(s => new DialogSectionSlice(s.Header, s.Tone.As<ToneName>(), s.Lines))], Loc.Text("dlg_ok", "OK")));

    public async Task<bool> Confirm(string title, string message, string confirmText, DialogTone tone = DialogTone.Warning)
    {
        var answer = await Ask(id => new DialogRequest(id, DialogKind.Confirm, title, tone.As<ToneName>(), message, ConfirmText: confirmText,
            CancelText: Loc.Text("dlg_cancel", "Cancel")));
        return answer.Choice == DialogChoice.Confirm;
    }

    public async Task<bool?> AskSaveChanges(string fileName)
    {
        var answer = await Ask(id => new DialogRequest(id, DialogKind.SaveChanges,
            Loc.Text("dlg_unsaved_changes", "Unsaved changes"),
            ToneName.Warning,
            string.Format(CultureInfo.CurrentCulture, Loc.Text("dlg_save_changes_first", "Save your changes to {0} first?"), fileName),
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
        var answer = await Ask(id => new DialogRequest(id, kind, title, ToneName.Info, DefaultPath: defaultPath, Filters: filter is null ? null : Filters(filter)));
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
