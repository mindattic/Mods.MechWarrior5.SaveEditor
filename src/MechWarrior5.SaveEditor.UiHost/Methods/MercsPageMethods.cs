using System.Globalization;
using MechWarrior5.Mercs.SaveEditor.Core.Game;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Mercenaries pages that edit the open save.</summary>
public sealed class MercsPageMethods(EditorHost editor)
{
    /// <summary>Sets the fields that are given.</summary>
    [HostMethod("mercs.company.edit")]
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

    [HostMethod("mercs.company.addCBills")]
    public Task CompanyAddCBills(long amount) => On<CompanyViewModel>(vm => EditorHost.Run(vm.AddCBillsCommand, amount.ToString(CultureInfo.InvariantCulture)));

    [HostMethod("mercs.company.maxCBills")]
    public Task CompanyMaxCBills() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCBillsCommand));

    [HostMethod("mercs.company.moveDate")]
    public Task CompanyMoveDate() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MoveDateCommand));

    [HostMethod("mercs.company.export")]
    public Task CompanyExport() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ExportCommand));

    [HostMethod("mercs.company.import")]
    public Task CompanyImport() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ImportCommand));

    [HostMethod("mercs.company.unlockTrait")]
    public Task CompanyUnlockTrait() => On<CompanyViewModel>(vm => EditorHost.Run(vm.UnlockTraitCommand));

    [HostMethod("mercs.company.arenaNextRank")]
    public Task CompanyArenaNextRank() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaNextRankCommand));

    [HostMethod("mercs.company.arenaMaxRank")]
    public Task CompanyArenaMaxRank() => On<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaMaxRankCommand));

    [HostMethod("mercs.company.maxCareers")]
    public Task CompanyMaxCareers() => On<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCareersCommand));

    [HostMethod("mercs.company.lockTrait")]
    public Task CompanyLockTrait(string asset) => On<CompanyViewModel>(vm =>
        EditorHost.Run(vm.LockTraitCommand, RowIds.Pick(vm.UnlockedTraits, t => t.Asset == asset)));

    [HostMethod("mercs.company.setCareer")]
    public Task CompanySetCareer(int index, int points) => On<CompanyViewModel>(vm => Career(vm, index).Points = points);

    [HostMethod("mercs.company.careerNextLevel")]
    public Task CompanyCareerNextLevel(int index) => On<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).NextLevelCommand));

    [HostMethod("mercs.company.careerMax")]
    public Task CompanyCareerMax(int index) => On<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).MaxCommand));

    /// <summary>Sets the filters and counts that are given.</summary>
    [HostMethod("mercs.mechs.edit")]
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

    [HostMethod("mercs.mechs.tickCatalog")]
    public Task MechsTickCatalog(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on));

    [HostMethod("mercs.mechs.tickHangar")]
    public Task MechsTickHangar(string[] ids, bool on) => On<MechsViewModel>(vm => RowIds.Tick(vm.HangarView, ids, on));

    [HostMethod("mercs.mechs.selectAllVisible")]
    public Task MechsSelectAllVisible() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    [HostMethod("mercs.mechs.clearSelection")]
    public Task MechsClearSelection() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    [HostMethod("mercs.mechs.clearFilters")]
    public Task MechsClearFilters() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearFiltersCommand));

    [HostMethod("mercs.mechs.addSelected")]
    public Task MechsAddSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    [HostMethod("mercs.mechs.selectAllHangar")]
    public Task MechsSelectAllHangar() => On<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllHangarCommand));

    [HostMethod("mercs.mechs.clearHangarSelection")]
    public Task MechsClearHangarSelection() => On<MechsViewModel>(vm => EditorHost.Run(vm.ClearHangarSelectionCommand));

    [HostMethod("mercs.mechs.removeSelected")]
    public Task MechsRemoveSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    [HostMethod("mercs.mechs.resetSelected")]
    public Task MechsResetSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.ResetSelectedCommand));

    [HostMethod("mercs.mechs.repairSelected")]
    public Task MechsRepairSelected() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairSelectedCommand));

    [HostMethod("mercs.mechs.repairAll")]
    public Task MechsRepairAll() => On<MechsViewModel>(vm => EditorHost.Run(vm.RepairAllCommand));

    /// <summary>Opens the Mech Lab for a hangar row, or for the one that is ticked.</summary>
    [HostMethod("mercs.mechs.editLoadout")]
    public Task MechsEditLoadout(string? id = null) => On<MechsViewModel>(vm =>
        EditorHost.Run(vm.EditLoadoutCommand, id is null ? null : RowIds.Find(vm.HangarView, id)));

    /// <summary>Sets the filters and counts that are given.</summary>
    [HostMethod("mercs.inventory.edit")]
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

    [HostMethod("mercs.inventory.setCount")]
    public Task InventorySetCount(string id, int count) => On<InventoryViewModel>(vm => RowIds.Find(vm.ItemsView, id).Count = count);

    [HostMethod("mercs.inventory.tick")]
    public Task InventoryTick(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.ItemsView, ids, on));

    [HostMethod("mercs.inventory.tickCatalog")]
    public Task InventoryTickCatalog(string[] ids, bool on) => On<InventoryViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on));

    [HostMethod("mercs.inventory.addSelected")]
    public Task InventoryAddSelected() => On<InventoryViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    [HostMethod("mercs.inventory.setSelectedCount")]
    public Task InventorySetSelectedCount() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SetSelectedCountCommand));

    [HostMethod("mercs.inventory.removeSelected")]
    public Task InventoryRemoveSelected() => On<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    [HostMethod("mercs.inventory.selectAllVisible")]
    public Task InventorySelectAllVisible() => On<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    [HostMethod("mercs.inventory.clearSelection")]
    public Task InventoryClearSelection() => On<InventoryViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    [HostMethod("mercs.pilots.select")]
    public Task PilotsSelect(string id) => On<PilotsViewModel>(vm => vm.Selected = RowIds.Find(vm.Pilots, id));

    [HostMethod("mercs.pilots.setHireAs")]
    public Task PilotsSetHireAs(HireStyle style) => On<PilotsViewModel>(vm => vm.HireAs = RowIds.Pick(vm.HireOptions, o => o.Style == style));

    [HostMethod("mercs.pilots.healAll")]
    public Task PilotsHealAll() => On<PilotsViewModel>(vm => EditorHost.Run(vm.HealAllCommand));

    [HostMethod("mercs.pilots.maxAllCaps")]
    public Task PilotsMaxAllCaps() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MaxAllCapsCommand));

    [HostMethod("mercs.pilots.hire")]
    public Task PilotsHire() => On<PilotsViewModel>(vm => EditorHost.Run(vm.HireCommand));

    [HostMethod("mercs.pilots.release")]
    public Task PilotsRelease() => On<PilotsViewModel>(vm => EditorHost.Run(vm.ReleaseCommand));

    [HostMethod("mercs.pilots.moveUp")]
    public Task PilotsMoveUp() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MoveUpCommand));

    [HostMethod("mercs.pilots.moveDown")]
    public Task PilotsMoveDown() => On<PilotsViewModel>(vm => EditorHost.Run(vm.MoveDownCommand));

    /// <summary>Sets the selected pilot's fields that are given.</summary>
    [HostMethod("mercs.pilot.edit")]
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

    [HostMethod("mercs.pilot.editSkill")]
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

    [HostMethod("mercs.pilot.heal")]
    public Task PilotHeal() => Pilot(vm => EditorHost.Run(vm.HealCommand));

    [HostMethod("mercs.pilot.maxCaps")]
    public Task PilotMaxCaps() => Pilot(vm => EditorHost.Run(vm.MaxCapsCommand));

    [HostMethod("mercs.pilot.applyPersona")]
    public Task PilotApplyPersona() => Pilot(vm => EditorHost.Run(vm.ApplyPersonaCommand));

    [HostMethod("mercs.pilot.addTrait")]
    public Task PilotAddTrait() => Pilot(vm => EditorHost.Run(vm.AddTraitCommand));

    [HostMethod("mercs.pilot.removeTrait")]
    public Task PilotRemoveTrait(string asset) => Pilot(vm =>
        EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset)));

    [HostMethod("mercs.factions.setStanding")]
    public Task FactionsSetStanding(int index, int standing) => On<FactionsViewModel>(vm =>
    {
        var faction = RowIds.At(vm.Factions, index);
        faction.Standing = Math.Clamp(standing, faction.MinStanding, faction.MaxStanding);
    });

    /// <summary>Sets every standing; the active limit when none is given.</summary>
    [HostMethod("mercs.factions.setAll")]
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
