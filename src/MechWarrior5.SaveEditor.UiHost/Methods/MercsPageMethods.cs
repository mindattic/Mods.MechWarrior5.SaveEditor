using System.Globalization;
using MechWarrior5.Mercs.SaveEditor.Core.Game;
using MechWarrior5.SaveEditor.Presentation.ViewModels;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

// The Mercenaries pages that edit the open save.
public sealed partial class EditorMethods
{
    /// <summary>Sets the fields that are given.</summary>
    public Task<Done> MercsCompanyEditAsync(MercsCompanyEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (
            CompanyName: var companyName, CBills: var cBills, Reputation: var reputation, DateText: var dateText,
            ArenaFame: var arenaFame, CantinasUnlocked: var cantinasUnlocked, UnlockToAdd: var unlockToAdd) =>
            MercsCompanyEdit(
                companyName, cBills, EditorHost.Whole(reputation), dateText, EditorHost.Whole(arenaFame), cantinasUnlocked,
                unlockToAdd),
    };

    private Task<Done> MercsCompanyEdit(
        string? companyName, long? cBills, int? reputation, string? dateText, int? arenaFame,
        bool? cantinasUnlocked, string? unlockToAdd) => OnMercsPage<CompanyViewModel>(vm =>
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

    public Task<Done> MercsCompanyAddCBillsAsync(MercsCompanyAddCBillsParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Amount: var amount) =>
            OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.AddCBillsCommand, amount.ToString(CultureInfo.InvariantCulture))),
    };

    public Task<Done> MercsCompanyMaxCBillsAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCBillsCommand));

    public Task<Done> MercsCompanyMoveDateAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.MoveDateCommand));

    public Task<Done> MercsCompanyExportAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.ExportCommand));

    public Task<Done> MercsCompanyImportAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.ImportCommand));

    public Task<Done> MercsCompanyUnlockTraitAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.UnlockTraitCommand));

    public Task<Done> MercsCompanyArenaNextRankAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaNextRankCommand));

    public Task<Done> MercsCompanyArenaMaxRankAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.ArenaMaxRankCommand));

    public Task<Done> MercsCompanyMaxCareersAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(vm.MaxCareersCommand));

    public Task<Done> MercsCompanyLockTraitAsync(AssetParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset) => OnMercsPage<CompanyViewModel>(vm =>
            EditorHost.Run(vm.LockTraitCommand, RowIds.Pick(vm.UnlockedTraits, t => t.Asset == asset))),
    };

    public Task<Done> MercsCompanySetCareerAsync(MercsCompanySetCareerParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Points: var points) => MercsCompanySetCareer(EditorHost.Whole(index), EditorHost.Whole(points)),
    };

    private Task<Done> MercsCompanySetCareer(int index, int points) =>
        OnMercsPage<CompanyViewModel>(vm => Career(vm, index).Points = points);

    public Task<Done> MercsCompanyCareerNextLevelAsync(IndexParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index) => MercsCompanyCareerNextLevel(EditorHost.Whole(index)),
    };

    private Task<Done> MercsCompanyCareerNextLevel(int index) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).NextLevelCommand));

    public Task<Done> MercsCompanyCareerMaxAsync(IndexParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index) => MercsCompanyCareerMax(EditorHost.Whole(index)),
    };

    private Task<Done> MercsCompanyCareerMax(int index) =>
        OnMercsPage<CompanyViewModel>(vm => EditorHost.Run(Career(vm, index).MaxCommand));

    /// <summary>Sets the filters and counts that are given.</summary>
    public Task<Done> MercsMechsEditAsync(MercsMechsEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (
            Search: var search, Source: var source, OwnedDlcOnly: var ownedDlcOnly, HeroesOnly: var heroesOnly, Light: var light,
            Medium: var medium, Heavy: var heavy, Assault: var assault, Copies: var copies,
            ShowColdStorageOnly: var showColdStorageOnly) =>
            MercsMechsEdit(
                search, EditorHost.Whole(source), ownedDlcOnly, heroesOnly, light, medium, heavy, assault, EditorHost.Whole(copies),
                showColdStorageOnly),
    };

    private Task<Done> MercsMechsEdit(
        string? search, int? source, bool? ownedDlcOnly, bool? heroesOnly, bool? light,
        bool? medium, bool? heavy, bool? assault, int? copies, bool? showColdStorageOnly) => OnMercsPage<MechsViewModel>(vm =>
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

    public Task<Done> MercsMechsTickCatalogAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnMercsPage<MechsViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on)),
    };

    public Task<Done> MercsMechsTickHangarAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnMercsPage<MechsViewModel>(vm => RowIds.Tick(vm.HangarView, ids, on)),
    };

    public Task<Done> MercsMechsSelectAllVisibleAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    public Task<Done> MercsMechsClearSelectionAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    public Task<Done> MercsMechsClearFiltersAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.ClearFiltersCommand));

    public Task<Done> MercsMechsAddSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    public Task<Done> MercsMechsSelectAllHangarAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllHangarCommand));

    public Task<Done> MercsMechsClearHangarSelectionAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.ClearHangarSelectionCommand));

    public Task<Done> MercsMechsRemoveSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    public Task<Done> MercsMechsResetSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.ResetSelectedCommand));

    public Task<Done> MercsMechsRepairSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.RepairSelectedCommand));

    public Task<Done> MercsMechsRepairAllAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<MechsViewModel>(vm => EditorHost.Run(vm.RepairAllCommand));

    /// <summary>Opens the Mech Lab for a hangar row, or for the one that is ticked.</summary>
    public Task<Done> MercsMechsEditLoadoutAsync(MercsMechsEditLoadoutParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id) => OnMercsPage<MechsViewModel>(vm =>
            EditorHost.Run(vm.EditLoadoutCommand, id is null ? null : RowIds.Find(vm.HangarView, id))),
    };

    /// <summary>Sets the filters and counts that are given.</summary>
    public Task<Done> MercsInventoryEditAsync(MercsInventoryEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (
            Search: var search, Filter: var filter, SetCount: var setCount, CatalogSearch: var catalogSearch,
            CatalogFilter: var catalogFilter, AddCount: var addCount, AddAmmo: var addAmmo, AmmoCount: var ammoCount) =>
            MercsInventoryEdit(
                search, filter?.As<ItemFilter>(), EditorHost.Whole(setCount), catalogSearch, catalogFilter?.As<ItemFilter>(),
                EditorHost.Whole(addCount), addAmmo, EditorHost.Whole(ammoCount)),
    };

    private Task<Done> MercsInventoryEdit(
        string? search, ItemFilter? filter, int? setCount, string? catalogSearch,
        ItemFilter? catalogFilter, int? addCount, bool? addAmmo, int? ammoCount) => OnMercsPage<InventoryViewModel>(vm =>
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

    public Task<Done> MercsInventorySetCountAsync(MercsInventorySetCountParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Count: var count) => MercsInventorySetCount(id, EditorHost.Whole(count)),
    };

    private Task<Done> MercsInventorySetCount(string id, int count) =>
        OnMercsPage<InventoryViewModel>(vm => RowIds.Find(vm.ItemsView, id).Count = count);

    public Task<Done> MercsInventoryTickAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnMercsPage<InventoryViewModel>(vm => RowIds.Tick(vm.ItemsView, ids, on)),
    };

    public Task<Done> MercsInventoryTickCatalogAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnMercsPage<InventoryViewModel>(vm => RowIds.Tick(vm.CatalogView, ids, on)),
    };

    public Task<Done> MercsInventoryAddSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<InventoryViewModel>(vm => EditorHost.Run(vm.AddSelectedCommand));

    public Task<Done> MercsInventorySetSelectedCountAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<InventoryViewModel>(vm => EditorHost.Run(vm.SetSelectedCountCommand));

    public Task<Done> MercsInventoryRemoveSelectedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveSelectedCommand));

    public Task<Done> MercsInventorySelectAllVisibleAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllVisibleCommand));

    public Task<Done> MercsInventoryClearSelectionAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<InventoryViewModel>(vm => EditorHost.Run(vm.ClearSelectionCommand));

    public Task<Done> MercsPilotsSelectAsync(RowParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id) => OnMercsPage<PilotsViewModel>(vm => vm.Selected = RowIds.Find(vm.Pilots, id)),
    };

    public Task<Done> MercsPilotsSetHireAsAsync(MercsPilotsSetHireAsParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Style: var style) => OnMercsPage<PilotsViewModel>(vm => vm.HireAs = RowIds.Pick(vm.HireOptions, o => o.Style == style.As<HireStyle>())),
    };

    public Task<Done> MercsPilotsHealAllAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.HealAllCommand));

    public Task<Done> MercsPilotsMaxAllCapsAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.MaxAllCapsCommand));

    public Task<Done> MercsPilotsTickAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnMercsPage<PilotsViewModel>(vm => RowIds.Tick(vm.Pilots, ids, on)),
    };

    public Task<Done> MercsPilotsHealTickedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.HealTickedCommand));

    public Task<Done> MercsPilotsMaxTickedCapsAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.MaxTickedCapsCommand));

    public Task<Done> MercsPilotsHireAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.HireCommand));

    public Task<Done> MercsPilotsReleaseAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.ReleaseCommand));

    public Task<Done> MercsPilotsMoveUpAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.MoveUpCommand));

    public Task<Done> MercsPilotsMoveDownAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnMercsPage<PilotsViewModel>(vm => EditorHost.Run(vm.MoveDownCommand));

    /// <summary>Sets the selected pilot's fields that are given.</summary>
    public Task<Done> MercsPilotEditAsync(MercsPilotEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (
            FullName: var fullName, Callsign: var callsign, Bio: var bio, Portrait: var portrait, Voice: var voice,
            Salary: var salary, TraitToAdd: var traitToAdd, Persona: var persona) =>
            MercsPilotEdit(fullName, callsign, bio, portrait, voice, EditorHost.Whole(salary), traitToAdd, persona),
    };

    private Task<Done> MercsPilotEdit(
        string? fullName, string? callsign, string? bio, string? portrait, string? voice,
        int? salary, string? traitToAdd, string? persona) => OnPilot(vm =>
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

    public Task<Done> MercsPilotEditSkillAsync(MercsPilotEditSkillParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Cap: var cap, Experience: var experience) =>
            MercsPilotEditSkill(EditorHost.Whole(index), EditorHost.Whole(cap), EditorHost.Whole(experience)),
    };

    private Task<Done> MercsPilotEditSkill(int index, int? cap, int? experience) => OnPilot(vm =>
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

    public Task<Done> MercsPilotHealAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnPilot(vm => EditorHost.Run(vm.HealCommand));

    public Task<Done> MercsPilotMaxCapsAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnPilot(vm => EditorHost.Run(vm.MaxCapsCommand));

    public Task<Done> MercsPilotApplyPersonaAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnPilot(vm => EditorHost.Run(vm.ApplyPersonaCommand));

    public Task<Done> MercsPilotAddTraitAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnPilot(vm => EditorHost.Run(vm.AddTraitCommand));

    public Task<Done> MercsPilotRemoveTraitAsync(AssetParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset) => OnPilot(vm =>
            EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset))),
    };

    public Task<Done> MercsFactionsSetStandingAsync(MercsFactionsSetStandingParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Standing: var standing) => MercsFactionsSetStanding(EditorHost.Whole(index), EditorHost.Whole(standing)),
    };

    private Task<Done> MercsFactionsSetStanding(int index, int standing) => OnMercsPage<FactionsViewModel>(vm =>
    {
        var faction = RowIds.At(vm.Factions, index);
        faction.Standing = Math.Clamp(standing, faction.MinStanding, faction.MaxStanding);
    });

    /// <summary>Sets every standing; the active limit when none is given.</summary>
    public Task<Done> MercsFactionsSetAllAsync(MercsFactionsSetAllParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Standing: var standing) => MercsFactionsSetAll(EditorHost.Whole(standing)),
    };

    private Task<Done> MercsFactionsSetAll(int? standing) => OnMercsPage<FactionsViewModel>(vm =>
        EditorHost.Run(vm.SetAllCommand, standing?.ToString(CultureInfo.InvariantCulture) ?? "max"));

    private Task<Done> OnPilot(Action<PilotViewModel> edit) => OnMercsPage<PilotsViewModel>(vm => edit(
        vm.Selected ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "No pilot is selected.")));

    private static CareerRowViewModel Career(CompanyViewModel vm, int index)
    {
        var career = RowIds.At(vm.Careers, index);
        return career.CanEdit
            ? career
            : throw new HostMethodException(JsonRpcErrorCodes.Refused, "Take a Cantina job in the game first: this save has no career list yet.");
    }
}
