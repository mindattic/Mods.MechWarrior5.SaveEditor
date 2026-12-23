using MechWarrior5.SaveEditor.App.Localization;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MechWarrior5.Clans.SaveEditor.Core.Catalog;
using MechWarrior5.Clans.SaveEditor.Core.Game;

namespace MechWarrior5.SaveEditor.App.Clans.ViewModels;

public sealed partial class MechRow : SelectableItem
{
    public MechRow(ClansMech mech)
    {
        Mech = mech;
        Chassis = ClansCatalog.ChassisOf(mech.Variant);
    }

    public ClansMech Mech { get; }

    public Chassis Chassis { get; }

    public string Title => string.IsNullOrEmpty(Mech.CustomName) ? Chassis.Name : $"{Mech.CustomName}";

    public string Variant => ClansCatalog.VariantCode(Mech.Variant);

    public string Subtitle => $"{Chassis.Name} {Variant}  -  {Chassis.WeightClass} {Chassis.Tons}T";

    public string Initials => Chassis.Code.Length > 3 ? Chassis.Code[..3] : Chassis.Code;

    public MechArtKey Art => new(null, Chassis.Name, SarnaLink.For(Chassis.SarnaTitle, Chassis.Name, Variant));

    public bool IsDamaged => Mech.IsDamaged;

    public string Gear => string.Join(", ", Mech.Equipment.Take(6).Select(ClansCatalog.ItemLabel))
        + (Mech.Equipment.Count > 6 ? $" +{Mech.Equipment.Count - 6}" : string.Empty);

    public void Refresh() => OnPropertyChanged(string.Empty);
}

public sealed partial class MechsViewModel : ObservableObject
{
    private readonly ClansDocument _doc;
    private readonly ClansMainViewModel _main;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    private string _filter = string.Empty;

    [ObservableProperty]
    private int _copies = 1;

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    private int _checkedCount;

    /// <summary>True while at least one row is ticked; the footer's batch actions are disabled otherwise.</summary>
    public bool HasSelection => CheckedCount > 0;

    public MechsViewModel(ClansDocument doc, ClansMainViewModel main, IDialogService dialogs)
    {
        _doc = doc;
        _main = main;
        _dialogs = dialogs;
        View = CollectionViewSource.GetDefaultView(Rows);
        View.Filter = o => o is MechRow row && Matches(row);
        Rebuild();
    }

    public ObservableCollection<MechRow> Rows { get; } = [];

    public ICollectionView View { get; }

    public string Summary => Loc.Text("clans_mechs_summary", "{0} MECHS  -  {1} DAMAGED", Rows.Count, Rows.Count(r => r.IsDamaged));

    /// <summary>After a language change: the summary is the only text this page words in code.</summary>
    public void Reword() => OnPropertyChanged(nameof(Summary));

