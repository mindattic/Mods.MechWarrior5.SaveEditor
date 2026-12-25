using System.Globalization;
using MechWarrior5.Clans.SaveEditor.Core.Game;
using MechWarrior5.SaveEditor.Presentation.Clans;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>The Clans editor's slices, <c>clans.*</c>.</summary>
public static class ClansSlices
{
    public static void Publish(IElectronState state, ClansMainViewModel main)
    {
        state.Set(Mw5SaveEditorStatePaths.ClansStart, main.CurrentView is StartViewModel start ? Of(start) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansResources, main.CurrentView is ResourcesViewModel resources ? Of(resources) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansMechs, main.CurrentView is MechsViewModel mechs ? Of(mechs) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansPilots, main.CurrentView is PilotsViewModel pilots ? Of(pilots) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansInventory, main.CurrentView is InventoryViewModel inventory ? Of(inventory) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansProgress, main.CurrentView is ProgressViewModel progress ? Of(progress) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansSettings, main.CurrentView is SettingsViewModel settings ? Of(settings) : null);
        state.Set(Mw5SaveEditorStatePaths.ClansMain, new ClansMainSlice(
            main.Page.As<ClansPage>(), main.HasDocument, main.FileName, main.SaveTitle, main.WindowTitle, main.SaveName, main.SaveLabel,
            main.IsOriginal, main.IsDirty, main.Toast, main.KerenskiesText));
    }

    private static ClansStartSlice Of(StartViewModel vm) => new(vm.Folder, [.. vm.Saves.Select(s => new ClansSaveSlice(
        s.Path, s.ProfileKey, s.SaveId, s.Name, s.Campaign, s.SavedUtc.ToString("O", CultureInfo.InvariantCulture), s.Kerenskies,
        s.IsAutoSave, s.SaveType, s.IsMissionSave))]);

    private static ResourcesSlice Of(ResourcesViewModel vm) =>
        new(Rows(vm.Currencies), Rows(vm.Salvage), Rows(vm.CrewRows), Rows(vm.MechXp), vm.HonorLevel);

    private static IReadOnlyList<AmountSlice> Rows(IEnumerable<AmountRow> rows) =>
        [.. rows.Select(r => new AmountSlice(r.Asset, r.Label, r.Hint, r.Amount))];

    private static ClansMechsSlice Of(MechsViewModel vm) => new(
        vm.Filter, vm.Copies, vm.NewName, vm.CheckedCount, vm.Summary,
        [.. vm.View.Select(m => new ClansMechSlice(
            RowIds.Of(m), m.Title, m.Variant, m.Subtitle, m.Initials, m.Gear, m.IsDamaged, m.IsChecked, SharedSlices.Art(m.Art)))]);

    private static ClansPilotsSlice Of(PilotsViewModel vm) => new(
        [.. vm.Pilots.Select(p => new ClansPilotSlice(
            RowIds.Of(p), p.Name, p.Experience, [.. p.Skills.Select(s => new ClansSkillSlice(s.Asset, s.Label, s.Rank))],
            p.CanAddSkills, [.. p.SkillChoices.Select(s => new Choice(s.Asset, s.Label, null))], p.SkillToAdd?.Asset))],
        ClansPilot.MaxRank);

    private static ClansInventorySlice Of(InventoryViewModel vm) => new(
        vm.Filter, vm.CheckedCount, [.. vm.View.Select(r => new StackSlice(RowIds.Of(r), r.Label, r.Asset, r.Quantity, r.IsChecked))],
        [.. vm.Catalog.Select(i => new Choice(i.Asset, i.Label, null))], vm.ItemToAdd?.Asset, vm.AddCount);

    private static ProgressSlice Of(ProgressViewModel vm) =>
        new(vm.HonorLevel, vm.HonorExperience, vm.Cycles, vm.Technicians, vm.Queue, vm.Completed);

    private static ClansSettingsSlice Of(SettingsViewModel vm) =>
        new(
        [.. vm.Compatibility.Select(c => new ClansCompatibilitySlice(c.Problem, c.Asset, c.Mod, c.Version, c.Url, c.Reason))],
        vm.CompatibilitySummary, vm.Mods, vm.ArtStatus, vm.SaveFolder, vm.FolderExists);
}
