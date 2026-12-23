using MechWarrior5.SaveEditor.Presentation.ViewModels;

namespace MechWarrior5.SaveEditor.UiHost;

/// <summary>Opens the Mech Lab as a modal of the renderer: the <c>mercs.lab</c> slice holds it until it is applied or cancelled.</summary>
public sealed class BridgeEditorWindows : IEditorWindows
{
    /// <summary>The Mech Lab on screen, if it is open.</summary>
    public LoadoutEditorViewModel? Lab { get; private set; }

    public async Task<bool> EditLoadout(LoadoutEditorViewModel editor)
    {
        var closed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        editor.CloseRequested += (_, applied) =>
        {
            Lab = null;
            closed.TrySetResult(applied);
        };
        Lab = editor;
        return await closed.Task;
    }
}

/// <summary>Holds the palette the renderer should wear; the <c>shell</c> slice carries it.</summary>
public sealed class BridgeGameTheme : IGameTheme
{
    public Game Current { get; private set; }

    public void Apply(Game game) => Current = game;
}
