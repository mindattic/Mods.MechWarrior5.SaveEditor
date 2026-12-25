import { defineContract, t } from '@mindattic/electron-bridge/contract';

// The MW5 Save Editor's Bridge contract: every state slice and host method of the UiHost. `npm run build` here writes
// Generated/, whose C# records the UiHost's Slices/ and Methods/ fill. Change this file first, then the host.
//
// - A method that changes something answers {} once its command has started; what it did arrives as slices.
// - A page's slice is null unless that page is the one its game shows, and its methods answer "not found" then.
// - There are no events. Questions for the player are the `dialog` slice, answered with dialog.answer.
// - `id` names a row as long as its list keeps it; `index` is a place in a list that never reorders.

const none = t.object({}).named('NoParams');
const done = t.object({}).named('Done').describe('The command has started; its result arrives as slices.');
const byId = t.object({ id: t.string() }).named('RowParams');
const byIndex = t.object({ index: t.integer() }).named('IndexParams');
const byAsset = t.object({ asset: t.string() }).named('AssetParams');
const byPath = t.object({ path: t.string() }).named('PathParams');
const named = t.object({ name: t.string() }).named('NameParams');
const tick = t.object({ ids: t.array(t.string()), on: t.boolean() }).named('TickParams').describe('Ticks or unticks rows; none change when any id is unknown.');

const iso = () => t.string().describe('ISO 8601 time.');
const text = () => t.nullable(t.string());

// ── shared ──
const game = t.enum(['mercs', 'clans']).named('GameName');
const tone = t.enum(['info', 'success', 'warning', 'error']).named('ToneName');
const choice = t.object({ key: t.string(), label: t.string(), description: text() }).named('Choice').describe('An entry of a pick list, chosen by its key.');
const choices = t.array(choice);
const art = t.nullable(
  t
    .object({ asset: text(), chassis: t.string(), sarna: text().describe("The 'Mech's Sarna.net page.") })
    .named('ArtRef')
    .describe("What art.get takes to find a 'Mech's picture."),
);

const shell = t
  .object({ game, theme: game, language: t.string().describe('loc.get has its strings.') })
  .named('ShellSlice')
  .describe('The window: which game is on screen, its palette, and the language.');

// ── dialogs: what the host asks the renderer to show ──
const dialogChoice = t.enum(['confirm', 'discard', 'cancel']).named('DialogChoice');
const dialog = t
  .object({
    id: t.string(),
    kind: t.enum(['message', 'confirm', 'saveChanges', 'openFile', 'saveFile', 'folder']).named('DialogKind'),
    title: t.string(),
    tone,
    message: t.optional(t.string()),
    sections: t.optional(t.array(t.object({ header: t.string(), tone, lines: t.array(t.string()) }).named('DialogSectionSlice'))),
    confirmText: t.optional(t.string()),
    discardText: t.optional(t.string()),
    cancelText: t.optional(t.string()),
    defaultPath: t.optional(t.string()).describe('Where a picker starts: a folder, a file name or a full path.'),
    filters: t.optional(
      t.array(
        t
          .object({ name: t.string(), extensions: t.array(t.string()) })
          .named('DialogFilter')
          .describe("A file type of a picker, in Electron's form: extensions without the dot, * for any."),
      ),
    ),
  })
  .named('DialogRequest')
  .describe('A question for the player. The renderer shows it and calls dialog.answer with its id.');

// ── Mercenaries ──
const mercsPage = t.enum(['start', 'company', 'mechs', 'inventory', 'pilots', 'factions', 'settings']).named('MercsPage');
const itemFilter = t.enum(['all', 'weapons', 'equipment', 'ammo']).named('ItemFilterName');
const hireStyle = t.enum(['copySelected', 'rookie', 'random']).named('HireStyleName');
const labTab = t.enum(['weapons', 'equipment', 'armor', 'traits']).named('LabTab');

