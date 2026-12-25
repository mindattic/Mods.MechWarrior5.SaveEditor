using System.Runtime.CompilerServices;

using CommunityToolkit.Mvvm.Input;
using MechWarrior5.Mercs.SaveEditor.Core.Catalog;
using MechWarrior5.SaveEditor.Presentation.Clans;
using MechWarrior5.SaveEditor.Presentation.ViewModels;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost;

/// <summary>The arguments the host was started with: a save to open, as MW5SaveEditor.exe takes.</summary>
public sealed record LaunchArguments(IReadOnlyList<string> Args);

/// <summary>
/// Owns the editor: builds the view models on the <see cref="EditorThread"/>, runs every host method there, and publishes
/// the state slices each time the thread has caught up. A hosted service, so a second host never builds any of it.
/// </summary>
public sealed partial class EditorHost(IElectronState state, LaunchArguments launch, ILogger<EditorHost> logger) : IHostedService, IDisposable
{
    private readonly BridgeDialogService _dialogs = new();
    private readonly BridgeEditorWindows _windows = new();
    private readonly BridgeGameTheme _theme = new();
    private EditorThread? _thread;
    private GameArtSource? _art;
    private ShellViewModel? _shell;

    private ShellViewModel Shell => _shell ?? throw new InvalidOperationException("The editor has not started.");

