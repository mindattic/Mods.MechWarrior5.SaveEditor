using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.Presentation.Services;

/// <summary>Restyles the whole UI for the game on screen: Mercs amber for Mercenaries, Clans ice for Clans.</summary>
public interface IGameTheme
{
    void Apply(Game game);
}