/** What both games' title bars and save buttons show. */
const document = {
  hasDocument: t.boolean(),
  fileName: text(),
  saveTitle: text(),
  windowTitle: t.string(),
  saveName: t.string(),
  saveLabel: t.string(),
  isOriginal: t.boolean(),
  isDirty: t.boolean(),
};

const mercsMain = t
  .object({
    page: mercsPage,
    ...document,
    toast: text(),
    dlcSummary: t.string(),
    gameDataSummary: t.string(),
    company: t.nullable(
      t
        .object({ name: t.string(), cBillsText: t.string(), campaignDate: t.string(), gameVersion: text() })
        .named('CompanySummarySlice')
        .describe('What the sidebar and status bar show of the open company, whatever the page; null without a save.'),
    ),
  })
  .named('MercsMainSlice');

const mercsStart = t
  .object({
    campaigns: t.array(
      t
        .object({
          folder: t.string(),
          name: t.string(),
          companyGameDate: text(),
          saves: t.array(
            t
              .object({
                path: t.string(),
                name: t.string(),
                gameDate: text(),
                starSystem: text(),
                reputation: t.nullable(t.integer()),
                lastWrite: iso(),
                isAutosave: t.boolean(),
                dlcCount: t.integer(),
                isEditorSave: t.boolean(),
              })
              .named('MercsSaveSlice'),
          ),
        })
        .named('CampaignSlice'),
    ),
    selectedFolder: text(),
    saveRoot: t.string(),
  })
  .named('MercsStartSlice');

const company = t
  .object({
    companyName: t.string(),
    cBills: t.integer(),
    cBillsText: t.string(),
    reputation: t.integer(),
    campaignDate: t.string(),
    dateText: t.string(),
    gameVersion: text(),
    mechBayCount: t.integer(),
    coldStorageCount: t.integer(),
    pilotCount: t.integer(),
    itemCount: t.integer(),
    dlcs: t.array(t.object({ code: t.string(), name: t.string(), owned: t.boolean() }).named('DlcSlice')),
    dlcNote: t.string(),
    hasMechTraits: t.boolean(),
    unlockedTraits: choices,
    traitChoices: choices,
    unlockToAdd: text(),
    hasCantinas: t.boolean(),
    cantinasUnlocked: t.boolean(),
    hasCareers: t.boolean(),
    careersNeedStart: t.boolean(),
    careers: t.array(
      t
        .object({
          name: t.string(),
          source: text(),
          points: t.integer(),
          maxPoints: t.integer(),
          levelText: t.string(),
          canEdit: t.boolean(),
        })
        .named('CareerSlice'),
    ),
    hasArenaFame: t.boolean(),
    arenaFame: t.integer(),
    arenaFameText: t.string(),
  })
  .named('CompanySlice');

const mercsMechs = t
  .object({
    search: t.string(),
    sources: t.array(t.string()),
    source: t.integer().describe('A place in sources.'),
    hasDlcInfo: t.boolean(),
    ownedDlcOnly: t.boolean(),
    heroesOnly: t.boolean(),
    light: t.boolean(),
    medium: t.boolean(),
    heavy: t.boolean(),
    assault: t.boolean(),
    copies: t.integer(),
    selectedCount: t.integer(),
    allVisibleChecked: t.nullable(t.boolean()).describe('null when only some are ticked.'),
    showColdStorageOnly: t.boolean(),
    hangarCount: t.integer(),
    bayCount: t.integer(),
    coldCount: t.integer(),
    hangarSelectedCount: t.integer(),
    catalog: t.array(
      t
        .object({
          id: t.string(),
          code: t.string(),
          title: t.string(),
          subtitle: t.string(),
          initials: t.string(),
          tons: t.integer(),
          classLabel: t.string(),
          dlcCode: text(),
          dlcName: text(),
          isMod: t.boolean(),
          isHero: t.boolean(),
          isDlcOwned: t.boolean(),
          ownedCount: t.integer(),
          isChecked: t.boolean(),
          art,
        })
        .named('CatalogMechSlice'),
    ),
    hangar: t.array(
      t
        .object({
          id: t.string(),
          code: t.string(),
          title: t.string(),
          subtitle: t.string(),
          initials: t.string(),
          location: t.string(),
          tons: t.integer(),
          isColdStorage: t.boolean(),
          isNew: t.boolean(),
          isChecked: t.boolean(),
          art,
        })
        .named('HangarMechSlice'),
    ),
  })
  .named('MercsMechsSlice')
  .describe('The Mechs page; its lists hold the rows the filters show.');