    private LoadoutEditorViewModel Lab =>
        _windows.Lab ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "The Mech Lab isn't open.");

    private EditorThread Thread => _thread ?? throw new HostMethodException(JsonRpcErrorCodes.HostUnavailable, "The editor is starting.");

    /// <summary>Completes once every slice is published, before the host listens, so no client can subscribe to a missing path.</summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _thread = new EditorThread(PublishSafely, OnUnhandled);
        await _thread.Call(() =>
        {
            Build();
            Publish();
            if (launch.Args.FirstOrDefault(File.Exists) is { } path)
            {
                Begin(() => Shell.OpenPath(Path.GetFullPath(path)));
            }

            return true;
        });
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _thread?.Dispose();
        _thread = null;
        _art?.Dispose();
        _art = null;
    }

    /// <summary>
    /// Changes the editor as the player would. Refused while a dialog or the Mech Lab is open: both are modal, and the
    /// view models rely on nothing else being edited meanwhile.
    /// </summary>
    public Task<Done> Edit(Action<ShellViewModel> edit) => Do(() =>
    {
        CheckNothingModal();
        edit(Shell);
    });

    /// <summary>Changes the open Mech Lab.</summary>
    public Task<Done> EditLab(Action<LoadoutEditorViewModel> edit) => Do(() =>
    {
        CheckNoDialog();
        edit(Lab);
    });

    public Task<T> ReadLab<T>(Func<LoadoutEditorViewModel, T> read) => Thread.Call(() => read(Lab));

    public Task<T> Read<T>(Func<ShellViewModel, T> read) => Thread.Call(() => read(Shell));

    public Task<Done> Answer(string id, DialogChoice choice, string? path) => Do(() => _dialogs.Answer(id, choice, path));

    /// <summary>Asks about unsaved edits in both games; completes when the player has answered.</summary>
    public async Task<bool> ConfirmExit() => await await Thread.Call(() =>
    {
        CheckNothingModal();
        return Shell.ConfirmExit();
    });

    /// <summary>The picture as PNG bytes, or null when the installed games have none.</summary>
    public async Task<(int Width, int Height, byte[] Png)?> Art(MechArtKey key)
    {
        var picture = await await Thread.Call(() => _art!.GetAsync(key));
        return picture is null ? null : (picture.Width, picture.Height, await Task.Run(() => Png.Encode(picture)));
    }

    /// <summary>Runs a command as its button would: refused when the button would be disabled.</summary>
    public static void Run(IRelayCommand command, object? parameter = null)
    {
        if (!command.CanExecute(parameter))
        {
            throw new HostMethodException(JsonRpcErrorCodes.Refused, "That isn't available right now.");
        }

        // An async command returns at its first wait; what it does after that arrives as slices, a failure as a dialog.
        command.Execute(parameter);
    }

    /// <summary>Refuses a folder for the reason given, before anything is changed; null means it can be used.</summary>
    public static void CheckFolder(string? problem, string field)
    {
        if (problem is not null)
        {
            throw new HostMethodException(JsonRpcErrorCodes.InvalidParams, problem, new { fields = new[] { field } });
        }
    }

    /// <summary>
    /// A whole number of the contract, which are all long, as the int the editor takes. One that doesn't fit is refused as
    /// the kit refuses a wrong type; <paramref name="field"/> is the variable's name, so give it the contract field's.
    /// </summary>
    public static int Whole(long value, [CallerArgumentExpression(nameof(value))] string field = "") =>
        value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new HostMethodException(JsonRpcErrorCodes.InvalidParams, $"{field} must be a number.", new { fields = new[] { field } });

    /// <summary>The same for a number that may be left out.</summary>
    public static int? Whole(long? value, [CallerArgumentExpression(nameof(value))] string field = "") =>
        value is { } given ? Whole(given, field) : null;

    /// <summary>
    /// Starts work that may wait for the player, without making the call wait too. async void: a failure is posted to the
    /// editor thread and reaches <see cref="OnUnhandled"/>.
    /// </summary>
    public static async void Begin(Func<Task> work) => await work();

    /// <summary>Answers null, not an empty <see cref="Done"/>: the wire has always carried <c>"result": null</c> for these.</summary>
    private Task<Done> Do(Action work) => Thread.Call(() =>
    {
        work();
        return (Done)null!;
    });

    private void CheckNothingModal()
    {
        CheckNoDialog();
        if (_windows.Lab is not null)
        {
            throw new HostMethodException(JsonRpcErrorCodes.Busy, "Close the Mech Lab first.");
        }
    }

    private void CheckNoDialog()
    {
        if (_dialogs.Current is not null)
        {
            throw new HostMethodException(JsonRpcErrorCodes.Busy, "Answer the open dialog first.");
        }
    }

    private void Build()
    {
        var settings = new JsonSettings<AppSettings>();
        Loc.Instance.Language = string.IsNullOrEmpty(settings.Current.Language) ? Loc.DefaultLanguage() : settings.Current.Language;

        var mechs = MechCatalog.LoadBuiltIn();
        _art = new GameArtSource(mechs);
        Begin(() => FindClansArt(_art, settings));

        var mercs = new MainViewModel(mechs, ItemCatalog.LoadBuiltIn(), PilotCatalog.LoadBuiltIn(), _dialogs, settings, _windows);
        _shell = new ShellViewModel(mercs, new ClansMainViewModel(_dialogs, settings, _art), settings, _theme);
    }

    private static async Task FindClansArt(GameArtSource art, JsonSettings<AppSettings> settings)
    {
        await art.StartClans(settings.Current.OodlePath);

        // Remember a DLL found by searching, so later starts don't search again.
        if (art.OodlePath is { } found && found != settings.Current.OodlePath)
        {
            settings.Current.OodlePath = found;
            settings.Save();
        }
    }

    private void OnUnhandled(Exception e)
    {
        LogUnhandled(e);
        _ = _dialogs.Show(
            Loc.Text("unexpected_error", "Unexpected error"),
            Loc.Text("unexpected_error_text", "{0}\n\nYour save on disk was not modified. Use Save As to keep any edits in a separate file.", e.Message),
            DialogTone.Error);
    }

    private void PublishSafely()
    {
        if (_shell is null)
        {
            return;
        }

        try
        {
            Publish();
        }
        catch (Exception e)
        {
            LogPublishFailed(e);
        }
    }

    /// <summary>
    /// Maps the view models to slices. All of them each time: the store sends only what differs, and that also catches
    /// what no PropertyChanged event reports (a Mech Lab weapon group, a renamed 'Mech). A page's slice is null
    /// unless that page is the one its game shows.
    /// </summary>
    private void Publish()
    {
        MercsSlices.Publish(state, Shell.Mercs);
        state.Set(Mw5SaveEditorStatePaths.MercsLab, _windows.Lab is { } lab ? MercsSlices.Of(lab) : null);
        ClansSlices.Publish(state, Shell.Clans);
        state.Set(Mw5SaveEditorStatePaths.Shell, new ShellSlice(Shell.Game.As<GameName>(), _theme.Current.As<GameName>(), Loc.Instance.Language));
        state.Set(Mw5SaveEditorStatePaths.Dialog, _dialogs.Current);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled editor error")]
    private partial void LogUnhandled(Exception e);

    [LoggerMessage(Level = LogLevel.Error, Message = "Publishing the editor's state failed")]
    private partial void LogPublishFailed(Exception e);
}
