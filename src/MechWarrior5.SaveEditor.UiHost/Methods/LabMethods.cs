using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>The Mech Lab, open while the <c>mercs.lab</c> slice holds a value.</summary>
public sealed class LabMethods(EditorHost editor)
{
    /// <summary>What a hardpoint can take; <c>setWeapon</c> takes a place in this list.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsLabWeaponOptions)]
    public Task<OptionsResult> WeaponOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Weapons, index).Options));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabEquipmentOptions)]
    public Task<OptionsResult> EquipmentOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Equipment, index).Options));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabSetWeapon)]
    public Task SetWeapon(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Weapons, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    /// <summary>Puts a hardpoint in or out of a weapon group, counted from 0.</summary>
    [HostMethod(Mw5SaveEditorMethodNames.MercsLabSetGroup)]
    public Task SetGroup(int index, int group, bool on) => editor.EditLab(vm =>
    {
        var groups = RowIds.At(vm.Weapons, index).Groups;
        _ = RowIds.At(groups, group);
        groups[group] = on;
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabSetEquipment)]
    public Task SetEquipment(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Equipment, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabSetArmor)]
    public Task SetArmor(int index, int? front = null, int? rear = null) => editor.EditLab(vm =>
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

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabSetTraitToAdd)]
    public Task SetTraitToAdd(string asset) => editor.EditLab(vm => vm.TraitToAdd = RowIds.Pick(vm.TraitChoices, t => t.Asset == asset));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabRemoveTrait)]
    public Task RemoveTrait(string asset) => editor.EditLab(vm =>
        EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset)));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabShowTab)]
    public Task ShowTab(LoadoutTab tab) => editor.EditLab(vm => EditorHost.Run(vm.ShowTabCommand, tab));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabAddTrait)]
    public Task AddTrait() => editor.EditLab(vm => EditorHost.Run(vm.AddTraitCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabMaxArmor)]
    public Task MaxArmor() => editor.EditLab(vm => EditorHost.Run(vm.MaxArmorCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabResetToStock)]
    public Task ResetToStock() => editor.EditLab(vm => EditorHost.Run(vm.ResetToStockCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabExport)]
    public Task Export() => editor.EditLab(vm => EditorHost.Run(vm.ExportCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabImport)]
    public Task Import() => editor.EditLab(vm => EditorHost.Run(vm.ImportCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabApply)]
    public Task Apply() => editor.EditLab(vm => EditorHost.Run(vm.ApplyCommand));

    [HostMethod(Mw5SaveEditorMethodNames.MercsLabCancel)]
    public Task Cancel() => editor.EditLab(vm => EditorHost.Run(vm.CancelCommand));

    private static OptionsResult Labels(IReadOnlyList<ItemOption> options) => new([.. options.Select(o => o.Label)]);
}
