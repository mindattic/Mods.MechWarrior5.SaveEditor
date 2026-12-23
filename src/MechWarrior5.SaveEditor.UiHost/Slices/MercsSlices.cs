using MechWarrior5.Mercs.SaveEditor.Core.Catalog;
using MechWarrior5.Mercs.SaveEditor.Core.Game;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>The Mercenaries editor's slices, <c>mercs.*</c>.</summary>
public static class MercsSlices
{
    public static void Publish(IElectronState state, MainViewModel main)
    {
        // The pages first: a client that sees mercs.main name a page already has that page.
        state.Set("mercs.start", main.CurrentView is StartViewModel start ? MercsStartSlice.Of(start) : null);
        state.Set("mercs.company", main.CurrentView is CompanyViewModel company ? CompanySlice.Of(company) : null);
        state.Set("mercs.mechs", main.CurrentView is MechsViewModel mechs ? MercsMechsSlice.Of(mechs) : null);
        state.Set("mercs.inventory", main.CurrentView is InventoryViewModel inventory ? MercsInventorySlice.Of(inventory) : null);
        state.Set("mercs.pilots", main.CurrentView is PilotsViewModel pilots ? MercsPilotsSlice.Of(pilots) : null);
        state.Set("mercs.factions", main.CurrentView is FactionsViewModel factions ? FactionsSlice.Of(factions) : null);
        state.Set("mercs.settings", main.CurrentView is SettingsViewModel settings ? MercsSettingsSlice.Of(settings) : null);
        state.Set("mercs.main", new MercsMainSlice(
            main.Page, main.HasDocument, main.FileName, main.SaveTitle, main.WindowTitle, main.SaveName, main.SaveLabel,
            main.IsOriginal, main.IsDirty, main.Toast, main.DlcSummary, main.GameDataSummary));
    }
}

public sealed record MercsMainSlice(
    Page Page, bool HasDocument, string? FileName, string? SaveTitle, string WindowTitle, string SaveName, string SaveLabel,
    bool IsOriginal, bool IsDirty, string? Toast, string DlcSummary, string GameDataSummary);

public sealed record MercsStartSlice(IReadOnlyList<CampaignInfo> Campaigns, string? SelectedFolder, string SaveRoot)
{
    public static MercsStartSlice Of(StartViewModel vm) => new([.. vm.Campaigns], vm.SelectedCampaign?.Folder, vm.SaveRoot);
}

public sealed record AddonSlice(
    string Name, string File, string Requires, string? Source, string Status, bool IsActive, bool IsProblem, bool CanToggle, bool IsOn);

public sealed record CompatibilitySlice(
    string Severity, bool IsProblem, string Mod, string Category, string Subject, string Value, string Reason, string? Url);

public sealed record MercsSettingsSlice(
    IReadOnlyList<AddonSlice> Addons, bool AddonsOff, IReadOnlyList<string> LimitLines, IReadOnlyList<string> Collisions,
    IReadOnlyList<CompatibilitySlice> Compatibility, string CompatibilitySummary, string GameFolder, string GameDataSummary,
    string Version, string SettingsFile)
{
    public static MercsSettingsSlice Of(SettingsViewModel vm) => new(
        [.. vm.Addons.Select(a => new AddonSlice(a.Name, a.File, a.Requires, a.Source, a.Status, a.IsActive, a.IsProblem, a.CanToggle, a.IsOn))],
        vm.AddonsOff, vm.LimitLines, vm.Collisions,
        [.. vm.Compatibility.Select(c => new CompatibilitySlice(
            c.SeverityLabel, c.IsProblem, c.ModLabel, c.Line.Category, c.Line.Subject, c.Line.Value, c.Line.Reason, c.Line.Url))],
        vm.CompatibilitySummary, vm.GameFolder, vm.MainViewSummary, vm.Version, vm.SettingsFile);
}

public sealed record CareerSlice(string Name, string? Source, int Points, int MaxPoints, string LevelText, bool CanEdit);

