using System.Globalization;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>The Mercenaries editor's slices, <c>mercs.*</c>.</summary>
public static class MercsSlices
{
    public static void Publish(IElectronState state, MainViewModel main)
    {
        // The pages first: a client that sees mercs.main name a page already has that page.
        state.Set(Mw5SaveEditorStatePaths.MercsStart, main.CurrentView is StartViewModel start ? Of(start) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsCompany, main.CurrentView is CompanyViewModel company ? Of(company) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsMechs, main.CurrentView is MechsViewModel mechs ? Of(mechs) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsInventory, main.CurrentView is InventoryViewModel inventory ? Of(inventory) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsPilots, main.CurrentView is PilotsViewModel pilots ? Of(pilots) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsFactions, main.CurrentView is FactionsViewModel factions ? Of(factions) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsSettings, main.CurrentView is SettingsViewModel settings ? Of(settings) : null);
        state.Set(Mw5SaveEditorStatePaths.MercsMain, new MercsMainSlice(
            main.Page.As<MercsPage>(), main.HasDocument, main.FileName, main.SaveTitle, main.WindowTitle, main.SaveName, main.SaveLabel,
            main.IsOriginal, main.IsDirty, main.Toast, main.DlcSummary, main.GameDataSummary,
            main.Company is { } open ? new CompanySummarySlice(open.CompanyName, open.CBillsText, open.CampaignDate, open.GameVersion) : null));
    }

    private static MercsStartSlice Of(StartViewModel vm) => new(
        [.. vm.Campaigns.Select(c => new CampaignSlice(c.Folder, c.Name, c.CompanyGameDate, [.. c.Saves.Select(s => new MercsSaveSlice(
            s.Path, s.Name, s.GameDate, s.StarSystem, s.Reputation, s.LastWrite.ToString("O", CultureInfo.InvariantCulture),
            s.IsAutosave, s.DlcCount, s.IsEditorSave))]))],
        vm.SelectedCampaign?.Folder, vm.SaveRoot);

    private static MercsSettingsSlice Of(SettingsViewModel vm) => new(
        [.. vm.Addons.Select(a => new AddonSlice(a.Name, a.File, a.Requires, a.Source, a.Status, a.IsActive, a.IsProblem, a.CanToggle, a.IsOn))],
        vm.AddonsOff, vm.LimitLines, vm.Collisions,
        [.. vm.Compatibility.Select(c => new CompatibilitySlice(
            c.SeverityLabel, c.IsProblem, c.ModLabel, c.Line.Category, c.Line.Subject, c.Line.Value, c.Line.Reason, c.Line.Url))],
        vm.CompatibilitySummary, vm.GameFolder, vm.MainViewSummary, vm.Version, vm.SettingsFile);

    private static CompanySlice Of(CompanyViewModel vm) => new(
        vm.CompanyName, vm.CBills, vm.CBillsText, vm.Reputation, vm.CampaignDate, vm.DateText, vm.GameVersion,
        vm.MechBayCount, vm.ColdStorageCount, vm.PilotCount, vm.ItemCount,
        [.. vm.Dlcs.Select(d => new DlcSlice(d.Code, d.Name, d.Owned))], vm.DlcNote,
        vm.HasMechTraits, SharedSlices.Choices(vm.UnlockedTraits), SharedSlices.Choices(vm.TraitChoices), vm.UnlockToAdd?.Asset,
        vm.HasCantinas, vm.CantinasUnlocked, vm.HasCareers, vm.CareersNeedStart,
        [.. vm.Careers.Select(c => new CareerSlice(c.Name, c.Source, c.Points, c.MaxPoints, c.LevelText, c.CanEdit))],
        vm.HasArenaFame, vm.ArenaFame, vm.ArenaFameText);

