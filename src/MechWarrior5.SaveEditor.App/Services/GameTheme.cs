using System.Windows;
using MechWarrior5.Shared.Wpf.Theme;

namespace MechWarrior5.SaveEditor.App.Services;

/// <summary>Swaps the WPF palette to match the game tab.</summary>
public sealed class GameTheme : IGameTheme
{
    public void Apply(Game game)
    {
        var theme = game == Game.Clans ? MechWarrior5Theme.Clans : MechWarrior5Theme.Mercs;
        if (Application.Current is not null && ThemeManager.Current != theme)
        {
            ThemeManager.Apply(theme);
        }
    }
}