    partial void OnFilterChanged(string value)
    {
        View.Refresh();
        // Batch actions act on ticked rows, so a row the filter hides is unticked: what you see is what changes.
        foreach (var row in Rows.Where(r => r.IsChecked && !Matches(r)))
        {
            row.IsChecked = false;
        }
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var row in View.Cast<MechRow>())
        {
            row.IsChecked = true;
        }
    }

    [RelayCommand]
    private void SelectNone()
    {
        foreach (var row in Rows)
        {
            row.IsChecked = false;
        }
    }

    [RelayCommand]
    private void SelectDamaged()
    {
        // Only rows the filter shows: a hidden row stays unticked, so Repair/Remove act on what's on screen.
        foreach (var row in Rows)
        {
            row.IsChecked = row.IsDamaged && Matches(row);
        }
    }

    [RelayCommand]
    private Task Repair() => Run(Loc.Text("clans_repaired", "Repaired"), picks => _doc.Inventory.RepairMechs(picks));

    [RelayCommand]
    private async Task Duplicate()
    {
        var copies = Math.Clamp(Copies, 1, 20);
        Copies = copies;
        await Run(Loc.Text("clans_duplicated", "Duplicated x{0}", copies), picks => _doc.Inventory.DuplicateMechs(picks, copies));
    }

    [RelayCommand]
    private async Task Remove()
    {
        var picks = Picked();
        // Mechs live in the company, not on the Inventory page, and a count reads better than "mech(s)".
        var question = picks.Count == 1
            ? Loc.Text("clans_remove_mech_one", "Remove 1 mech from your company? A mech that is deployed or in the mech bay's work queue is kept.")
            : Loc.Text("clans_remove_mechs_many", "Remove {0} mechs from your company? Mechs that are deployed or in the mech bay's work queue are kept.", picks.Count);
        if (picks.Count == 0
            || !await _dialogs.Confirm(Loc.Text("remove_mechs", "Remove mechs"), question, Loc.Text("remove", "Remove"), DialogTone.Error))
        {
            return;
        }

        await Run(Loc.Text("clans_removed", "Removed"), _ => _doc.Inventory.RemoveMechs(picks));
    }

    [RelayCommand]
    private async Task Rename()
    {
        var picks = Picked();
        if (picks.Count == 0)
        {
            await Nothing();
            return;
        }

        var name = NewName.Trim();
        _doc.Inventory.RenameMechs(picks, name);

        _main.MarkDirty();
        Rebuild();
        _main.ShowToast(name.Length == 0
            ? Loc.Text("clans_name_cleared", "Cleared the name of {0} mech(s).", picks.Count)
            : Loc.Text("clans_named", "Named {0} mech(s) \"{1}\".", picks.Count, name));
    }

    private async Task Run(string title, Func<IReadOnlyList<ClansMech>, BatchResult> action)
    {
        var picks = Picked();
        if (picks.Count == 0)
        {
            await Nothing();
            return;
        }

        var result = action(picks);
        if (result.Succeeded.Count > 0)
        {
            _main.MarkDirty();
        }

        Rebuild();
        if (result.Skipped.Count == 0)
        {
            _main.ShowToast(Loc.Text("clans_batch_done", "{0}: {1} mech(s). Save to keep the change.", title, result.Succeeded.Count));
            return;
        }

        var sections = new List<DialogSection>();
        if (result.Succeeded.Count > 0)
        {
            sections.Add(new DialogSection(Loc.Text("section_done", "DONE ({0})", result.Succeeded.Count), DialogTone.Success, result.Succeeded));
        }

        sections.Add(new DialogSection(Loc.Text("section_skipped", "SKIPPED ({0})", result.Skipped.Count), DialogTone.Warning,
            [.. result.Skipped.Select(s => $"{s.Item}: {s.Reason}")]));
        await _dialogs.Show(title, Loc.Text("clans_save_to_keep_changes", "Save to keep the changes."), result.Succeeded.Count > 0 ? DialogTone.Success : DialogTone.Warning, [.. sections]);
    }

    private Task Nothing() =>
        _dialogs.Show(Loc.Text("nothing_selected", "Nothing selected"), Loc.Text("clans_tick_mechs", "Tick the mechs to change (Shift+click ticks a range, Ctrl+A ticks everything shown)."));

    private List<ClansMech> Picked() => [.. Rows.Where(r => r.IsChecked).Select(r => r.Mech)];

    private bool Matches(MechRow row) =>
        Filter.Length == 0
        || row.Title.Contains(Filter, StringComparison.OrdinalIgnoreCase)
        || row.Subtitle.Contains(Filter, StringComparison.OrdinalIgnoreCase)
        || row.Gear.Contains(Filter, StringComparison.OrdinalIgnoreCase);

    private void Rebuild()
    {
        var keep = Rows.Where(r => r.IsChecked && r.Mech.InventoryId is not null).Select(r => r.Mech.InventoryId!.Value).ToHashSet();
        foreach (var row in Rows)
        {
            row.CheckedChanged -= OnRowChecked;
        }

        Rows.Clear();
        foreach (var mech in _doc.Inventory.Mechs
            .OrderByDescending(m => ClansCatalog.ChassisOf(m.Variant).Tons)
            .ThenBy(m => m.Variant, StringComparer.Ordinal))
        {
            var row = new MechRow(mech);
            // A mech without an id can't be told apart from another, so it isn't re-ticked; nor is a row the
            // filter now hides (a rename can move a ticked mech out of the filter): batch actions act only on what's seen.
            row.IsChecked = mech.InventoryId is { } id && keep.Contains(id) && Matches(row);
            row.CheckedChanged += OnRowChecked;
            Rows.Add(row);
        }

        OnRowChecked(null, EventArgs.Empty);
        OnPropertyChanged(nameof(Summary));
    }

    private void OnRowChecked(object? sender, EventArgs e) => CheckedCount = Rows.Count(r => r.IsChecked);
}

public sealed partial class StackRow : SelectableItem
{
    private readonly ClansDocument _doc;
    private readonly ClansMainViewModel _main;

    public StackRow(ClansDocument doc, ClansMainViewModel main, string type, string asset)
    {
        _doc = doc;
        _main = main;
        Type = type;
        Asset = asset;
    }

    public string Type { get; }

    public string Asset { get; }

    public string Label => ClansCatalog.ItemLabel(Asset);

    public int Quantity
    {
        get => _doc.Inventory.Total(Asset);
        set
        {
            var clamped = Math.Clamp(value, 0, InventoryEditor.MaxQuantity);
            if (clamped != Quantity)
            {
                _doc.Inventory.SetTotal(Type, Asset, clamped);
                _main.MarkDirty();
            }

            // Always notified, so a rejected entry (below 0, over the cap) is replaced by the real value on screen.
            OnPropertyChanged();
        }
    }
}

public sealed partial class InventoryViewModel : ObservableObject
{
    private readonly ClansDocument _doc;
    private readonly ClansMainViewModel _main;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    private string _filter = string.Empty;

    [ObservableProperty]
    private KnownItem? _itemToAdd;

    [ObservableProperty]
    private int _addCount = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    private int _checkedCount;

    /// <summary>True while at least one row is ticked; the footer's batch actions are disabled otherwise.</summary>
    public bool HasSelection => CheckedCount > 0;