public sealed record CompanySlice(
    string CompanyName, long CBills, string CBillsText, int Reputation, string CampaignDate, string DateText, string? GameVersion,
    int MechBayCount, int ColdStorageCount, int PilotCount, int ItemCount, IReadOnlyList<DlcRow> Dlcs, string DlcNote,
    bool HasMechTraits, IReadOnlyList<Choice> UnlockedTraits, IReadOnlyList<Choice> TraitChoices, string? UnlockToAdd,
    bool HasCantinas, bool CantinasUnlocked, bool HasCareers, bool CareersNeedStart, IReadOnlyList<CareerSlice> Careers,
    bool HasArenaFame, int ArenaFame, string ArenaFameText)
{
    public static CompanySlice Of(CompanyViewModel vm) => new(
        vm.CompanyName, vm.CBills, vm.CBillsText, vm.Reputation, vm.CampaignDate, vm.DateText, vm.GameVersion,
        vm.MechBayCount, vm.ColdStorageCount, vm.PilotCount, vm.ItemCount, vm.Dlcs, vm.DlcNote,
        vm.HasMechTraits, Choice.Of(vm.UnlockedTraits), Choice.Of(vm.TraitChoices), vm.UnlockToAdd?.Asset,
        vm.HasCantinas, vm.CantinasUnlocked, vm.HasCareers, vm.CareersNeedStart,
        [.. vm.Careers.Select(c => new CareerSlice(c.Name, c.Source, c.Points, c.MaxPoints, c.LevelText, c.CanEdit))],
        vm.HasArenaFame, vm.ArenaFame, vm.ArenaFameText);
}

public sealed record CatalogMechSlice(
    string Id, string Code, string Title, string Subtitle, string Initials, string ClassLabel, string? DlcCode, string? DlcName,
    bool IsMod, bool IsHero, bool IsDlcOwned, int OwnedCount, bool IsChecked, ArtRef? Art);

public sealed record HangarMechSlice(
    string Id, string Code, string Title, string Subtitle, string Initials, string Location, int Tons,
    bool IsColdStorage, bool IsNew, bool IsChecked, ArtRef? Art);

/// <summary>The Mechs page. <see cref="Source"/> is a place in <see cref="Sources"/>; the lists hold the rows the filters show.</summary>
public sealed record MercsMechsSlice(
    string Search, IReadOnlyList<string> Sources, int Source, bool HasDlcInfo, bool OwnedDlcOnly, bool HeroesOnly,
    bool Light, bool Medium, bool Heavy, bool Assault, int Copies, int SelectedCount, bool? AllVisibleChecked,
    bool ShowColdStorageOnly, int HangarCount, int BayCount, int ColdCount, int HangarSelectedCount,
    IReadOnlyList<CatalogMechSlice> Catalog, IReadOnlyList<HangarMechSlice> Hangar)
{
    public static MercsMechsSlice Of(MechsViewModel vm) => new(
        vm.Search, [.. vm.Sources.Select(s => s.Label)], vm.Sources.TakeWhile(s => s != vm.Source).Count(), vm.HasDlcInfo, vm.OwnedDlcOnly,
        vm.HeroesOnly, vm.LightChecked, vm.MediumChecked, vm.HeavyChecked, vm.AssaultChecked, vm.Copies, vm.SelectedCount,
        vm.AllVisibleChecked, vm.ShowColdStorageOnly, vm.HangarCount, vm.BayCount, vm.ColdCount, vm.HangarSelectedCount,
        [.. vm.CatalogView.Select(m => new CatalogMechSlice(RowIds.Of(m), m.Code, m.Title, m.Subtitle, m.Initials, m.ClassLabel, m.DlcCode,
            m.DlcName, m.IsMod, m.IsHero, m.IsDlcOwned, m.OwnedCount, m.IsChecked, ArtRef.Of(m.Art)))],
        [.. vm.HangarView.Select(m => new HangarMechSlice(RowIds.Of(m), m.Code, m.Title, m.Subtitle, m.Initials, m.LocationLabel, m.Tons,
            m.IsColdStorage, m.IsNew, m.IsChecked, ArtRef.Of(m.Art)))]);
}

public sealed record StockSlice(
    string Id, string Asset, string Name, string? Tier, string TypeLabel, ItemKind Kind, string Health, bool IsDamaged, int Count, bool IsChecked);

public sealed record ItemPickSlice(string Id, string Name, string? Tier, string TypeLabel, bool IsChecked);

public sealed record MercsInventorySlice(
    string Search, ItemFilter Filter, int SetCount, int SelectedCount, int TotalCount, IReadOnlyList<StockSlice> Items,
    string CatalogSearch, ItemFilter CatalogFilter, int AddCount, bool AddAmmo, int AmmoCount, int CatalogSelectedCount,
    IReadOnlyList<ItemPickSlice> Catalog)
{
    public static MercsInventorySlice Of(InventoryViewModel vm) => new(
        vm.Search, vm.Filter, vm.SetCount, vm.SelectedCount, vm.TotalCount,
        [.. vm.ItemsView.Select(i => new StockSlice(RowIds.Of(i), i.Asset, i.Name, i.Tier, i.TypeLabel, i.Kind, i.Health, i.IsDamaged, i.Count, i.IsChecked))],
        vm.CatalogSearch, vm.CatalogFilter, vm.AddCount, vm.AddAmmo, vm.AmmoCount, vm.CatalogSelectedCount,
        [.. vm.CatalogView.Select(i => new ItemPickSlice(RowIds.Of(i), i.Name, i.Tier, i.TypeLabel, i.IsChecked))]);
}

