using System.Globalization;
using MechWarrior5.SaveEditor.Presentation.Clans;
using MechWarrior5.SaveEditor.UiHost.Slices;

namespace MechWarrior5.SaveEditor.UiHost.Methods;

// The Clans editor: its save, navigation and pages.
public sealed partial class EditorMethods
{
    public Task<Done> ClansNavigateAsync(ClansNavigateParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Page: var page) => OnClans(vm => EditorHost.Run(vm.NavigateCommand, page.As<Page>())),
    };

    public Task<Done> ClansBrowseAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClans(vm => EditorHost.Run(vm.BrowseCommand));

    public Task<Done> ClansSaveAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClans(vm => EditorHost.Run(vm.SaveCommand));

    public Task<Done> ClansCloseAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClans(vm => EditorHost.Run(vm.CloseCommand));

    public Task<Done> ClansSetSaveNameAsync(NameParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Name: var name) => OnClans(vm => vm.SaveName = name),
    };

    public Task<Done> ClansStartOpenAsync(PathParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Path: var path) => OnClansPage<StartViewModel>(vm => EditorHost.Run(vm.OpenCommand, RowIds.Pick(vm.Saves, s => s.Path == path))),
    };

    public Task<Done> ClansStartReloadAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<StartViewModel>(vm => EditorHost.Run(vm.ReloadCommand));

    public Task<Done> ClansResourcesSetAmountAsync(ClansResourcesSetAmountParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset, Amount: var amount) => ClansResourcesSetAmount(asset, EditorHost.Whole(amount)),
    };

    private Task<Done> ClansResourcesSetAmount(string asset, int amount) =>
        OnClansPage<ResourcesViewModel>(vm => Amount(vm, asset).Amount = amount);

    public Task<Done> ClansResourcesAddAsync(ClansResourcesAddParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Asset: var asset, Step: var step) => ClansResourcesAdd(asset, EditorHost.Whole(step)),
    };

    private Task<Done> ClansResourcesAdd(string asset, int step) => OnClansPage<ResourcesViewModel>(vm =>
        EditorHost.Run(Amount(vm, asset).AddCommand, step.ToString(CultureInfo.CurrentCulture)));

    public Task<Done> ClansMechsEditAsync(ClansMechsEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Filter: var filter, Copies: var copies, NewName: var newName) => ClansMechsEdit(filter, EditorHost.Whole(copies), newName),
    };

    private Task<Done> ClansMechsEdit(string? filter, int? copies, string? newName) => OnClansPage<MechsViewModel>(vm =>
    {
        if (filter is { } newFilter)
        {
            vm.Filter = newFilter;
        }

        if (copies is { } newCopies)
        {
            vm.Copies = newCopies;
        }

        if (newName is { } newNewName)
        {
            vm.NewName = newNewName;
        }
    });

    public Task<Done> ClansMechsTickAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnClansPage<MechsViewModel>(vm => RowIds.Tick(vm.View, ids, on)),
    };

    public Task<Done> ClansMechsSelectAllAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    public Task<Done> ClansMechsSelectNoneAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    public Task<Done> ClansMechsSelectDamagedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.SelectDamagedCommand));

    public Task<Done> ClansMechsRepairAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.RepairCommand));

    public Task<Done> ClansMechsDuplicateAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.DuplicateCommand));

    public Task<Done> ClansMechsRemoveAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.RemoveCommand));

    public Task<Done> ClansMechsRenameAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<MechsViewModel>(vm => EditorHost.Run(vm.RenameCommand));

    public Task<Done> ClansPilotsEditAsync(ClansPilotsEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Experience: var experience, SkillToAdd: var skillToAdd) => ClansPilotsEdit(id, EditorHost.Whole(experience), skillToAdd),
    };

    private Task<Done> ClansPilotsEdit(string id, int? experience, string? skillToAdd) => OnClansPage<PilotsViewModel>(vm =>
    {
        var pilot = RowIds.Find(vm.Pilots, id);

        if (experience is { } newExperience)
        {
            pilot.Experience = newExperience;
        }

        if (skillToAdd is { } newSkillToAdd)
        {
            pilot.SkillToAdd = RowIds.Pick(pilot.SkillChoices, s => s.Asset == newSkillToAdd);
        }
    });

    public Task<Done> ClansPilotsAddXpAsync(ClansPilotsAddXpParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Step: var step) => ClansPilotsAddXp(id, EditorHost.Whole(step)),
    };

    private Task<Done> ClansPilotsAddXp(string id, int step) => OnClansPage<PilotsViewModel>(vm =>
        EditorHost.Run(RowIds.Find(vm.Pilots, id).AddXpCommand, step.ToString(CultureInfo.CurrentCulture)));

    public Task<Done> ClansPilotsAddSkillAsync(RowParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id) => OnClansPage<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).AddSkillCommand)),
    };

    public Task<Done> ClansPilotsMaxSkillsAsync(RowParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id) => OnClansPage<PilotsViewModel>(vm => EditorHost.Run(RowIds.Find(vm.Pilots, id).MaxSkillsCommand)),
    };

    public Task<Done> ClansPilotsSetRankAsync(ClansPilotsSetRankParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Asset: var asset, Rank: var rank) => ClansPilotsSetRank(id, asset, EditorHost.Whole(rank)),
    };

    private Task<Done> ClansPilotsSetRank(string id, string asset, int rank) =>
        OnClansPage<PilotsViewModel>(vm => Skill(vm, id, asset).Rank = rank);

    public Task<Done> ClansPilotsRemoveSkillAsync(ClansPilotsRemoveSkillParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Asset: var asset) => OnClansPage<PilotsViewModel>(vm => EditorHost.Run(Skill(vm, id, asset).RemoveCommand)),
    };

    public Task<Done> ClansInventoryEditAsync(ClansInventoryEditParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Filter: var filter, AddCount: var addCount, ItemToAdd: var itemToAdd) =>
            ClansInventoryEdit(filter, EditorHost.Whole(addCount), itemToAdd),
    };

    private Task<Done> ClansInventoryEdit(string? filter, int? addCount, string? itemToAdd) => OnClansPage<InventoryViewModel>(vm =>
    {
        if (filter is { } newFilter)
        {
            vm.Filter = newFilter;
        }

        if (addCount is { } newAddCount)
        {
            vm.AddCount = newAddCount;
        }

        if (itemToAdd is { } newItemToAdd)
        {
            vm.ItemToAdd = RowIds.Pick(vm.Catalog, i => i.Asset == newItemToAdd);
        }
    });

    public Task<Done> ClansInventorySetQuantityAsync(ClansInventorySetQuantityParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Id: var id, Quantity: var quantity) => ClansInventorySetQuantity(id, EditorHost.Whole(quantity)),
    };

    private Task<Done> ClansInventorySetQuantity(string id, int quantity) =>
        OnClansPage<InventoryViewModel>(vm => RowIds.Find(vm.View, id).Quantity = quantity);

    public Task<Done> ClansInventoryTickAsync(TickParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Ids: var ids, On: var on) => OnClansPage<InventoryViewModel>(vm => RowIds.Tick(vm.View, ids, on)),
    };

    public Task<Done> ClansInventoryAddToTickedAsync(ClansInventoryAddToTickedParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Amount: var amount) => ClansInventoryAddToTicked(EditorHost.Whole(amount)),
    };

    private Task<Done> ClansInventoryAddToTicked(int amount) => OnClansPage<InventoryViewModel>(vm =>
        EditorHost.Run(vm.AddToTickedCommand, amount.ToString(CultureInfo.CurrentCulture)));

    public Task<Done> ClansInventoryAddItemAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<InventoryViewModel>(vm => EditorHost.Run(vm.AddItemCommand));

    public Task<Done> ClansInventoryRemoveTickedAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<InventoryViewModel>(vm => EditorHost.Run(vm.RemoveTickedCommand));

    public Task<Done> ClansInventorySelectAllAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<InventoryViewModel>(vm => EditorHost.Run(vm.SelectAllCommand));

    public Task<Done> ClansInventorySelectNoneAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<InventoryViewModel>(vm => EditorHost.Run(vm.SelectNoneCommand));

    public Task<Done> ClansSettingsSetSaveFolderAsync(ClansSettingsSetSaveFolderParams parameters, CancellationToken cancellationToken) => parameters switch
    {
        (Folder: var folder) => ClansSettingsSetSaveFolder(folder),
    };

    private Task<Done> ClansSettingsSetSaveFolder(string folder) => OnClansPage<SettingsViewModel>(vm =>
    {
        EditorHost.CheckFolder(SettingsViewModel.SaveFolderProblem(folder), "folder");
        vm.SaveFolder = folder.Trim();
    });

    public Task<Done> ClansSettingsResetFolderAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<SettingsViewModel>(vm => EditorHost.Run(vm.ResetFolderCommand));

    public Task<Done> ClansSettingsChooseOodleAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<SettingsViewModel>(vm => EditorHost.Run(vm.ChooseOodleCommand));

    public Task<Done> ClansSettingsSearchAgainAsync(NoParams parameters, CancellationToken cancellationToken) =>
        OnClansPage<SettingsViewModel>(vm => EditorHost.Run(vm.SearchAgainCommand));

    private Task<Done> OnClans(Action<ClansMainViewModel> edit) => editor.Edit(shell => edit(shell.Clans));

    /// <summary>Runs on the page's view model, which exists on the wire only while its page is on screen.</summary>
    private Task<Done> OnClansPage<T>(Action<T> edit)
        where T : class => editor.Edit(shell => edit(
            shell.Clans.CurrentView as T ?? throw new HostMethodException(JsonRpcErrorCodes.NotFound, "That page isn't open.")));

    private static AmountRow Amount(ResourcesViewModel vm, string asset) =>
        RowIds.Pick([.. vm.Currencies, .. vm.Salvage, .. vm.CrewRows, .. vm.MechXp], (AmountRow r) => r.Asset == asset);

    private static SkillRow Skill(PilotsViewModel vm, string id, string asset) =>
        RowIds.Pick(RowIds.Find(vm.Pilots, id).Skills, s => s.Asset == asset);
}
