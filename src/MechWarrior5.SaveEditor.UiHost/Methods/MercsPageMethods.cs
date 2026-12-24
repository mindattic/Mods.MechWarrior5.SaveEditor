using System.Globalization;
using MechWarrior5.Mercs.SaveEditor.Core.Game;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Mercenaries pages that edit the open save.</summary>
public sealed class MercsPageMethods(EditorHost editor)
{
    /// <summary>Sets the fields that are given.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyEdit)]
    public Task CompanyEdit(
        string? companyName = null, long? cBills = null, int? reputation = null, string? dateText = null, int? arenaFame = null,
        bool? cantinasUnlocked = null, string? unlockToAdd = null) => On<CompanyViewModel>(vm =>
    {
        if (companyName is { } newCompanyName)
        {
            vm.CompanyName = newCompanyName;
        }

        if (cBills is { } newCBills)
        {
            vm.CBills = newCBills;
        }

        if (reputation is { } newReputation)
        {
            vm.Reputation = newReputation;
        }

        if (dateText is { } newDateText)
        {
            vm.DateText = newDateText;
        }

        if (arenaFame is { } newArenaFame)
        {
            vm.ArenaFame = newArenaFame;
        }

        if (cantinasUnlocked is { } newCantinasUnlocked)
        {
            vm.CantinasUnlocked = newCantinasUnlocked;
        }

        if (unlockToAdd is { } newUnlockToAdd)
        {
            vm.UnlockToAdd = RowIds.Pick(vm.TraitChoices, t => t.Asset == newUnlockToAdd);
        }
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyAddCBills)]
    public Task CompanyAddCBills(long amount) => On<CompanyViewModel>(vm => EditorHost.Run(vm.AddCBillsCommand, amount.ToString(CultureInfo.InvariantCulture)));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyMaxCBills)]
    public Task CompanyMaxCBills() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCBillsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyMoveDate)]
    public Task CompanyMoveDate() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MoveDateCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyExport)]
    public Task CompanyExport() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ExportCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyImport)]
    public Task CompanyImport() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ImportCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyUnlockTrait)]
    public Task CompanyUnlockTrait() => On<CompanyViewModel>(vm => EditorHost.Run(vm.UnlockTraitCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyArenaNextRank)]
    public Task CompanyArenaNextRank() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaNextRankCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyArenaMaxRank)]
    public Task CompanyArenaMaxRank() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaMaxRankCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyMaxCareers)]
    public Task CompanyMaxCareers() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCareersCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyLockTrait)]
    public Task CompanyLockTrait(string asset) => On<CompanyViewModel>(vm =>
        EditorHost.Run(vm.LockTraitCommand, RowIds.Pick(vm.UnlockedTraits, t => t.Asset == asset)));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanySetCareer)]
    public Task CompanySetCareer(int index, int points) => On<CompanyViewModel>(vm => Career(vm, index).Points = points);

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyCareerNextLevel)]
    public Task CompanyCareerNextLevel(int index) => On<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).NextLevelCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsCompanyCareerMax)]
    public Task CompanyCareerMax(int index) => On<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).MaxCommand));

    /// <summary>Sets the filters and counts that are given.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsEdit)]
    public Task MechsEdit(
        string? search = null, int? source = null, bool? ownedDlcOnly = null, bool? heroesOnly = null, bool? light = null,
        bool? medium = null, bool? heavy = null, bool? assault = null, int? copies = null, bool? showColdStorageOnly = null) => On<MechsViewModel>(vm =>
    {
        if (search is { } newSearch)
        {
            vm.Search = newSearch;
        }

        if (source is { } newSource)
        {
            vm.Source = RowIds.At(vm.Sources, newSource);
        }

        if (ownedDlcOnly is { } newOwnedDlcOnly)
        {
            vm.OwnedDlcOnly = newOwnedDlcOnly;
        }

        if (heroesOnly is { } newHeroesOnly)
        {
            vm.HeroesOnly = newHeroesOnly;
        }

        if (light is { } newLight)
        {
            vm.LightChecked = newLight;
        }

        if (medium is { } newMedium)
        {
            vm.MediumChecked = newMedium;
        }

        if (heavy is { } newHeavy)
        {
            vm.HeavyChecked = newHeavy;
        }

        if (assault is { } newAssault)
        {
            vm.AssaultChecked = newAssault;
        }

        if (copies is { } newCopies)
        {
            vm.Copies = newCopies;
        }

        if (showColdStorageOnly is { } newShowColdStorageOnly)
        {
            vm.ShowColdStorageOnly = newShowColdStorageOnly;
        }
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsTickCatalog)]
    public Task MechsTickCatalog(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsTickHangar)]
    public Task MechsTickHangar(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.HangarView, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsSelectAllVisible)]
    public Task MechsSelectAllVisible() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsClearSelection)]
    public Task MechsClearSelection() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsClearFilters)]
    public Task MechsClearFilters() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearFiltersCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsAddSelected)]
    public Task MechsAddSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsSelectAllHangar)]
    public Task MechsSelectAllHangar() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllHangarCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsClearHangarSelection)]
    public Task MechsClearHangarSelection() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearHangarSelectionCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsRemoveSelected)]
    public Task MechsRemoveSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsResetSelected)]
    public Task MechsResetSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.ResetSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsRepairSelected)]
    public Task MechsRepairSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsRepairAll)]
    public Task MechsRepairAll() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairAllCommand));

    /// <summary>Opens the Mech Lab for a hangar row, or for the one that is ticked.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsMechsEditLoadout)]
    public Task MechsEditLoadout(string? id = null) => On<MechsViewModel>(vm =>
        EditorHost.Run(vm.EditLoadoutCommand, id is null ? null : RowIds.Find(vm.HangarView, id)));

    /// <summary>Sets the filters and counts that are given.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryEdit)]
    public Task InventoryEdit(
        string? search = null, ItemFilter? filter = null, int? setCount = null, string? catalogSearch = null,
        ItemFilter? catalogFilter = null, int? addCount = null, bool? addAmmo = null, int? ammoCount = null) => On<InventoryViewModel>(vm =>
    {
        if (search is { } newSearch)
        {
            vm.Search = newSearch;
        }

        if (filter is { } newFilter)
        {
            vm.Filter = newFilter;
        }

        if (setCount is { } newSetCount)
        {
            vm.SetCount = newSetCount;
        }

        if (catalogSearch is { } newCatalogSearch)
        {
            vm.CatalogSearch = newCatalogSearch;
        }

        if (catalogFilter is { } newCatalogFilter)
        {
            vm.CatalogFilter = newCatalogFilter;
        }

        if (addCount is { } newAddCount)
        {
            vm.AddCount = newAddCount;
        }

        if (addAmmo is { } newAddAmmo)
        {
            vm.AddAmmo = newAddAmmo;
        }

        if (ammoCount is { } newAmmoCount)
        {
            vm.AmmoCount = newAmmoCount;
        }
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventorySetCount)]
    public Task InventorySetCount(string id, int count) => On<InventoryViewModel>(vm => RowIds.Find(vm.ItemsView, id).Count = count);

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryTick)]
    public Task InventoryTick(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.ItemsView, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryTickCatalog)]
    public Task InventoryTickCatalog(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryAddSelected)]
    public Task InventoryAddSelected() => On<InventoryViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventorySetSelectedCount)]
    public Task InventorySetSelectedCount() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SetSelectedCountCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryRemoveSelected)]
    public Task InventoryRemoveSelected() => On<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventorySelectAllVisible)]
    public Task InventorySelectAllVisible() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsInventoryClearSelection)]
    public Task InventoryClearSelection() => On<InventoryViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsSelect)]
    public Task PilotsSelect(string id) => On<PilotsViewModel>(vm => vm.Selected = RowIds.Find(vm.Pilots, id));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsSetHireAs)]
    public Task PilotsSetHireAs(HireStyle style) => On<PilotsViewModel>(vm => vm.HireAs = RowIds.Pick(vm.HireOptions, o => o.Style == style));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsHealAll)]
    public Task PilotsHealAll() => On<PilotsViewModel>(vm => EditorHost.Run(vm.HealAllCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsMaxAllCaps)]
    public Task PilotsMaxAllCaps() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MaxAllCapsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsTick)]
    public Task PilotsTick(string[] ids, bool on) => On<PilotsViewModel>(vm => RowIds.Tick(vm.Pilots, ids, on));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsHealTicked)]
    public Task PilotsHealTicked() => On<PilotsViewModel>(vm => EditorHost.Run(vm.HealTickedCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsMaxTickedCaps)]
    public Task PilotsMaxTickedCaps() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MaxTickedCapsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsHire)]
    public Task PilotsHire() => On<PilotsViewModel>(vm => EditorHost.Run(vm.HireCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsRelease)]
    public Task PilotsRelease() => On<PilotsViewModel>(vm => EditorHost.Run(vm.ReleaseCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsMoveUp)]
    public Task PilotsMoveUp() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MoveUpCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotsMoveDown)]
    public Task PilotsMoveDown() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MoveDownCommand));

    /// <summary>Sets the selected pilot's fields that are given.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotEdit)]
    public Task PilotEdit(
        string? fullName = null, string? callsign = null, string? bio = null, string? portrait = null, string? voice = null,
        int? salary = null, string? traitToAdd = null, string? persona = null) => Pilot(vm =>
    {
        if (fullName is { } newFullName)
        {
            vm.FullName = newFullName;
        }

        if (callsign is { } newCallsign)
        {
            vm.Callsign = newCallsign;
        }

        if (bio is { } newBio)
        {
            vm.Bio = newBio;
        }

        if (portrait is { } newPortrait)
        {
            vm.Portrait = newPortrait;
        }

        if (voice is { } newVoice)
        {
            vm.Voice = newVoice;
        }

        if (salary is { } newSalary)
        {
            vm.Salary = newSalary;
        }

        if (traitToAdd is { } newTraitToAdd)
        {
            vm.TraitToAdd = RowIds.Pick(vm.TraitChoices, t => t.Asset == newTraitToAdd);
        }

        if (persona is { } newPersona)
        {
            vm.Persona = RowIds.Pick(vm.Personas, p => p.Asset == newPersona);
        }
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotEditSkill)]
    public Task PilotEditSkill(int index, int? cap = null, int? experience = null) => Pilot(vm =>
    {
        var skill = RowIds.At(vm.Skills, index);

        if (cap is { } newCap)
        {
            skill.Cap = newCap;
        }

        if (experience is { } newExperience)
        {
            skill.Experience = newExperience;
        }
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotHeal)]
    public Task PilotHeal() => Pilot(vm => EditorHost.Run(vm.HealCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotMaxCaps)]
    public Task PilotMaxCaps() => Pilot(vm => EditorHost.Run(vm.MaxCapsCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotApplyPersona)]
    public Task PilotApplyPersona() => Pilot(vm => EditorHost.Run(vm.ApplyPersonaCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotAddTrait)]
    public Task PilotAddTrait() => Pilot(vm => EditorHost.Run(vm.AddTraitCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsPilotRemoveTrait)]
    public Task PilotRemoveTrait(string asset) => Pilot(vm =>
        EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset)));

    [HostMethod(Mw5SaveEditorMethodNames.MercsFactionsSetStanding)]
    public Task FactionsSetStanding(int index, int standing) => On<FactionsViewModel>(vm =>
    {
        var faction = RowIds.At(vm.Factions, index);
        faction.Standing = Math.Clamp(standing, faction.MinStanding, faction.MaxStanding);
    });

    /// <summary>Sets every standing; the active limit when none is given.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsFactionsSetAll)]
    public Task FactionsSetAll(int? standing = null) => On<FactionsViewModel>(vm =>
        EditorHost.Run(vm.SetAllCommand, standing?.ToString(CultureInfo.InvariantCulture) ?? "max"));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task On<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Mercs.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));

    private Task Pilot(Action<PilotViewModel> edit) => On<PilotsViewModel>(vm => edit(
        vm.Selected ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "No pilot is selected.")));

    private static CareerRowViewModel Career(CompanyViewModel vm, int index)
    {
        var career = RowIds.At(vm.Careers, index);
        return career.CanEdit
            ? career
            : throw new HostMethodException(JsonRpcErrorCodes.Refused, "Take a Cantina job in the game first: this save has no career list yet.");
    }
}
