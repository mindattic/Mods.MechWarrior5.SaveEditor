using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using MechWarrior5.SaveEditor.App.Clans.ViewModels;
using MechWarrior5.SaveEditor.App.Services;
using MechWarrior5.Shared.Unreal;
using MechWarrior5.Shared.Wpf.Theme;

namespace MechWarrior5.SaveEditor.App.ViewModels;

public enum Game
{
    Mercs,
    Clans,
}

/// <summary>
/// The window's top level: one editor per game, with the title bar's game tabs choosing which one
/// is shown. Each keeps its own open save, so switching games never loses edits.
/// </summary>
public sealed partial class ShellViewModel : ObservableObject
{
    private readonly JsonSettings<AppSettings> _settings;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Current), nameof(IsMercsGame), nameof(IsClansGame))]
    private Game _game;

    public ShellViewModel(MainViewModel mercs, ClansMainViewModel clans, JsonSettings<AppSettings> settings)
    {
        Mercs = mercs;
        Clans = clans;
        _settings = settings;
        _game = Enum.TryParse<Game>(settings.Current.Game, ignoreCase: true, out var game) ? game : Game.Mercs;
        ApplyTheme(_game);
    }

    public MainViewModel Mercs { get; }

    public ClansMainViewModel Clans { get; }

    public object Current => Game == Game.Clans ? Clans : Mercs;

    public bool IsMercsGame
    {
        get => Game == Game.Mercs;
        set
        {
            if (value)
            {
                Game = Game.Mercs;
            }
        }
    }

    public bool IsClansGame
    {
        get => Game == Game.Clans;
        set
        {
            if (value)
            {
                Game = Game.Clans;
            }
        }
    }

    /// <summary>Opens a save in the editor for its game: Clans saves are <c>!GZIP</c> archives.</summary>
    public async Task OpenPath(string path)
    {
        var isClans = false;
        try
        {
            using var stream = File.OpenRead(path);
            var head = new byte[5];
            isClans = stream.Read(head) == 5 && GzipChunkArchive.IsArchive(head);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Unreadable here: let the current game's editor try, so the player gets its "Can't open save" message.
            isClans = Game == Game.Clans;
        }

        Game = isClans ? Game.Clans : Game.Mercs;
        if (isClans)
        {
            await Clans.OpenPath(path);
        }
        else
        {
            await Mercs.OpenPath(path);
        }
    }

    /// <summary>Asks about unsaved edits in either game before the window closes.</summary>
    public async Task<bool> ConfirmExit() => await Mercs.ConfirmLeaveDocument() && await Clans.ConfirmLeaveDocument();

    /// <summary>The theme follows the game tab: Mercs amber for Mercenaries, Clans ice for Clans.</summary>
    private static void ApplyTheme(Game game)
    {
        var theme = game == Game.Clans ? MechWarrior5Theme.Clans : MechWarrior5Theme.Mercs;
        if (System.Windows.Application.Current is not null && ThemeManager.Current != theme)
        {
            ThemeManager.Apply(theme);
        }
    }

    partial void OnGameChanged(Game value)
    {
        ApplyTheme(value);
        _settings.Current.Theme = value == Game.Clans ? "Clans" : "Mercs";
        _settings.Current.Game = value.ToString();
        _settings.Save();
    }
}
