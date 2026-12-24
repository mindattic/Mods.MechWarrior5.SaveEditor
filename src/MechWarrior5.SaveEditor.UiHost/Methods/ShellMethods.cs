using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The window's own methods, the answers to dialogs, and the pictures and strings every page uses.</summary>
public sealed class ShellMethods(EditorHost editor)
{
    [HostMethod(Mw5SaveEditorMethodNames.ShellSetGame)]
    public Task SetGame(Game game) => editor.Edit(shell => shell.Game = game);

    /// <summary>Opens a save in its game's editor. Returns at once: it may first ask about unsaved changes.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.ShellOpen)]
    public Task Open(string path) => editor.Edit(shell => EditorHost.Begin(() => shell.OpenPath(path)));

    [HostMethod(Mw5SaveEditorMethodNames.ShellSetLanguage)]
    public Task SetLanguage(string code) => editor.Edit(shell =>
        shell.Mercs.SettingsPage.Language = RowIds.Pick(Loc.Languages, l => l.Code == code));

    /// <summary>
    /// Asks about unsaved changes before the window closes. Answers only when the player has, so call it without a
    /// short timeout.
    /// </summary>
    [HostMethod(Mw5SaveEditorMethodNames.ShellConfirmExit)]
    public async Task<ConfirmExitResult> ConfirmExit() => new(await editor.ConfirmExit());

    /// <summary>Answers the question in the <c>dialog</c> slice; <paramref name="path"/> is what a picker chose.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.DialogAnswer)]
    public Task Answer(string id, DialogChoice choice, string? path = null) => editor.Answer(id, choice, path);

    /// <summary>
    /// Takes its params as one object: a list asks for many pictures at once, and the kit's binding of separate
    /// nullable params isn't safe for calls that run side by side.
    /// </summary>
    [HostMethod(Mw5SaveEditorMethodNames.ArtGet)]
    public async Task<ArtResult> GetArt(ArtGetParams picture) =>
        await editor.Art(new MechArtKey(picture.Asset, picture.Chassis)) is { } art
            ? new ArtResult(Convert.ToBase64String(art.Png), art.Width, art.Height, "image/png")
            : new ArtResult(null, 0, 0, "image/png");

    [HostMethod(Mw5SaveEditorMethodNames.LocGet)]
    public Task<LocResult> GetStrings() => editor.Read(_ => new LocResult(
        Loc.Instance.Language, [.. Loc.Languages.Select(l => new LanguageSlice(l.Code, l.Name))], Loc.Instance.Table()));
}
