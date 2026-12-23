using System.Windows;
using MechWarrior5.SaveEditor.App.Views;

namespace MechWarrior5.SaveEditor.App.Services;

/// <summary>Opens the secondary windows as WPF modal dialogs.</summary>
public sealed class EditorWindows : IEditorWindows
{
    public Task<bool> EditLoadout(LoadoutEditorViewModel editor)
    {
        var window = new LoadoutEditorWindow(editor) { Owner = Application.Current?.MainWindow };
        return Task.FromResult(window.ShowDialog() == true);
    }
}