const mercsInventory = t
  .object({
    search: t.string(),
    filter: itemFilter,
    setCount: t.integer(),
    selectedCount: t.integer(),
    totalCount: t.integer(),
    items: t.array(
      t
        .object({
          id: t.string(),
          asset: t.string(),
          name: t.string(),
          tier: text(),
          typeLabel: t.string(),
          kind: t.enum(['weapon', 'equipment', 'ammo']).named('ItemKindName'),
          health: t.string(),
          isDamaged: t.boolean(),
          count: t.integer(),
          isChecked: t.boolean(),
        })
        .named('StockSlice'),
    ),
    catalogSearch: t.string(),
    catalogFilter: itemFilter,
    addCount: t.integer(),
    addAmmo: t.boolean(),
    ammoCount: t.integer(),
    catalogSelectedCount: t.integer(),
    catalog: t.array(
      t.object({ id: t.string(), name: t.string(), tier: text(), typeLabel: t.string(), isChecked: t.boolean() }).named('ItemPickSlice'),
    ),
  })
  .named('MercsInventorySlice');

const mercsPilots = t
  .object({
    pilots: t.array(
      t
        .object({
          id: t.string(),
          name: t.string(),
          initials: t.string(),
          isPlayer: t.boolean(),
          health: t.string(),
          isHealthy: t.boolean(),
          isChecked: t.boolean(),
        })
        .named('PilotSlice'),
    ),
    selected: t.nullable(
      t
        .object({
          id: t.string(),
          fullName: t.string(),
          callsign: t.string(),
          bio: t.string(),
          portrait: text(),
          voice: text(),
          salary: t.integer(),
          capHeader: t.string(),
          skills: t.array(
            t
              .object({ name: t.string(), hasCap: t.boolean(), cap: t.integer(), capCeiling: t.integer(), experience: t.integer() })
              .named('SkillSlice'),
          ),
          traits: choices,
          traitToAdd: text(),
          persona: text(),
          portraits: t.array(t.string()),
          voices: t.array(t.string()),
          personas: choices,
          traitChoices: choices,
        })
        .named('PilotDetailSlice'),
    ),
    hireOptions: t.array(t.object({ style: hireStyle, label: t.string() }).named('HireSlice')),
    hireAs: hireStyle,
  })
  .named('MercsPilotsSlice');

const factions = t
  .object({
    factions: t.array(
      t
        .object({ name: t.string(), standing: t.integer(), minStanding: t.integer(), maxStanding: t.integer(), mood: t.string() })
        .named('FactionSlice'),
    ),
    allAlliedLabel: t.string(),
  })
  .named('FactionsSlice');

const mercsSettings = t
  .object({
    addons: t.array(
      t
        .object({
          name: t.string(),
          file: t.string(),
          requires: t.string(),
          source: text(),
          status: t.string(),
          isActive: t.boolean(),
          isProblem: t.boolean(),
          canToggle: t.boolean(),
          isOn: t.boolean(),
        })
        .named('AddonSlice'),
    ),
    addonsOff: t.boolean(),
    limitLines: t.array(t.string()),
    collisions: t.array(t.string()),
    compatibility: t.array(
      t
        .object({
          severity: t.string(),
          isProblem: t.boolean(),
          mod: t.string(),
          category: t.string(),
          subject: t.string(),
          value: t.string(),
          reason: t.string(),
          url: text(),
        })
        .named('CompatibilitySlice'),
    ),
    compatibilitySummary: t.string(),
    gameFolder: t.string(),
    gameDataSummary: t.string(),
    version: t.string(),
    settingsFile: t.string(),
  })
  .named('MercsSettingsSlice');

