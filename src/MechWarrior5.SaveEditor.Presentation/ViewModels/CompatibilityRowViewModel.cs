using MechWarrior5.Mercs.SaveEditor.Core.Addons;
using MechWarrior5.SaveEditor.Presentation.Localization;

namespace MechWarrior5.SaveEditor.Presentation.ViewModels;

/// <summary>One line of the compatibility report, worded for display.</summary>
public sealed class CompatibilityRowViewModel(CompatibilityLine line)
{
    public CompatibilityLine Line => line;

    public string SeverityLabel => IsProblem
        ? Loc.Text("compat_problem", "NEEDS MOD")
        : Loc.Text("compat_modded", "MODDED");

    /// <summary>True for a line the save needs a mod for; the view colours it as a danger.</summary>
    public bool IsProblem => line.Severity == CompatibilitySeverity.Problem;

    /// <summary>The mod and version behind the line, or "Unknown mod".</summary>
    public string ModLabel => line.Mod is null
        ? Loc.Text("compat_unknown_mod", "Unknown mod:")
        : $"{line.Mod}{(line.Version is { } v ? " " + v : string.Empty)}:";
}