    public InventoryViewModel(ClansDocument doc, ClansMainViewModel main, IDialogService dialogs)
    {
        _doc = doc;
        _main = main;
        _dialogs = dialogs;
        Catalog = [.. ItemList.For(doc.Inventory).Where(i => i.Type == "KelEquipmentItemDataAsset")];
        View = CollectionViewSource.GetDefaultView(Rows);
        View.Filter = o => o is StackRow row && (Filter.Length == 0 || row.Label.Contains(Filter, StringComparison.OrdinalIgnoreCase));
        Rebuild();
    }

    public ObservableCollection<StackRow> Rows { get; } = [];

    public ICollectionView View { get; }

    public IReadOnlyList<KnownItem> Catalog { get; }

    partial void OnFilterChanged(string value)
    {
        View.Refresh();
        // Batch actions act on ticked rows, so a row the filter hides is unticked: what you see is what changes.
        foreach (var row in Rows.Where(r => r.IsChecked && Filter.Length > 0 && !r.Label.Contains(Filter, StringComparison.OrdinalIgnoreCase)))
        {
            row.IsChecked = false;
        }
    }

    [RelayCommand]
    private async Task AddItem()
    {
        if (ItemToAdd is not { } item)
        {
            await _dialogs.Show(Loc.Text("clans_pick_item", "Pick an item"), Loc.Text("clans_pick_item_text", "Choose a weapon or piece of equipment to add."));
            return;
        }

        _doc.Inventory.AddStack(item.Type, item.Asset, Math.Clamp(AddCount, 1, 10_000));
        _main.MarkDirty();
        Rebuild();
        _main.ShowToast(Loc.Text("clans_added_item", "Added {0} x {1}. Save to keep it.", Math.Clamp(AddCount, 1, 10_000), item.Label));
    }

    [RelayCommand]
    private async Task AddToTicked(string? amount)
    {
        if (!int.TryParse(amount, out var delta))
        {
            return;
        }

        var picks = Rows.Where(r => r.IsChecked).ToList();
        if (picks.Count == 0)
        {
            await _dialogs.Show(Loc.Text("nothing_selected", "Nothing selected"), Loc.Text("clans_tick_items", "Tick the items to change (Shift+click ticks a range, Ctrl+A ticks everything shown)."));
            return;
        }

        foreach (var row in picks)
        {
            row.Quantity = (int)Math.Min(InventoryEditor.MaxQuantity, (long)row.Quantity + delta);
        }

        _main.ShowToast(Loc.Text("clans_added_to_items", "Added {0} to {1} item(s). Save to keep it.", delta, picks.Count));
    }

    [RelayCommand]
    private async Task RemoveTicked()
    {
        var picks = Rows.Where(r => r.IsChecked).Select(r => r.Asset).ToHashSet(StringComparer.Ordinal);
        if (picks.Count == 0
            || !await _dialogs.Confirm(Loc.Text("remove_items", "Remove items"), Loc.Text("clans_remove_items_text", "Remove {0} item type(s) from the inventory? Installed gear on mechs is not affected.", picks.Count), Loc.Text("remove", "Remove"), DialogTone.Error))
        {
            return;
        }

        var result = _doc.Inventory.RemoveStacks(_doc.Inventory.Stacks.Where(s => picks.Contains(s.AssetName)));
        _main.MarkDirty();
        Rebuild();
        _main.ShowToast(Loc.Text("clans_removed_stacks", "Removed {0} stack(s). Save to keep it.", result.Succeeded.Count));
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var row in View.Cast<StackRow>())
        {
            row.IsChecked = true;
        }
    }

    [RelayCommand]
    private void SelectNone()
    {
        foreach (var row in Rows)
        {
            row.IsChecked = false;
        }
    }

    private void Rebuild()
    {
        // Keep the ticks across a rebuild (e.g. after Add), like the Mechs page.
        var keep = Rows.Where(r => r.IsChecked).Select(r => r.Asset).ToHashSet(StringComparer.Ordinal);
        foreach (var row in Rows)
        {
            row.CheckedChanged -= OnRowChecked;
        }

        Rows.Clear();
        foreach (var asset in _doc.Inventory.Stacks
            .Where(s => s.Category == StackCategory.Equipment)
            .Select(s => (s.AssetType, s.AssetName))
            .Distinct()
            .OrderBy(s => ClansCatalog.ItemLabel(s.AssetName), StringComparer.CurrentCulture))
        {
            var row = new StackRow(_doc, _main, asset.AssetType, asset.AssetName);
            row.IsChecked = keep.Contains(asset.AssetName) && (Filter.Length == 0 || row.Label.Contains(Filter, StringComparison.OrdinalIgnoreCase));
            row.CheckedChanged += OnRowChecked;
            Rows.Add(row);
        }

        OnRowChecked(null, EventArgs.Empty);
    }

    private void OnRowChecked(object? sender, EventArgs e) => CheckedCount = Rows.Count(r => r.IsChecked);
}