const labRowId = t.string().describe('New when a stock or imported loadout replaces the rows, and what they can take with them.');
const fittedOption = t.integer().describe("The fitted item's place in the slot's options.");
const lab = t
  .object({
    title: t.string(),
    initials: t.string(),
    art,
    tab: labTab,
    hasStock: t.boolean(),
    weapons: t.array(
      t
        .object({
          id: labRowId,
          slot: t.string(),
          location: t.string(),
          class: t.enum(['unknown', 'energy', 'ballistic', 'missile', 'ams', 'omni', 'melee']).named('HardpointName'),
          classLabel: t.string(),
          fitted: t.string(),
          option: fittedOption,
          groups: t.array(t.boolean()),
        })
        .named('WeaponSlotSlice'),
    ),
    equipment: t.array(
      t
        .object({ id: labRowId, part: t.string(), slot: t.string(), fitted: t.string(), option: fittedOption })
        .named('EquipmentSlotSlice'),
    ),
    armor: t.array(
      t
        .object({
          id: labRowId,
          label: t.string(),
          hasRear: t.boolean(),
          front: t.integer(),
          rear: t.integer(),
          max: t.integer(),
          isOverMax: t.boolean(),
        })
        .named('ArmorSlice'),
    ),
    traits: choices,
    traitChoices: choices,
    traitToAdd: text(),
  })
  .named('LabSlice')
  .describe('The open Mech Lab, or null. mercs.lab.weaponOptions and equipmentOptions list what a slot can take.');

const slotOptions = t.object({ labels: t.array(t.string()) }).named('OptionsResult');
const setSlot = t.object({ index: t.integer(), option: t.integer().describe("A place in the slot's options.") }).named('SetSlotParams');

// ── Clans ──
const clansPage = t.enum(['start', 'resources', 'mechs', 'pilots', 'inventory', 'progress', 'settings']).named('ClansPage');

const clansMain = t.object({ page: clansPage, ...document, toast: t.string(), kerenskiesText: t.string() }).named('ClansMainSlice');

const clansStart = t
  .object({
    folder: t.string(),
    saves: t.array(
      t
        .object({
          path: t.string(),
          profileKey: t.string(),
          saveId: t.string(),
          name: t.string(),
          campaign: t.string(),
          savedUtc: iso(),
          kerenskies: t.integer(),
          isAutoSave: t.boolean(),
          saveType: t.string(),
          isMissionSave: t.boolean(),
        })
        .named('ClansSaveSlice'),
    ),
  })
  .named('ClansStartSlice');

const amounts = t.array(t.object({ asset: t.string(), label: t.string(), hint: text(), amount: t.integer() }).named('AmountSlice'));
const resources = t
  .object({ currencies: amounts, salvage: amounts, crew: amounts, mechXp: amounts, honorLevel: t.nullable(t.integer()) })
  .named('ResourcesSlice');

const clansMechs = t
  .object({
    filter: t.string(),
    copies: t.integer(),
    newName: t.string(),
    checkedCount: t.integer(),
    summary: t.string(),
    rows: t.array(
      t
        .object({
          id: t.string(),
          title: t.string(),
          variant: t.string(),
          subtitle: t.string(),
          initials: t.string(),
          gear: t.string(),
          isDamaged: t.boolean(),
          isChecked: t.boolean(),
          art,
        })
        .named('ClansMechSlice'),
    ),
  })
  .named('ClansMechsSlice');

const clansPilots = t
  .object({
    pilots: t.array(
      t
        .object({
          id: t.string(),
          name: t.string(),
          experience: t.integer(),
          skills: t.array(t.object({ asset: t.string(), label: t.string(), rank: t.integer() }).named('ClansSkillSlice')),
          canAddSkills: t.boolean(),
          skillChoices: choices,
          skillToAdd: text(),
        })
        .named('ClansPilotSlice'),
    ),
    maxRank: t.integer(),
  })
  .named('ClansPilotsSlice');