    private static MercsMechsSlice Of(MechsViewModel vm) => new(
        vm.Search, [.. vm.Sources.Select(s => s.Label)], vm.Sources.TakeWhile(s => s != vm.Source).Count(), vm.HasDlcInfo, vm.OwnedDlcOnly,
        vm.HeroesOnly, vm.LightChecked, vm.MediumChecked, vm.HeavyChecked, vm.AssaultChecked, vm.Copies, vm.SelectedCount,
        vm.AllVisibleChecked, vm.ShowColdStorageOnly, vm.HangarCount, vm.BayCount, vm.ColdCount, vm.HangarSelectedCount,
        [.. vm.CatalogView.Select(m => new CatalogMechSlice(RowIds.Of(m), m.Code, m.Title, m.Subtitle, m.Initials, m.Variant.Tons, m.ClassLabel, m.DlcCode,
            m.DlcName, m.IsMod, m.IsHero, m.IsDlcOwned, m.OwnedCount, m.IsChecked, SharedSlices.Art(m.Art)))],
        [.. vm.HangarView.Select(m => new HangarMechSlice(RowIds.Of(m), m.Code, m.Title, m.Subtitle, m.Initials, m.LocationLabel, m.Tons,
            m.IsColdStorage, m.IsNew, m.IsChecked, SharedSlices.Art(m.Art)))]);

    private static MercsInventorySlice Of(InventoryViewModel vm) => new(
        vm.Search, vm.Filter.As<ItemFilterName>(), vm.SetCount, vm.SelectedCount, vm.TotalCount,
        [.. vm.ItemsView.Select(i => new StockSlice(RowIds.Of(i), i.Asset, i.Name, i.Tier, i.TypeLabel,
            i.Kind.As<ItemKindName>(), i.Health, i.IsDamaged, i.Count, i.IsChecked))],
        vm.CatalogSearch, vm.CatalogFilter.As<ItemFilterName>(), vm.AddCount, vm.AddAmmo, vm.AmmoCount, vm.CatalogSelectedCount,
        [.. vm.CatalogView.Select(i => new ItemPickSlice(RowIds.Of(i), i.Name, i.Tier, i.TypeLabel, i.IsChecked))]);

    private static PilotDetailSlice Of(PilotViewModel vm) => new(
        RowIds.Of(vm), vm.FullName, vm.Callsign, vm.Bio, vm.Portrait, vm.Voice, vm.Salary, vm.CapHeader,
        [.. vm.Skills.Select(s => new SkillSlice(s.Name, s.HasCap, s.Cap, s.CapCeiling, s.Experience))],
        SharedSlices.Choices(vm.Traits), vm.TraitToAdd?.Asset, vm.Persona?.Asset, vm.Portraits, vm.Voices,
        [.. vm.Personas.Select(p => new Choice(p.Asset, p.DisplayName, null))], SharedSlices.Choices(vm.TraitChoices));

    private static MercsPilotsSlice Of(PilotsViewModel vm) => new(
        [.. vm.Pilots.Select(p => new PilotSlice(RowIds.Of(p), p.Name, p.Initials, p.IsPlayer, p.Health, p.IsHealthy, p.IsChecked))],
        vm.Selected is { } selected ? Of(selected) : null,
        [.. vm.HireOptions.Select(o => new HireSlice(o.Style.As<HireStyleName>(), o.Label))],
        (vm.HireAs ?? vm.HireOptions[0]).Style.As<HireStyleName>());

    private static FactionsSlice Of(FactionsViewModel vm) => new(
        [.. vm.Factions.Select(f => new FactionSlice(f.Name, f.Standing, f.MinStanding, f.MaxStanding, f.Mood))], vm.AllAlliedLabel);

    public static LabSlice Of(LoadoutEditorViewModel vm) => new(
        vm.Title, vm.Initials, SharedSlices.Art(vm.Art), vm.Tab.As<LabTab>(), vm.HasStock,
        [.. vm.Weapons.Select(w => new WeaponSlotSlice(RowIds.Of(w), w.Slot, w.Location, w.Class.As<HardpointName>(), w.ClassLabel, w.Selected.Label,
            OptionOf(w.Options, w.Selected), w.Groups))],
        [.. vm.Equipment.Select(e => new EquipmentSlotSlice(RowIds.Of(e), e.PartLabel, e.SlotLabel, e.Selected.Label, OptionOf(e.Options, e.Selected)))],
        [.. vm.Armor.Select(a => new ArmorSlice(RowIds.Of(a), a.Label, a.HasRear, a.Front, a.Rear, a.Max, a.IsOverMax))],
        SharedSlices.Choices(vm.Traits), SharedSlices.Choices(vm.TraitChoices), vm.TraitToAdd?.Asset);

    private static int OptionOf(IReadOnlyList<ItemOption> options, ItemOption fitted) => options.TakeWhile(o => o != fitted).Count();
}
