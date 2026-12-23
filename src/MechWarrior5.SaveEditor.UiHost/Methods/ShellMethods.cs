using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

public sealed record ConfirmExitResult(bool Confirmed);

/// <summary>A picture as base64 PNG; <see cref="Data"/> is null when the installed games have none.</summary>
public sealed record ArtResult(string? Data, int Width, int Height, string Mime = "image/png");

public sealed record LocResult(string Language, IReadOnlyList<LanguageOption> Languages, IReadOnlyDictionary<string, string> Strings);

/// <summary>The window's own methods, the answers to dialogs, and the pictures and strings every page uses.</summary>
public sealed class ShellMethods(EditorHost editor)
{
    [HostMethod("shell.setGame")]
    public Task SetGame(Game game) => editor.Edit(shell => shell.Game = game);

    /// <summary>Opens a save in its game's editor. Returns at once: it may first ask about unsaved changes.</summary>
    [HostMethod("shell.open")]
    public Task Open(string path) => editor.Edit(shell => EditorHost.Begin(() => shell.OpenPath(path)));

    [HostMethod("shell.setLanguage")]
    public Task SetLanguage(string code) => editor.Edit(shell =>
        shell.Mercs.SettingsPage.Language = RowIds.Pick(Loc.Languages, l => l.Code == code));

    /// <summary>
    /// Asks about unsaved changes before the window closes. Answers only when the player has, so call it without a
    /// short timeout.
    /// </summary>
    [HostMethod("shell.confirmExit")]
    public async Task<ConfirmExitResult> ConfirmExit() => new(await editor.ConfirmExit());

    /// <summary>Answers the question in the <c>dialog</c> slice; <paramref name="path"/> is what a picker chose.</summary>
    [HostMethod("dialog.answer")]
    public Task Answer(string id, DialogChoice choice, string? path = null) => editor.Answer(id, choice, path);

    [HostMethod("art.get")]
    public async Task<ArtResult> GetArt(string chassis, string? asset = null) =>
        await editor.Art(new MechArtKey(asset, chassis)) is { } art
            ? new ArtResult(Convert.ToBase64String(art.Png), art.Width, art.Height)
            : new ArtResult(null, 0, 0);

    [HostMethod("loc.get")]
    public Task<LocResult> GetStrings() => editor.Read(_ => new LocResult(Loc.Instance.Language, Loc.Languages, Loc.Instance.Table()));
}
