using MechWarrior5.Clans.SaveEditor.Core.Catalog;
using MechWarrior5.Clans.SaveEditor.Core.Game;
using MechWarrior5.Clans.SaveEditor.Core.Saves;
using MechWarrior5.SaveEditor.Presentation.Clans;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>The Clans editor's slices, <c>clans.*</c>.</summary>
public static class ClansSlices
{
    public static void Publish(IElectronState state, ClansMainViewModel main)
    {
        state.Set("clans.start", main.CurrentView is StartViewModel start ? ClansStartSlice.Of(start) : null);
        state.Set("clans.resources", main.CurrentView is ResourcesViewModel resources ? ResourcesSlice.Of(resources) : null);
        state.Set("clans.mechs", main.CurrentView is MechsViewModel mechs ? ClansMechsSlice.Of(mechs) : null);
        state.Set("clans.pilots", main.CurrentView is PilotsViewModel pilots ? ClansPilotsSlice.Of(pilots) : null);
        state.Set("clans.inventory", main.CurrentView is InventoryViewModel inventory ? ClansInventorySlice.Of(inventory) : null);
        state.Set("clans.progress", main.CurrentView is ProgressViewModel progress ? ProgressSlice.Of(progress) : null);
        state.Set("clans.settings", main.CurrentView is SettingsViewModel settings ? ClansSettingsSlice.Of(settings) : null);
        state.Set("clans.main", new ClansMainSlice(
            main.Page, main.HasDocument, main.FileName, main.SaveTitle, main.WindowTitle, main.SaveName, main.SaveLabel,
            main.IsOriginal, main.IsDirty, main.Toast, main.KerenskiesText));
    }
}

public sealed record ClansMainSlice(
    Page Page, bool HasDocument, string? FileName, string? SaveTitle, string WindowTitle, string SaveName, string SaveLabel,
    bool IsOriginal, bool IsDirty, string Toast, string KerenskiesText);

public sealed record ClansStartSlice(string Folder, IReadOnlyList<SaveEntry> Saves)
{
    public static ClansStartSlice Of(StartViewModel vm) => new(vm.Folder, [.. vm.Saves]);
}

public sealed record AmountSlice(string Asset, string Label, string? Hint, int Amount);

public sealed record ResourcesSlice(
    IReadOnlyList<AmountSlice> Currencies, IReadOnlyList<AmountSlice> Salvage, IReadOnlyList<AmountSlice> Crew,
    IReadOnlyList<AmountSlice> MechXp, int? HonorLevel)
{
    public static ResourcesSlice Of(ResourcesViewModel vm) =>
        new(Rows(vm.Currencies), Rows(vm.Salvage), Rows(vm.CrewRows), Rows(vm.MechXp), vm.HonorLevel);

    private static IReadOnlyList<AmountSlice> Rows(IEnumerable<AmountRow> rows) =>
        [.. rows.Select(r => new AmountSlice(r.Asset, r.Label, r.Hint, r.Amount))];
}

public sealed record ClansMechSlice(
    string Id, string Title, string Variant, string Subtitle, string Initials, string Gear, bool IsDamaged, bool IsChecked, ArtRef? Art);

public sealed record ClansMechsSlice(string Filter, int Copies, string NewName, int CheckedCount, string Summary, IReadOnlyList<ClansMechSlice> Rows)
{
    public static ClansMechsSlice Of(MechsViewModel vm) => new(
        vm.Filter, vm.Copies, vm.NewName, vm.CheckedCount, vm.Summary,
        [.. vm.View.Select(m => new ClansMechSlice(
            RowIds.Of(m), m.Title, m.Variant, m.Subtitle, m.Initials, m.Gear, m.IsDamaged, m.IsChecked, ArtRef.Of(m.Art)))]);
}

public sealed record ClansSkillSlice(string Asset, string Label, int Rank);

public sealed record ClansPilotSlice(
    string Id, string Name, int Experience, IReadOnlyList<ClansSkillSlice> Skills, bool CanAddSkills, IReadOnlyList<Choice> SkillChoices, string? SkillToAdd);

public sealed record ClansPilotsSlice(IReadOnlyList<ClansPilotSlice> Pilots, int MaxRank)
{
    public static ClansPilotsSlice Of(PilotsViewModel vm) => new(
        [.. vm.Pilots.Select(p => new ClansPilotSlice(
            RowIds.Of(p), p.Name, p.Experience, [.. p.Skills.Select(s => new ClansSkillSlice(s.Asset, s.Label, s.Rank))],
            p.CanAddSkills, [.. p.SkillChoices.Select(s => new Choice(s.Asset, s.Label))], p.SkillToAdd?.Asset))],
        ClansPilot.MaxRank);
}

public sealed record StackSlice(string Id, string Label, int Quantity, bool IsChecked);

public sealed record ClansInventorySlice(
    string Filter, int CheckedCount, IReadOnlyList<StackSlice> Rows, IReadOnlyList<Choice> Catalog, string? ItemToAdd, int AddCount)
{
    public static ClansInventorySlice Of(InventoryViewModel vm) => new(
        vm.Filter, vm.CheckedCount, [.. vm.View.Select(r => new StackSlice(RowIds.Of(r), r.Label, r.Quantity, r.IsChecked))],
        [.. vm.Catalog.Select(i => new Choice(i.Asset, i.Label))], vm.ItemToAdd?.Asset, vm.AddCount);
}

public sealed record ProgressSlice(
    int? HonorLevel, int? HonorExperience, int? Cycles, int? Technicians, IReadOnlyList<string> Queue, IReadOnlyList<string> Completed)
{
    public static ProgressSlice Of(ProgressViewModel vm) =>
        new(vm.HonorLevel, vm.HonorExperience, vm.Cycles, vm.Technicians, vm.Queue, vm.Completed);
}

public sealed record ClansSettingsSlice(
    IReadOnlyList<ClansCompatibilityLine> Compatibility, string CompatibilitySummary, IReadOnlyList<string> Mods, string ArtStatus,
    string SaveFolder, bool FolderExists)
{
    public static ClansSettingsSlice Of(SettingsViewModel vm) =>
        new(vm.Compatibility, vm.CompatibilitySummary, vm.Mods, vm.ArtStatus, vm.SaveFolder, vm.FolderExists);
}
