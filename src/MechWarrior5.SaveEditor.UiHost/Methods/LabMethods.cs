using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

public sealed record OptionsResult(IReadOnlyList<string> Labels);

/// <summary>The Mech Lab, open while the <c>mercs.lab</c> slice holds a value.</summary>
public sealed class LabMethods(EditorHost editor)
{
    /// <summary>What a hardpoint can take; <c>setWeapon</c> takes a place in this list.</summary>
    [HostMethod("mercs.lab.weaponOptions")]
    public Task<OptionsResult> WeaponOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Weapons, index).Options));

    [HostMethod("mercs.lab.equipmentOptions")]
    public Task<OptionsResult> EquipmentOptions(int index) => editor.ReadLab(vm => Labels(RowIds.At(vm.Equipment, index).Options));

    [HostMethod("mercs.lab.setWeapon")]
    public Task SetWeapon(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Weapons, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    /// <summary>Puts a hardpoint in or out of a weapon group, counted from 0.</summary>
    [HostMethod("mercs.lab.setGroup")]
    public Task SetGroup(int index, int group, bool on) => editor.EditLab(vm =>
    {
        var groups = RowIds.At(vm.Weapons, index).Groups;
        _ = RowIds.At(groups, group);
        groups[group] = on;
    });

    [HostMethod("mercs.lab.setEquipment")]
    public Task SetEquipment(int index, int option) => editor.EditLab(vm =>
    {
        var row = RowIds.At(vm.Equipment, index);
        row.Selected = RowIds.At(row.Options, option);
    });

    [HostMethod("mercs.lab.setArmor")]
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

    [HostMethod("mercs.lab.setTraitToAdd")]
    public Task SetTraitToAdd(string asset) => editor.EditLab(vm => vm.TraitToAdd = RowIds.Pick(vm.TraitChoices, t => t.Asset == asset));

    [HostMethod("mercs.lab.removeTrait")]
    public Task RemoveTrait(string asset) => editor.EditLab(vm =>
        EditorHost.Run(vm.RemoveTraitCommand, RowIds.Pick(vm.Traits, t => t.Asset == asset)));

    [HostMethod("mercs.lab.showTab")]
    public Task ShowTab(LoadoutTab tab) => editor.EditLab(vm => EditorHost.Run(vm.ShowTabCommand, tab));

    [HostMethod("mercs.lab.addTrait")]
    public Task AddTrait() => editor.EditLab(vm => EditorHost.Run(vm.AddTraitCommand));

    [HostMethod("mercs.lab.maxArmor")]
    public Task MaxArmor() => editor.EditLab(vm => EditorHost.Run(vm.MaxArmorCommand));

    [HostMethod("mercs.lab.resetToStock")]
    public Task ResetToStock() => editor.EditLab(vm => EditorHost.Run(vm.ResetToStockCommand));

    [HostMethod("mercs.lab.export")]
    public Task Export() => editor.EditLab(vm => EditorHost.Run(vm.ExportCommand));

    [HostMethod("mercs.lab.import")]
    public Task Import() => editor.EditLab(vm => EditorHost.Run(vm.ImportCommand));

    [HostMethod("mercs.lab.apply")]
    public Task Apply() => editor.EditLab(vm => EditorHost.Run(vm.ApplyCommand));

    [HostMethod("mercs.lab.cancel")]
    public Task Cancel() => editor.EditLab(vm => EditorHost.Run(vm.CancelCommand));

    private static OptionsResult Labels(IReadOnlyList<ItemOption> options) => new([.. options.Select(o => o.Label)]);
}
