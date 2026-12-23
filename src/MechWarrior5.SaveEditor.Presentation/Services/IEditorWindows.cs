using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.Presentation.Services;

/// <summary>Opens the editor's secondary windows; keeps view models free of window types.</summary>
public interface IEditorWindows
{
    /// <summary>Opens the Mech Lab and completes when it closes: true when the loadout was applied.</summary>
    Task<bool> EditLoadout(LoadoutEditorViewModel editor);
}
