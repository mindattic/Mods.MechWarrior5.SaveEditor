using MechWarrior5.Clans.SaveEditor.Core.Saves;
using MechWarrior5.Mercs.SaveEditor.Core.Catalog;
using ClansSettings = MechWarrior5.SaveEditor.Presentation.Clans.SettingsViewModel;
using MercsSettings = MechWarrior5.SaveEditor.Presentation.ViewModels.SettingsViewModel;

namespace MechWarrior5.SaveEditor.Headless.Tests;

/// <summary>M5SE-T248: which folders the settings pages take, and why they refuse the others.</summary>
[TestFixture]
public class SettingsFolderTests
{
    private string _folder = string.Empty;

    [SetUp]
    public void CreateFolder() => _folder = Directory.CreateTempSubdirectory("mw5-settings-").FullName;

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [Test]
    public void A_missing_or_relative_folder_is_refused_by_name()
    {
        var missing = Path.Combine(_folder, "missing");
        Assert.Multiple(() =>
        {
            Assert.That(ClansSettings.SaveFolderProblem(missing), Does.Contain(missing));
            Assert.That(MercsSettings.GameFolderProblem(missing), Does.Contain(missing));
            Assert.That(ClansSettings.SaveFolderProblem("."), Is.Not.Null);
            Assert.That(MercsSettings.GameFolderProblem("."), Is.Not.Null);
        });
    }

    [Test]
    public void No_folder_means_the_default_one_even_when_it_does_not_exist()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ClansSettings.SaveFolderProblem(" "), Is.Null);
            Assert.That(ClansSettings.SaveFolderProblem(SaveLibrary.DefaultFolder), Is.Null);
            Assert.That(MercsSettings.GameFolderProblem(string.Empty), Is.Null);
        });
    }

    [Test]
    public void The_save_folder_must_hold_a_Clans_save_or_the_load_menu_index()
    {
        Assert.That(ClansSettings.SaveFolderProblem(_folder), Is.Not.Null, "empty");

        File.WriteAllText(Path.Combine(_folder, "A_B.sav"), "GVAS, a Mercenaries save");
        Assert.That(ClansSettings.SaveFolderProblem(_folder), Is.Not.Null, "Mercenaries saves");

        File.WriteAllText(Path.Combine(_folder, "Profile_Save.sav"), "!GZIP archive");
        Assert.That(ClansSettings.SaveFolderProblem($" {_folder} "), Is.Null, "a Clans save");
    }

    [Test]
    public void The_game_folder_must_hold_the_game()
    {
        Assert.That(MercsSettings.GameFolderProblem(_folder), Is.Not.Null);

        var pak = Path.Combine(_folder, GameInstall.PakRelative);
        Directory.CreateDirectory(Path.GetDirectoryName(pak)!);
        File.WriteAllText(pak, "pak");
        Assert.That(MercsSettings.GameFolderProblem(_folder), Is.Null);
    }
}
