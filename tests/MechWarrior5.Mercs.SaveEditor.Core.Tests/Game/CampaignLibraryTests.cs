using MechWarrior5.Mercs.SaveEditor.Core.Game;
using MechWarrior5.Mercs.SaveEditor.Core.Saves;

namespace MechWarrior5.Mercs.SaveEditor.Core.Tests.Game;

/// <summary>Campaign.json values of the wrong kind, in made-up campaign folders.</summary>
[TestFixture]
public class CampaignLibraryTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp() => _root = Directory.CreateTempSubdirectory("mw5-campaigns-").FullName;

    [TearDown]
    public void TearDown() => Directory.Delete(_root, recursive: true);

    private string Campaign(string name, string index, params string[] saves)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_root, name)).FullName;
        File.WriteAllText(Path.Combine(folder, "Campaign.json"), index);
        foreach (var save in saves)
        {
            File.WriteAllBytes(Path.Combine(folder, save + ".sav"), []);
        }

        return folder;
    }

    [TestCase("null")]
    [TestCase("\"7\"")]
    [TestCase("{}")]
    public void A_reputation_or_save_type_that_is_not_a_number_reads_as_absent(string value)
    {
        Campaign("odd", $$"""{"Saves":[{"SaveFileName":"a","Name":"Odd","Reputation":{{value}},"SaveType":{{value}}}]}""", "a");
        Campaign("good", """{"Saves":[{"SaveFileName":"b","Reputation":5,"SaveType":1}]}""", "b");

        var saves = CampaignLibrary.Scan(_root).SelectMany(c => c.Saves).OrderBy(s => s.Name).ToList();

        Assert.That(saves.Select(s => (s.Name, s.Reputation, s.IsAutosave)),
            Is.EqualTo(new (string, int?, bool)[] { ("b", 5, true), ("Odd", null, false) }).AsCollection);
    }

    [TestCase("[]")]
    [TestCase("null")]
    [TestCase("3")]
    [TestCase("""{"Saves":[null,4,"a",[]]}""")]
    [TestCase("""{"Saves":[{"SaveFileName":"a"},{"SaveFileName":"a"},7]}""")]
    [TestCase("""{"Saves":[{"SaveFileName":"a","Name":"\ud800"}]}""")]
    [TestCase("""{"Saves":[{"SaveFileName":"a"}""")]
    public void A_partly_unreadable_index_lists_every_save_once(string index)
    {
        var folder = Campaign("odd", index, "a", "c");

        var campaign = CampaignLibrary.Scan(_root).Single();

        Assert.That(campaign.Saves.Select(s => Path.GetFileNameWithoutExtension(s.Path)), Is.EquivalentTo(new[] { "a", "c" }));
        Assert.That(File.ReadAllText(Path.Combine(folder, "Campaign.json")), Is.EqualTo(index));
    }

    [TestCase("[]")]
    [TestCase("""{"LastSaveFileName":5,"Saves":[null,{"SaveFileName":5,"Name":5}]}""")]
    [TestCase("""{"Saves":[{"SaveFileName":"a","Name":5,"DLCTags":[5,null]}]}""")]
    public void Opening_a_save_reads_past_the_same_values(string index)
    {
        var folder = Campaign("odd", index, "a");

        Assert.That(DlcOwnership.ForSave(Path.Combine(folder, "a.sav")).Tags, Is.Empty);
        Assert.That(CampaignIndex.GetName(folder, "a"), Is.Null);
    }
}
