using MechWarrior5.SaveEditor.Presentation.ViewModels;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

// The window's own methods, the answers to dialogs, and the pictures and strings every page uses.
public sealed partial class EditorMethods
{
    public Task<Done> ShellSetGameAsync(ShellSetGameParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Game: var game) => editor.Edit(shell => shell.Game = game.As<Game>()),
    };

    /// <summary>Opens a save in its game's editor. Returns at once: it may first ask about unsaved changes.</summary>
    public Task<Done> ShellOpenAsync(PathParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Path: var path) => editor.Edit(shell => EditorHost.Begin(() => shell.OpenPath(path))),
    };

    public Task<Done> ShellSetLanguageAsync(ShellSetLanguageParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Code: var code) => editor.Edit(shell =>
            shell.Mercs.SettingsPage.Language = RowIds.Pick(Loc.Languages, l => l.Code == code)),
    };

    /// <summary>
    /// Asks about unsaved changes before the window closes. Answers only when the player has, so call it without a
    /// short timeout.
    /// </summary>
    public async Task<ConfirmExitResult> ShellConfirmExitAsync(NoParams parameters, CancellationToken cancellationToken) =>
        new(await editor.ConfirmExit());

    /// <summary>Answers the question in the <c>dialog</c> slice; its path is what a picker chose.</summary>
    public Task<Done> DialogAnswerAsync(DialogAnswerParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Choice: var choice, Path: var path) => editor.Answer(id, choice, path),
    };

    public Task<ArtResult> ArtGetAsync(ArtGetParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Chassis: var chassis, Asset: var asset) => ArtGet(chassis, asset),
    };

    private async Task<ArtResult> ArtGet(string chassis, string? asset) =>
        await editor.Art(new MechArtKey(asset, chassis)) is { } art
            ? new ArtResult(Convert.ToBase64String(art.Png), art.Width, art.Height, "image/png")
            : new ArtResult(null, 0, 0, "image/png");

    public Task<LocResult> LocGetAsync(NoParams parameters, CancellationToken cancellationToken) => editor.Read(_ => new LocResult(
        Loc.Instance.Language, [.. Loc.Languages.Select(l => new LanguageSlice(l.Code, l.Name))], Loc.Instance.Table()));
}
