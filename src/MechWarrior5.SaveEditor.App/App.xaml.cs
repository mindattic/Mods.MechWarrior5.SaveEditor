using System.IO;
using System.Windows;
using System.Windows.Threading;
using MechWarrior5.Shared.Wpf.Behaviors;
using MechWarrior5.Shared.Wpf.Theme;
using MechWarrior5.SaveEditor.App.Localization;
using MechWarrior5.SaveEditor.App.Services;
using MechWarrior5.SaveEditor.App.ViewModels;
using MechWarrior5.Mercs.SaveEditor.Core.Catalog;

namespace MechWarrior5.SaveEditor.App;

public partial class App : Application
{
    // async void: it runs on the dispatcher, so a failure in the awaited open still reaches OnUnhandledException.
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        var settings = new JsonSettings<AppSettings>();
        Loc.Instance.Language = string.IsNullOrEmpty(settings.Current.Language) ? Loc.DefaultLanguage() : settings.Current.Language;
        DialogService.Text = (key, english) => Loc.Text(key, english);
        ThemeManager.Apply(ThemeManager.TryParse(settings.Current.Theme, out var theme) ? theme : MechWarrior5Theme.Mercs);

        var mechs = MechCatalog.LoadBuiltIn();
        var art = new GameArtSource(mechs);
        MechArt.Service = art;
        Exit += (_, _) => art.Dispose();
        _ = art.StartClans(settings.Current.OodlePath).ContinueWith(
            _ =>
            {
                // Remember a DLL found by searching, so later starts don't search again.
                if (art.OodlePath is { } found && found != settings.Current.OodlePath)
                {
                    settings.Current.OodlePath = found;
                    settings.Save();
                }
            },
            TaskScheduler.FromCurrentSynchronizationContext());

        var main = new MainViewModel(mechs, ItemCatalog.LoadBuiltIn(), PilotCatalog.LoadBuiltIn(), new DialogService(), settings, new EditorWindows());
        var shell = new ShellViewModel(main, new Clans.ViewModels.ClansMainViewModel(new DialogService(), settings), settings);
        var window = new MainWindow { DataContext = shell };
        MainWindow = window;
        window.Show();

        if (e.Args.FirstOrDefault(File.Exists) is { } path)
        {
            await shell.OpenPath(path);
        }
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _ = new DialogService().Show(
            Loc.Text("unexpected_error", "Unexpected error"),
            Loc.Text("unexpected_error_text", "{0}\n\nYour save on disk was not modified. Use Save As to keep any edits in a separate file.", e.Exception.Message),
            DialogTone.Error);
        e.Handled = true;
    }
}
