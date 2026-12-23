using MechWarrior5.Mercs.SaveEditor.Core.Catalog;
using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost.Slices;

/// <summary>The window: which game is on screen, its palette, and the language (<c>loc.get</c> has the strings).</summary>
public sealed record ShellSlice(Game Game, Game Theme, string Language);

/// <summary>What <c>art.get</c> takes to find a 'Mech's picture, and its Sarna.net page.</summary>
public sealed record ArtRef(string? Asset, string Chassis, string? Sarna)
{
    public static ArtRef? Of(MechArtKey? key) => key is null ? null : new(key.Asset, key.Chassis, key.Page?.AbsoluteUri);
}

/// <summary>An entry of a pick list, chosen by its key.</summary>
public sealed record Choice(string Key, string Label, string? Description = null)
{
    public static IReadOnlyList<Choice> Of(IEnumerable<TraitDefinition> traits) =>
        [.. traits.Select(t => new Choice(t.Asset, t.PickerLabel, t.Description))];

    public static IReadOnlyList<Choice> Of(IEnumerable<TraitRow> traits) =>
        [.. traits.Select(t => new Choice(t.Asset, t.Label, t.Description))];
}
