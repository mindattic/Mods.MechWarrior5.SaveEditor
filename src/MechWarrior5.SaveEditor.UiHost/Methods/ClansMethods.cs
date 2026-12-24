using System.Globalization;
using MechWarrior5.SaveEditor.Presentation.Clans;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Clans editor: its save, navigation and pages.</summary>
public sealed class ClansMethods(EditorHost editor)
{
    [HostMethod(Mw5SaveEditorMethodNames.ClansNavigate)]
    public Task Navigate(Page page) => Main(vm => EditorHost.Run(vm.NavigateCommand, page));

    [HostMethod(Mw5SaveEditorMethodNames.ClansBrowse)]
    public Task Browse() => Main(vm => EditorHost.Run(vm.BrowseCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansSave)]
    public Task Save() => Main(vm => EditorHost.Run(vm.SaveCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansClose)]
    public Task Close() => Main(vm => EditorHost.Run(vm.CloseCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansSetSaveName)]
    public Task SetSaveName(string name) => Main(vm => vm.SaveName = name);

    [HostMethod(Mw5SaveEditorMethodNames.ClansStartOpen)]
    public Task StartOpen(string path) => On<StartViewModel>(vm => EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Saves, s => s.Path == path)));

    [HostMethod(Mw5SaveEditorMethodNames.ClansStartReload)]
    public Task StartReload() => On<StartViewModel>(vm => EditorHost.Run(vm.ReloadCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansResourcesSetAmount)]
    public Task ResourcesSetAmount(string asset, int amount) => On<ResourcesViewModel>(vm => Amount(vm, asset).Amount = amount);

    [HostMethod(Mw5SaveEditorMethodNames.ClansResourcesAdd)]
    public Task ResourcesAdd(string asset, int step) => On<ResourcesViewModel>(vm =>
        EditorHost.Run(Amount(vm, asset).AddCommand, step.ToString(CultureInfo.CurrentCulture)));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsEdit)]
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

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsTick)]
    public Task MechsTick(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.View, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsSelectAll)]
    public Task MechsSelectAll() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsSelectNone)]
    public Task MechsSelectNone() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsSelectDamaged)]
    public Task MechsSelectDamaged() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectDamagedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsRepair)]
    public Task MechsRepair() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsDuplicate)]
    public Task MechsDuplicate() => On<MechsViewModel>(vm => EditorHost.Run(vm.DuplicateCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsRemove)]
    public Task MechsRemove() => On<MechsViewModel>(vm => EditorHost.Run(vm.RemoveCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansMechsRename)]
    public Task MechsRename() => On<MechsViewModel>(vm => EditorHost.Run(vm.RenameCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsEdit)]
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

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsAddXp)]
    public Task PilotsAddXp(string id, int step) => On<PilotsViewModel>(vm =>
        EditorHost.Run(RowIds.Find(vm.Pilots, id).AddXpCommand, step.ToString(CultureInfo.CurrentCulture)));

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsAddSkill)]
    public Task PilotsAddSkill(string id) => On<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).AddSkillCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsMaxSkills)]
    public Task PilotsMaxSkills(string id) => On<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).MaxSkillsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsSetRank)]
    public Task PilotsSetRank(string id, string asset, int rank) => On<PilotsViewModel>(vm => Skill(vm, id, asset).Rank = rank);

    [HostMethod(Mw5SaveEditorMethodNames.ClansPilotsRemoveSkill)]
    public Task PilotsRemoveSkill(string id, string asset) => On<PilotsViewModel>(vm => EditorHost.Run(Skill(vm, id, asset).RemoveCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventoryEdit)]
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

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventorySetQuantity)]
    public Task InventorySetQuantity(string id, int quantity) => On<InventoryViewModel>(vm => RowIds.Find(vm.View, id).Quantity = quantity);

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventoryTick)]
    public Task InventoryTick(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.View, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventoryAddToTicked)]
    public Task InventoryAddToTicked(int amount) => On<InventoryViewModel>(vm =>
        EditorHost.Run(vm.AddToTickedCommand, amount.ToString(CultureInfo.CurrentCulture)));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventoryAddItem)]
    public Task InventoryAddItem() => On<InventoryViewModel>(vm => EditorHost.Run(vm.AddItemCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventoryRemoveTicked)]
    public Task InventoryRemoveTicked() => On<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveTickedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventorySelectAll)]
    public Task InventorySelectAll() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansInventorySelectNone)]
    public Task InventorySelectNone() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansSettingsSetSaveFolder)]
    public Task SettingsSetSaveFolder(string folder) => On<SettingsViewModel>(vm =>
    {
        EditorHost.CheckFolder(SettingsViewModel.SaveFolderProblem(folder), "folder");
        vm.SaveFolder = folder.Trim();
    });

    [HostMethod(Mw5SaveEditorMethodNames.ClansSettingsResetFolder)]
    public Task SettingsResetFolder() => On<SettingsViewModel>(vm => EditorHost.Run(vm.ResetFolderCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansSettingsChooseOodle)]
    public Task SettingsChooseOodle() => On<SettingsViewModel>(vm => EditorHost.Run(vm.ChooseOodleCommand));

    [HostMethod(Mw5SaveEditorMethodNames.ClansSettingsSearchAgain)]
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
