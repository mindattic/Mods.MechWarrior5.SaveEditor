using MechWarrior5.SaveEditor.Presentation.ViewModels;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

// The Mech Lab, open while the <c>mercs.lab</c> slice holds a value.
public sealed partial class EditorMethods
{
    /// <summary>What a hardpoint can take; <c>setWeapon</c> takes a place in this list.</summary>
    public Task<OptionsResult> MercsLabWeaponOptionsAsync(IndexParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index) => MercsLabWeaponOptions(EditorHost.Whole(index)),
    };

    private Task<OptionsResult> MercsLabWeaponOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Weapons, index).Options));

    public Task<OptionsResult> MercsLabEquipmentOptionsAsync(IndexParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index) => MercsLabEquipmentOptions(EditorHost.Whole(index)),
    };

    private Task<OptionsResult> MercsLabEquipmentOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Equipment, index).Options));

    public Task<Done> MercsLabSetWeaponAsync(SetSlotParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Option: var option) => MercsLabSetWeapon(EditorHost.Whole(index), EditorHost.Whole(option)),
    };

    private Task<Done> MercsLabSetWeapon(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Weapons, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    /// <summary>Puts a hardpoint in or out of a weapon group, counted from 0.</summary>
    public Task<Done> MercsLabSetGroupAsync(MercsLabSetGroupParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Group: var group, On: var on) => MercsLabSetGroup(EditorHost.Whole(index), EditorHost.Whole(group), on),
    };

    private Task<Done> MercsLabSetGroup(int index, int group, bool on) => editor.EditLab(vm =>
    {
        var groups = RowIds.At(vm.Weapons, index).Groups;
        _ = RowIds.At(groups, group);
        groups[group] = on;
    });

    public Task<Done> MercsLabSetEquipmentAsync(SetSlotParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Option: var option) => MercsLabSetEquipment(EditorHost.Whole(index), EditorHost.Whole(option)),
    };

    private Task<Done> MercsLabSetEquipment(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Equipment, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    public Task<Done> MercsLabSetArmorAsync(MercsLabSetArmorParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Index: var index, Front: var front, Rear: var rear) =>
            MercsLabSetArmor(EditorHost.Whole(index), EditorHost.Whole(front), EditorHost.Whole(rear)),
    };

    private Task<Done> MercsLabSetArmor(int index, int? front, int? rear) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Armor, index);

        if (front is { } newFront)
        {
            row.Front = newFront;
        }

        if (rear is { } newRear)
        {
            row.Rear = newRear;
        }
    });

    public Task<Done> MercsLabSetTraitToAddAsync(AssetParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset) => editor.EditLab(vm => vm.TraitToAdd = RowIds.Pick(vm.TraitChoices, t => t.Asset == asset)),
    };

    public Task<Done> MercsLabRemoveTraitAsync(AssetParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset) => editor.EditLab(vm =>
            EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset))),
    };

    public Task<Done> MercsLabShowTabAsync(MercsLabShowTabParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Tab: var tab) => editor.EditLab(vm => EditorHost.Run(vm.ShowTabCommand, tab.As<LoadoutTab>())),
    };

    public Task<Done> MercsLabAddTraitAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.AddTraitCommand));

    public Task<Done> MercsLabMaxArmorAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.MaxArmorCommand));

    public Task<Done> MercsLabResetToStockAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.ResetToStockCommand));

    public Task<Done> MercsLabExportAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.ExportCommand));

    public Task<Done> MercsLabImportAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.ImportCommand));

    public Task<Done> MercsLabApplyAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.ApplyCommand));

    public Task<Done> MercsLabCancelAsync(NoParams parameters, CancellationToken cancellationToken) =>
        editor.EditLab(vm => EditorHost.Run(vm.CancelCommand));

    private static OptionsResult Labels(IReadOnlyList<ItemOption> options) => new([.. options.Select(o => o.Label)]);
}
