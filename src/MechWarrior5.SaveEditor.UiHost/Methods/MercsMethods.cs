using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Mercenaries editor: its save, navigation, and the Start and Settings pages.</summary>
public sealed class MercsMethods(EditorHost editor)
{
    [HostMethod("mercs.navigate")]
    public Task Navigate(Page page) => Main(vm => EditorHost.Run(vm.NavigateCommand, page));

    [HostMethod("mercs.browse")]
    public Task Browse() => Main(vm => EditorHost.Run(vm.BrowseCommand));

    [HostMethod("mercs.save")]
    public Task Save() => Main(vm => EditorHost.Run(vm.SaveCommand));

    [HostMethod("mercs.saveAs")]
    public Task SaveAs() => Main(vm => EditorHost.Run(vm.SaveAsCommand));

    [HostMethod("mercs.close")]
    public Task Close() => Main(vm => EditorHost.Run(vm.CloseCommand));

    [HostMethod("mercs.setSaveName")]
    public Task SetSaveName(string name) => Main(vm => vm.SaveName = name);

    [HostMethod("mercs.start.select")]
    public Task StartSelect(string folder) => On<StartViewModel>(vm =>
        vm.SelectedCampaign = RowIds.Pick(vm.Campaigns, c => c.Folder == folder));

    [HostMethod("mercs.start.open")]
    public Task StartOpen(string path) => On<StartViewModel>(vm =>
        EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Campaigns.SelectMany(c => c.Saves), s => s.Path == path)));

    [HostMethod("mercs.start.rescan")]
    public Task StartRescan() => On<StartViewModel>(vm => EditorHost.Run(vm.RescanCommand));

    [HostMethod("mercs.settings.edit")]
    public Task SettingsEdit(bool? addonsOff = null, string? gameFolder = null) => On<SettingsViewModel>(vm =>
    {
        if (addonsOff is { } newAddonsOff)
        {
            vm.AddonsOff = newAddonsOff;
        }

        if (gameFolder is { } newGameFolder)
        {
            vm.GameFolder = newGameFolder;
        }
    });

    [HostMethod("mercs.settings.setAddon")]
    public Task SettingsSetAddon(string name, bool on) => On<SettingsViewModel>(vm =>
    {
        var addon = RowIds.Pick(vm.Addons, a => a.Name == name);
        if (!addon.CanToggle)
        {
            throw new HostMethodException(JsonRpcErrorCodes.Refused, addon.Status);
        }

        addon.IsOn = on;
    });

    [HostMethod("mercs.settings.openAddonsFolder")]
    public Task SettingsOpenAddonsFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.OpenAddonsFolderCommand));

    [HostMethod("mercs.settings.browseGameFolder")]
    public Task SettingsBrowseGameFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.BrowseGameFolderCommand));

    [HostMethod("mercs.settings.rescanGame")]
    public Task SettingsRescanGame() => On<SettingsViewModel>(vm => EditorHost.Run(vm.RescanGameCommand));

    private Task Main(Action<MainViewModel> edit) => editor.Edit(shell => edit(shell.Mercs));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task On<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Mercs.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));
}
