using MechWarrior5.Mercs.SaveEditor.Core.Catalog;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>Maps what the slices of both games share to the contract's records.</summary>
public static class SharedSlices
{
    public static ArtRef? Art(MechArtKey? key) => key is null ? null : new(key.Asset, key.Chassis, key.Page?.AbsoluteUri);

    public static IReadOnlyList<Choice> Choices(IEnumerable<TraitDefinition> traits) =>
        [.. traits.Select(t => new Choice(t.Asset, t.PickerLabel, t.Description))];

    public static IReadOnlyList<Choice> Choices(IEnumerable<TraitRow> traits) =>
        [.. traits.Select(t => new Choice(t.Asset, t.Label, t.Description))];

    /// <summary>The contract's enum value of the same name; throws when the contract lacks it.</summary>
    public static T As<T>(this Enum value)
        where T : struct, Enum => Enum.Parse<T>(value.ToString());
}
