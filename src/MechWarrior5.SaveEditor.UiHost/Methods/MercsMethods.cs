using MechWarrior5.SaveEditor.Presentation.ViewModels;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

// The Mercenaries editor: its save, navigation, and the Start and Settings pages.
public sealed partial class EditorMethods
{
    public Task<Done> MercsNavigateAsync(MercsNavigateParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Page: var page) => OnMercs(vm => EditorHost.Run(vm.NavigateCommand, page.As<Page>())),
    };

    public Task<Done> MercsBrowseAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercs(vm => EditorHost.Run(vm.BrowseCommand));

    public Task<Done> MercsSaveAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercs(vm => EditorHost.Run(vm.SaveCommand));

    public Task<Done> MercsSaveAsAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercs(vm => EditorHost.Run(vm.SaveAsCommand));

    public Task<Done> MercsCloseAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercs(vm => EditorHost.Run(vm.CloseCommand));

    public Task<Done> MercsSetSaveNameAsync(NameParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Name: var name) => OnMercs(vm => vm.SaveName = name),
    };

    public Task<Done> MercsStartSelectAsync(MercsStartSelectParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Folder: var folder) => OnMercsPage<StartViewModel>(vm =>
            vm.SelectedCampaign = RowIds.Pick(vm.Campaigns, c => c.Folder == folder)),
    };

    public Task<Done> MercsStartOpenAsync(PathParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Path: var path) => OnMercsPage<StartViewModel>(vm =>
            EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Campaigns.SelectMany(c => c.Saves), s => s.Path == path))),
    };

    public Task<Done> MercsStartRescanAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<StartViewModel>(vm => EditorHost.Run(vm.RescanCommand));

    public Task<Done> MercsSettingsEditAsync(MercsSettingsEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (AddonsOff: var addonsOff, GameFolder: var gameFolder) => MercsSettingsEdit(addonsOff, gameFolder),
    };

    private Task<Done> MercsSettingsEdit(bool? addonsOff, string? gameFolder) => OnMercsPage<SettingsViewModel>(vm =>
    {
        EditorHost.CheckFolder(gameFolder is null ? null : SettingsViewModel.GameFolderProblem(gameFolder), "gameFolder");
        if (addonsOff is { } newAddonsOff)
        {
            vm.AddonsOff = newAddonsOff;
        }

        if (gameFolder is { } newGameFolder)
        {
            vm.GameFolder = newGameFolder.Trim();
        }
    });

    public Task<Done> MercsSettingsSetAddonAsync(MercsSettingsSetAddonParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Name: var name, On: var on) => MercsSettingsSetAddon(name, on),
    };

    private Task<Done> MercsSettingsSetAddon(string name, bool on) => OnMercsPage<SettingsViewModel>(vm =>
    {
        var addon = RowIds.Pick(vm.Addons, a => a.Name == name);
        if (!addon.CanToggle)
        {
            throw new HostMethodException(JsonRpcErrorCodes.Refused, addon.Status);
        }

        addon.IsOn = on;
    });

    public Task<Done> MercsSettingsOpenAddonsFolderAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<SettingsViewModel>(vm => EditorHost.Run(vm.OpenAddonsFolderCommand));

    public Task<Done> MercsSettingsBrowseGameFolderAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<SettingsViewModel>(vm => EditorHost.Run(vm.BrowseGameFolderCommand));

    public Task<Done> MercsSettingsRescanGameAsync(NoParams parameters, CancellationToken cancellationToken) => OnMercsPage<SettingsViewModel>(vm =>
    {
        // A folder that was right when it was chosen may be gone by now.
        EditorHost.CheckFolder(SettingsViewModel.GameFolderProblem(vm.GameFolder), "gameFolder");
        EditorHost.Run(vm.RescanGameCommand);
    });

    private Task<Done> OnMercs(Action<MainViewModel> edit) => editor.Edit(shell => edit(shell.Mercs));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task<Done> OnMercsPage<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Mercs.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));
}