public sealed record PilotSlice(string Id, string Name, string Initials, bool IsPlayer, string Health, bool IsHealthy);

public sealed record SkillSlice(string Name, bool HasCap, int Cap, int CapCeiling, int Experience);

public sealed record PilotDetailSlice(
    string Id, string FullName, string Callsign, string Bio, string? Portrait, string? Voice, int Salary, string CapHeader,
    IReadOnlyList<SkillSlice> Skills, IReadOnlyList<Choice> Traits, string? TraitToAdd, string? Persona,
    IReadOnlyList<string> Portraits, IReadOnlyList<string> Voices, IReadOnlyList<Choice> Personas, IReadOnlyList<Choice> TraitChoices)
{
    public static PilotDetailSlice Of(PilotViewModel vm) => new(
        RowIds.Of(vm), vm.FullName, vm.Callsign, vm.Bio, vm.Portrait, vm.Voice, vm.Salary, vm.CapHeader,
        [.. vm.Skills.Select(s => new SkillSlice(s.Name, s.HasCap, s.Cap, s.CapCeiling, s.Experience))],
        Choice.Of(vm.Traits), vm.TraitToAdd?.Asset, vm.Persona?.Asset, vm.Portraits, vm.Voices,
        [.. vm.Personas.Select(p => new Choice(p.Asset, p.DisplayName))], Choice.Of(vm.TraitChoices));
}

public sealed record HireSlice(HireStyle Style, string Label);

public sealed record MercsPilotsSlice(
    IReadOnlyList<PilotSlice> Pilots, PilotDetailSlice? Selected, IReadOnlyList<HireSlice> HireOptions, HireStyle HireAs)
{
    public static MercsPilotsSlice Of(PilotsViewModel vm) => new(
        [.. vm.Pilots.Select(p => new PilotSlice(RowIds.Of(p), p.Name, p.Initials, p.IsPlayer, p.Health, p.IsHealthy))],
        vm.Selected is { } selected ? PilotDetailSlice.Of(selected) : null,
        [.. vm.HireOptions.Select(o => new HireSlice(o.Style, o.Label))],
        (vm.HireAs ?? vm.HireOptions[0]).Style);
}

public sealed record FactionSlice(string Name, int Standing, int MinStanding, int MaxStanding, string Mood);

public sealed record FactionsSlice(IReadOnlyList<FactionSlice> Factions, string AllAlliedLabel)
{
    public static FactionsSlice Of(FactionsViewModel vm) => new(
        [.. vm.Factions.Select(f => new FactionSlice(f.Name, f.Standing, f.MinStanding, f.MaxStanding, f.Mood))], vm.AllAlliedLabel);
}

public sealed record WeaponSlotSlice(string Slot, string Location, HardpointClass Class, string ClassLabel, string Fitted, IReadOnlyList<bool> Groups);

public sealed record EquipmentSlotSlice(string Part, string Slot, string Fitted);

public sealed record ArmorSlice(string Label, bool HasRear, int Front, int Rear, int Max, bool IsOverMax);

/// <summary>The open Mech Lab. What a slot can take is long, so it isn't here: <c>mercs.lab.options</c> lists it.</summary>
public sealed record LabSlice(
    string Title, string Initials, ArtRef? Art, LoadoutTab Tab, bool HasStock, IReadOnlyList<WeaponSlotSlice> Weapons,
    IReadOnlyList<EquipmentSlotSlice> Equipment, IReadOnlyList<ArmorSlice> Armor, IReadOnlyList<Choice> Traits,
    IReadOnlyList<Choice> TraitChoices, string? TraitToAdd)
{
    public static LabSlice Of(LoadoutEditorViewModel vm) => new(
        vm.Title, vm.Initials, ArtRef.Of(vm.Art), vm.Tab, vm.HasStock,
        [.. vm.Weapons.Select(w => new WeaponSlotSlice(w.Slot, w.Location, w.Class, w.ClassLabel, w.Selected.Label, w.Groups))],
        [.. vm.Equipment.Select(e => new EquipmentSlotSlice(e.PartLabel, e.SlotLabel, e.Selected.Label))],
        [.. vm.Armor.Select(a => new ArmorSlice(a.Label, a.HasRear, a.Front, a.Rear, a.Max, a.IsOverMax))],
        Choice.Of(vm.Traits), Choice.Of(vm.TraitChoices), vm.TraitToAdd?.Asset);
}