const clansInventory = t
  .object({
    filter: t.string(),
    checkedCount: t.integer(),
    rows: t.array(
      t
        .object({ id: t.string(), label: t.string(), asset: t.string(), quantity: t.integer(), isChecked: t.boolean() })
        .named('StackSlice'),
    ),
    catalog: choices,
    itemToAdd: text(),
    addCount: t.integer(),
  })
  .named('ClansInventorySlice');

const progress = t
  .object({
    honorLevel: t.nullable(t.integer()),
    honorExperience: t.nullable(t.integer()),
    cycles: t.nullable(t.integer()),
    technicians: t.nullable(t.integer()),
    queue: t.array(t.string()),
    completed: t.array(t.string()),
  })
  .named('ProgressSlice');

const clansSettings = t
  .object({
    compatibility: t.array(
      t
        .object({ problem: t.boolean(), asset: t.string(), mod: text(), version: text(), url: text(), reason: t.string() })
        .named('ClansCompatibilitySlice'),
    ),
    compatibilitySummary: t.string(),
    mods: t.array(t.string()),
    artStatus: t.string(),
    saveFolder: t.string(),
    folderExists: t.boolean(),
  })
  .named('ClansSettingsSlice');

const skill = { id: t.string(), asset: t.string() };

export default defineContract({
  name: 'Mw5SaveEditor',
  namespace: 'MechWarrior5.SaveEditor.UiHost.Contract',
  methods: {
    'shell.setGame': { params: t.object({ game }), result: done },
    'shell.open': { params: byPath, result: done, description: "Opens a save in its game's editor. It may first ask about unsaved changes." },
    'shell.setLanguage': { params: t.object({ code: t.string() }), result: done },
    'shell.confirmExit': {
      params: none,
      result: t.object({ confirmed: t.boolean() }).named('ConfirmExitResult'),
      timeoutMs: 24 * 60 * 60 * 1000,
      description: 'Asks about unsaved changes before the window closes. Answers only when the player has, hence the day-long timeout.',
    },
    'dialog.answer': {
      params: t.object({ id: t.string(), choice: dialogChoice, path: t.optional(t.string()).describe('What a picker chose, as a full path.') }),
      result: done,
      description: 'Answers the question in the dialog slice.',
    },
    'art.get': {
      params: t.object({ chassis: t.string(), asset: t.optional(t.string()) }),
      result: t
        .object({ data: text(), width: t.integer(), height: t.integer(), mime: t.string() })
        .named('ArtResult')
        .describe('A picture as base64; data is null when the installed games have none.'),
    },
    'loc.get': {
      params: none,
      result: t
        .object({
          language: t.string(),
          languages: t.array(t.object({ code: t.string(), name: t.string() }).named('LanguageSlice')),
          strings: t.record(t.string()),
        })
        .named('LocResult'),
    },

    'mercs.navigate': { params: t.object({ page: mercsPage }), result: done },
    'mercs.browse': { params: none, result: done },
    'mercs.save': { params: none, result: done },
    'mercs.saveAs': { params: none, result: done },
    'mercs.close': { params: none, result: done },
    'mercs.setSaveName': { params: named, result: done },
    'mercs.start.select': { params: t.object({ folder: t.string() }), result: done },
    'mercs.start.open': { params: byPath, result: done },
    'mercs.start.rescan': { params: none, result: done },
    'mercs.settings.edit': {
      params: t.object({ addonsOff: t.optional(t.boolean()), gameFolder: t.optional(t.string()) }),
      result: done,
      description: 'Sets the fields that are given.',
    },
    'mercs.settings.setAddon': { params: t.object({ name: t.string(), on: t.boolean() }), result: done },
    'mercs.settings.openAddonsFolder': { params: none, result: done },
    'mercs.settings.browseGameFolder': { params: none, result: done },
    'mercs.settings.rescanGame': { params: none, result: done },

    'mercs.company.edit': {
      params: t.object({
        companyName: t.optional(t.string()),
        cBills: t.optional(t.integer()),
        reputation: t.optional(t.integer()),
        dateText: t.optional(t.string()),
        arenaFame: t.optional(t.integer()),
        cantinasUnlocked: t.optional(t.boolean()),
        unlockToAdd: t.optional(t.string()).describe('A key of traitChoices.'),
      }),
      result: done,
      description: 'Sets the fields that are given.',
    },
    'mercs.company.addCBills': { params: t.object({ amount: t.integer() }), result: done },
    'mercs.company.maxCBills': { params: none, result: done },
    'mercs.company.moveDate': { params: none, result: done },
    'mercs.company.export': { params: none, result: done },
    'mercs.company.import': { params: none, result: done },
    'mercs.company.unlockTrait': { params: none, result: done, description: 'Unlocks the trait in unlockToAdd.' },
    'mercs.company.lockTrait': { params: byAsset, result: done },
    'mercs.company.arenaNextRank': { params: none, result: done },
    'mercs.company.arenaMaxRank': { params: none, result: done },
    'mercs.company.maxCareers': { params: none, result: done },
    'mercs.company.setCareer': { params: t.object({ index: t.integer(), points: t.integer() }), result: done },
    'mercs.company.careerNextLevel': { params: byIndex, result: done },
    'mercs.company.careerMax': { params: byIndex, result: done },

    'mercs.mechs.edit': {
      params: t.object({
        search: t.optional(t.string()),
        source: t.optional(t.integer()),
        ownedDlcOnly: t.optional(t.boolean()),
        heroesOnly: t.optional(t.boolean()),
        light: t.optional(t.boolean()),
        medium: t.optional(t.boolean()),
        heavy: t.optional(t.boolean()),
        assault: t.optional(t.boolean()),
        copies: t.optional(t.integer()),
        showColdStorageOnly: t.optional(t.boolean()),
      }),
      result: done,
      description: 'Sets the filters and counts that are given.',
    },
    'mercs.mechs.tickCatalog': { params: tick, result: done },
    'mercs.mechs.tickHangar': { params: tick, result: done },
    'mercs.mechs.selectAllVisible': { params: none, result: done },
    'mercs.mechs.clearSelection': { params: none, result: done },
    'mercs.mechs.clearFilters': { params: none, result: done },
    'mercs.mechs.addSelected': { params: none, result: done },
    'mercs.mechs.selectAllHangar': { params: none, result: done },
    'mercs.mechs.clearHangarSelection': { params: none, result: done },
    'mercs.mechs.removeSelected': { params: none, result: done },
    'mercs.mechs.resetSelected': { params: none, result: done },
    'mercs.mechs.repairSelected': { params: none, result: done },
    'mercs.mechs.repairAll': { params: none, result: done },
    'mercs.mechs.editLoadout': {
      params: t.object({ id: t.optional(t.string()) }),
      result: done,
      description: 'Opens the Mech Lab for a hangar row, or for the one that is ticked.',
    },

    'mercs.inventory.edit': {
      params: t.object({
        search: t.optional(t.string()),
        filter: t.optional(itemFilter),
        setCount: t.optional(t.integer()),
        catalogSearch: t.optional(t.string()),
        catalogFilter: t.optional(itemFilter),
        addCount: t.optional(t.integer()),
        addAmmo: t.optional(t.boolean()),
        ammoCount: t.optional(t.integer()),
      }),
      result: done,
      description: 'Sets the filters and counts that are given.',
    },
    'mercs.inventory.setCount': { params: t.object({ id: t.string(), count: t.integer() }), result: done },
    'mercs.inventory.tick': { params: tick, result: done },
    'mercs.inventory.tickCatalog': { params: tick, result: done },
    'mercs.inventory.addSelected': { params: none, result: done },
    'mercs.inventory.setSelectedCount': { params: none, result: done, description: 'Gives every ticked row the count in setCount.' },
    'mercs.inventory.removeSelected': { params: none, result: done },
    'mercs.inventory.selectAllVisible': { params: none, result: done },
    'mercs.inventory.clearSelection': { params: none, result: done },

    'mercs.pilots.select': { params: byId, result: done },
    'mercs.pilots.setHireAs': { params: t.object({ style: hireStyle }), result: done },
    'mercs.pilots.healAll': { params: none, result: done },
    'mercs.pilots.maxAllCaps': { params: none, result: done },
    'mercs.pilots.tick': { params: tick, result: done },
    'mercs.pilots.healTicked': { params: none, result: done },
    'mercs.pilots.maxTickedCaps': { params: none, result: done },
    'mercs.pilots.hire': { params: none, result: done },
    'mercs.pilots.release': { params: none, result: done },
    'mercs.pilots.moveUp': { params: none, result: done },
    'mercs.pilots.moveDown': { params: none, result: done },
    'mercs.pilot.edit': {
      params: t.object({
        fullName: t.optional(t.string()),
        callsign: t.optional(t.string()),
        bio: t.optional(t.string()),
        portrait: t.optional(t.string()),
        voice: t.optional(t.string()),
        salary: t.optional(t.integer()),
        traitToAdd: t.optional(t.string()).describe('A key of traitChoices.'),
        persona: t.optional(t.string()).describe('A key of personas.'),
      }),
      result: done,
      description: "Sets the selected pilot's fields that are given.",
    },
    'mercs.pilot.editSkill': {
      params: t.object({ index: t.integer(), cap: t.optional(t.integer()), experience: t.optional(t.integer()) }),
      result: done,
    },
    'mercs.pilot.heal': { params: none, result: done },
    'mercs.pilot.maxCaps': { params: none, result: done },
    'mercs.pilot.applyPersona': { params: none, result: done },
    'mercs.pilot.addTrait': { params: none, result: done, description: 'Adds the trait in traitToAdd.' },
    'mercs.pilot.removeTrait': { params: byAsset, result: done },

    'mercs.factions.setStanding': { params: t.object({ index: t.integer(), standing: t.integer() }), result: done },
    'mercs.factions.setAll': {
      params: t.object({ standing: t.optional(t.integer()) }),
      result: done,
      description: 'Sets every standing; the active limit when none is given.',
    },

    'mercs.lab.weaponOptions': { params: byIndex, result: slotOptions, description: 'What a hardpoint can take.' },
    'mercs.lab.equipmentOptions': { params: byIndex, result: slotOptions, description: 'What an equipment slot can take.' },
    'mercs.lab.setWeapon': { params: setSlot, result: done },
    'mercs.lab.setEquipment': { params: setSlot, result: done },
    'mercs.lab.setGroup': {
      params: t.object({ index: t.integer(), group: t.integer(), on: t.boolean() }),
      result: done,
      description: 'Puts a hardpoint in or out of a weapon group, counted from 0.',
    },
    'mercs.lab.setArmor': {
      params: t.object({ index: t.integer(), front: t.optional(t.integer()), rear: t.optional(t.integer()) }),
      result: done,
    },
    'mercs.lab.setTraitToAdd': { params: byAsset, result: done },
    'mercs.lab.addTrait': { params: none, result: done, description: 'Adds the trait in traitToAdd.' },
    'mercs.lab.removeTrait': { params: byAsset, result: done },
    'mercs.lab.showTab': { params: t.object({ tab: labTab }), result: done },
    'mercs.lab.maxArmor': { params: none, result: done },
    'mercs.lab.resetToStock': { params: none, result: done },
    'mercs.lab.export': { params: none, result: done },
    'mercs.lab.import': { params: none, result: done },
    'mercs.lab.apply': { params: none, result: done },
    'mercs.lab.cancel': { params: none, result: done },

    'clans.navigate': { params: t.object({ page: clansPage }), result: done },
    'clans.browse': { params: none, result: done },
    'clans.save': { params: none, result: done },
    'clans.close': { params: none, result: done },
    'clans.setSaveName': { params: named, result: done },
    'clans.start.open': { params: byPath, result: done },
    'clans.start.reload': { params: none, result: done },
    'clans.resources.setAmount': { params: t.object({ asset: t.string(), amount: t.integer() }), result: done },
    'clans.resources.add': { params: t.object({ asset: t.string(), step: t.integer() }), result: done },
    'clans.mechs.edit': {
      params: t.object({ filter: t.optional(t.string()), copies: t.optional(t.integer()), newName: t.optional(t.string()) }),
      result: done,
      description: 'Sets the fields that are given.',
    },
    'clans.mechs.tick': { params: tick, result: done },
    'clans.mechs.selectAll': { params: none, result: done },
    'clans.mechs.selectNone': { params: none, result: done },
    'clans.mechs.selectDamaged': { params: none, result: done },
    'clans.mechs.repair': { params: none, result: done },
    'clans.mechs.duplicate': { params: none, result: done },
    'clans.mechs.remove': { params: none, result: done },
    'clans.mechs.rename': { params: none, result: done },
    'clans.pilots.edit': {
      params: t.object({
        id: t.string(),
        experience: t.optional(t.integer()),
        skillToAdd: t.optional(t.string()).describe('A key of skillChoices.'),
      }),
      result: done,
    },
    'clans.pilots.addXp': { params: t.object({ id: t.string(), step: t.integer() }), result: done },
    'clans.pilots.addSkill': { params: byId, result: done, description: 'Adds the skill in skillToAdd.' },
    'clans.pilots.maxSkills': { params: byId, result: done },
    'clans.pilots.setRank': { params: t.object({ ...skill, rank: t.integer() }), result: done },
    'clans.pilots.removeSkill': { params: t.object(skill), result: done },
    'clans.inventory.edit': {
      params: t.object({
        filter: t.optional(t.string()),
        addCount: t.optional(t.integer()),
        itemToAdd: t.optional(t.string()).describe('A key of catalog.'),
      }),
      result: done,
      description: 'Sets the fields that are given.',
    },
    'clans.inventory.setQuantity': { params: t.object({ id: t.string(), quantity: t.integer() }), result: done },
    'clans.inventory.tick': { params: tick, result: done },
    'clans.inventory.addToTicked': { params: t.object({ amount: t.integer() }), result: done },
    'clans.inventory.addItem': { params: none, result: done, description: 'Adds addCount of the item in itemToAdd.' },
    'clans.inventory.removeTicked': { params: none, result: done },
    'clans.inventory.selectAll': { params: none, result: done },
    'clans.inventory.selectNone': { params: none, result: done },
    'clans.settings.setSaveFolder': { params: t.object({ folder: t.string() }), result: done },
    'clans.settings.resetFolder': { params: none, result: done },
    'clans.settings.chooseOodle': { params: none, result: done },
    'clans.settings.searchAgain': { params: none, result: done },
  },
  state: {
    shell,
    dialog: t.nullable(dialog),
    'mercs.main': mercsMain,
    'mercs.start': t.nullable(mercsStart),
    'mercs.company': t.nullable(company),
    'mercs.mechs': t.nullable(mercsMechs),
    'mercs.inventory': t.nullable(mercsInventory),
    'mercs.pilots': t.nullable(mercsPilots),
    'mercs.factions': t.nullable(factions),
    'mercs.settings': t.nullable(mercsSettings),
    'mercs.lab': t.nullable(lab),
    'clans.main': clansMain,
    'clans.start': t.nullable(clansStart),
    'clans.resources': t.nullable(resources),
    'clans.mechs': t.nullable(clansMechs),
    'clans.pilots': t.nullable(clansPilots),
    'clans.inventory': t.nullable(clansInventory),
    'clans.progress': t.nullable(progress),
    'clans.settings': t.nullable(clansSettings),
  },
});
