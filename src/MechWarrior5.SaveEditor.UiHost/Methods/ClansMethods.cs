using System.Globalization;
using MechWarrior5.SaveEditor.Presentation.Clans;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Clans editor: its save, navigation and pages.</summary>
public sealed class ClansMethods(EditorHost editor)
{
    [HostMethod("clans.navigate")]
    public Task Navigate(Page page) => Main(vm => EditorHost.Run(vm.NavigateCommand, page));

    [HostMethod("clans.browse")]
    public Task Browse() => Main(vm => EditorHost.Run(vm.BrowseCommand));

    [HostMethod("clans.save")]
    public Task Save() => Main(vm => EditorHost.Run(vm.SaveCommand));

    [HostMethod("clans.close")]
    public Task Close() => Main(vm => EditorHost.Run(vm.CloseCommand));

    [HostMethod("clans.setSaveName")]
    public Task SetSaveName(string name) => Main(vm => vm.SaveName = name);

    [HostMethod("clans.start.open")]
    public Task StartOpen(string path) => On<StartViewModel>(vm => EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Saves, s => s.Path == path)));

    [HostMethod("clans.start.reload")]
    public Task StartReload() => On<StartViewModel>(vm => EditorHost.Run(vm.ReloadCommand));

    [HostMethod("clans.resources.setAmount")]
    public Task ResourcesSetAmount(string asset, int amount) => On<ResourcesViewModel>(vm => Amount(vm, asset).Amount = amount);

    [HostMethod("clans.resources.add")]
    public Task ResourcesAdd(string asset, int step) => On<ResourcesViewModel>(vm =>
        EditorHost.Run(Amount(vm, asset).AddCommand, step.ToString(CultureInfo.CurrentCulture)));

    [HostMethod("clans.mechs.edit")]
    public Task MechsEdit(string? filter = null, int? copies = null, string? newName = null) => On<MechsViewModel>(vm =>
    {
        if (filter is { } newFilter)
        {
            vm.Filter = newFilter;
        }

        if (copies is { } newCopies)
        {
            vm.Copies = newCopies;
        }

        if (newName is { } newNewName)
        {
            vm.NewName = newNewName;
        }
    });

    [HostMethod("clans.mechs.tick")]
    public Task MechsTick(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.View, ids, on));

    [HostMethod("clans.mechs.selectAll")]
    public Task MechsSelectAll() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    [HostMethod("clans.mechs.selectNone")]
    public Task MechsSelectNone() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    [HostMethod("clans.mechs.selectDamaged")]
    public Task MechsSelectDamaged() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectDamagedCommand));

    [HostMethod("clans.mechs.repair")]
    public Task MechsRepair() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairCommand));

    [HostMethod("clans.mechs.duplicate")]
    public Task MechsDuplicate() => On<MechsViewModel>(vm => EditorHost.Run(vm.DuplicateCommand));

    [HostMethod("clans.mechs.remove")]
    public Task MechsRemove() => On<MechsViewModel>(vm => EditorHost.Run(vm.RemoveCommand));

    [HostMethod("clans.mechs.rename")]
    public Task MechsRename() => On<MechsViewModel>(vm => EditorHost.Run(vm.RenameCommand));

    [HostMethod("clans.pilots.edit")]
    public Task PilotsEdit(string id, int? experience = null, string? skillToAdd = null) => On<PilotsViewModel>(vm =>
    {
        var pilot = RowIds.Find(vm.Pilots, id);

        if (experience is { } newExperience)
        {
            pilot.Experience = newExperience;
        }

        if (skillToAdd is { } newSkillToAdd)
        {
            pilot.SkillToAdd = RowIds.Pick(pilot.SkillChoices, s => s.Asset == newSkillToAdd);
        }
    });

    [HostMethod("clans.pilots.addXp")]
    public Task PilotsAddXp(string id, int step) => On<PilotsViewModel>(vm =>
        EditorHost.Run(RowIds.Find(vm.Pilots, id).AddXpCommand, step.ToString(CultureInfo.CurrentCulture)));

    [HostMethod("clans.pilots.addSkill")]
    public Task PilotsAddSkill(string id) => On<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).AddSkillCommand));

    [HostMethod("clans.pilots.maxSkills")]
    public Task PilotsMaxSkills(string id) => On<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).MaxSkillsCommand));

    [HostMethod("clans.pilots.setRank")]
    public Task PilotsSetRank(string id, string asset, int rank) => On<PilotsViewModel>(vm => Skill(vm, id, asset).Rank = rank);

    [HostMethod("clans.pilots.removeSkill")]
    public Task PilotsRemoveSkill(string id, string asset) => On<PilotsViewModel>(vm => EditorHost.Run(Skill(vm, id, asset).RemoveCommand));

    [HostMethod("clans.inventory.edit")]
    public Task InventoryEdit(string? filter = null, int? addCount = null, string? itemToAdd = null) => On<InventoryViewModel>(vm =>
    {
        if (filter is { } newFilter)
        {
            vm.Filter = newFilter;
        }

        if (addCount is { } newAddCount)
        {
            vm.AddCount = newAddCount;
        }

        if (itemToAdd is { } newItemToAdd)
        {
            vm.ItemToAdd = RowIds.Pick(vm.Catalog, i => i.Asset == newItemToAdd);
        }
    });

    [HostMethod("clans.inventory.setQuantity")]
    public Task InventorySetQuantity(string id, int quantity) => On<InventoryViewModel>(vm => RowIds.Find(vm.View, id).Quantity = quantity);

    [HostMethod("clans.inventory.tick")]
    public Task InventoryTick(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.View, ids, on));

    [HostMethod("clans.inventory.addToTicked")]
    public Task InventoryAddToTicked(int amount) => On<InventoryViewModel>(vm =>
        EditorHost.Run(vm.AddToTickedCommand, amount.ToString(CultureInfo.CurrentCulture)));

    [HostMethod("clans.inventory.addItem")]
    public Task InventoryAddItem() => On<InventoryViewModel>(vm => EditorHost.Run(vm.AddItemCommand));

    [HostMethod("clans.inventory.removeTicked")]
    public Task InventoryRemoveTicked() => On<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveTickedCommand));

    [HostMethod("clans.inventory.selectAll")]
    public Task InventorySelectAll() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    [HostMethod("clans.inventory.selectNone")]
    public Task InventorySelectNone() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    [HostMethod("clans.settings.setSaveFolder")]
    public Task SettingsSetSaveFolder(string folder) => On<SettingsViewModel>(vm => vm.SaveFolder = folder);

    [HostMethod("clans.settings.resetFolder")]
    public Task SettingsResetFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.ResetFolderCommand));

    [HostMethod("clans.settings.chooseOodle")]
    public Task SettingsChooseOodle() => On<SettingsViewModel>(vm => EditorHost.Run(vm.ChooseOodleCommand));

    [HostMethod("clans.settings.searchAgain")]
    public Task SettingsSearchAgain() => On<SettingsViewModel>(vm => EditorHost.Run(vm.SearchAgainCommand));

    private Task Main(Action<ClansMainViewModel> edit) => editor.Edit(shell => edit(shell.Clans));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task On<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Clans.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));

    private static AmountRow Amount(ResourcesViewModel vm, string asset) =>
        RowIds.Pick([.. vm.Currencies, .. vm.Salvage, .. vm.CrewRows, .. vm.MechXp], (AmountRow r) => r.Asset == asset);

    private static SkillRow Skill(PilotsViewModel vm, string id, string asset) =>
        RowIds.Pick(RowIds.Find(vm.Pilots, id).Skills, s => s.Asset == asset);
}
