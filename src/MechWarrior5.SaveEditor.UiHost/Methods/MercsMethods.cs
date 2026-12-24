using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Mercenaries editor: its save, navigation, and the Start and Settings pages.</summary>
public sealed class MercsMethods(EditorHost editor)
{
    [HostMethod(Mw5SaveEditorMethodNames.MercsNavigate)]
    public Task Navigate(Page page) => Main(vm => EditorHost.Run(vm.NavigateCommand, page));

    [HostMethod(Mw5SaveEditorMethodNames.MercsBrowse)]
    public Task Browse() => Main(vm => EditorHost.Run(vm.BrowseCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSave)]
    public Task Save() => Main(vm => EditorHost.Run(vm.SaveCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSaveAs)]
    public Task SaveAs() => Main(vm => EditorHost.Run(vm.SaveAsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsClose)]
    public Task Close() => Main(vm => EditorHost.Run(vm.CloseCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSetSaveName)]
    public Task SetSaveName(string name) => Main(vm => vm.SaveName = name);

    [HostMethod(Mw5SaveEditorMethodNames.MercsStartSelect)]
    public Task StartSelect(string folder) => On<StartViewModel>(vm =>
        vm.SelectedCampaign = RowIds.Pick(vm.Campaigns, c => c.Folder == folder));

    [HostMethod(Mw5SaveEditorMethodNames.MercsStartOpen)]
    public Task StartOpen(string path) => On<StartViewModel>(vm =>
        EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Campaigns.SelectMany(c => c.Saves), s => s.Path == path)));

    [HostMethod(Mw5SaveEditorMethodNames.MercsStartRescan)]
    public Task StartRescan() => On<StartViewModel>(vm => EditorHost.Run(vm.RescanCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSettingsEdit)]
    public Task SettingsEdit(bool? addonsOff = null, string? gameFolder = null) => On<SettingsViewModel>(vm =>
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

    [HostMethod(Mw5SaveEditorMethodNames.MercsSettingsSetAddon)]
    public Task SettingsSetAddon(string name, bool on) => On<SettingsViewModel>(vm =>
    {
        var addon = RowIds.Pick(vm.Addons, a => a.Name == name);
        if (!addon.CanToggle)
        {
            throw new HostMethodException(JsonRpcErrorCodes.Refused, addon.Status);
        }

        addon.IsOn = on;
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsSettingsOpenAddonsFolder)]
    public Task SettingsOpenAddonsFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.OpenAddonsFolderCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSettingsBrowseGameFolder)]
    public Task SettingsBrowseGameFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.BrowseGameFolderCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsSettingsRescanGame)]
    public Task SettingsRescanGame() => On<SettingsViewModel>(vm =>
    {
        // A folder that was right when it was chosen may be gone by now.
        EditorHost.CheckFolder(SettingsViewModel.GameFolderProblem(vm.GameFolder), "gameFolder");
        EditorHost.Run(vm.RescanGameCommand);
    });

    private Task Main(Action<MainViewModel> edit) => editor.Edit(shell => edit(shell.Mercs));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task On<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Mercs.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));
}
