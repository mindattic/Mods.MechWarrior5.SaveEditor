---
layer: bible
status: living
---
# MW5 Save Editor — Project Bible

> Single source of truth for what the MW5 Save Editor IS, is NOT, and the rules that keep it coherent.
> `docs/overview.md` (the former README) says how to build and run it; this says how to think about it. The finish line lives in
> `docs/RELEASE.md`.

## 1. The one sentence {#M5SE-§1}
One standalone Windows program that safely edits MechWarrior 5: Mercenaries and MechWarrior 5: Clans saves
through one interface styled after the games' own HUDs.

## 2. The product promise {#M5SE-§2}
- **One app, two games.** The MERCENARIES and CLANS title-bar tabs switch editors; each keeps its own open save.
- **Your saves are safe.** An original game save is never overwritten; every edit is lossless or refused.
- **Follows your game.** Pictures, items, traits, career paths, fame ranks and limits come from the installed
  game's and enabled mods' own files, not from hand-kept lists.
- **Offline.** The program never connects to the internet. It reads saves and game/mod files and writes only
  saves and `settings.json`.
- **Published for players** on both NexusMods pages (Mercenaries mod 1677, Clans mod 70) and GitHub releases,
  as one small zip; the .NET 10 Desktop Runtime is a requirement `Install-Requirements.bat` installs.

## 3. What it is NOT {#M5SE-§3}
- Not a mod the game loads: it is a program the player runs.
- Not a cheat trainer or memory editor: it edits save files on disk only.
- Not online: no downloads, no telemetry, no update check. Sarna.net links open in the player's browser.
- Not per-mod code: mods are read generically; one mod's quirks go in an add-on pack (`addons/*.json`).
- Not a fork to push upstream: the `wmtorode` remote is the original upstream and is never pushed to.

## 4. Architecture canon {#M5SE-§4}
```
            MechWarrior5.SaveEditor.App (WPF, .NET 10)
                 |
            MechWarrior5.SaveEditor.Presentation (view models, UI
            strings; no WPF)
            ShellViewModel: MERCENARIES tab | CLANS tab
                 |                         |
   Mercs.SaveEditor.Core        Clans.SaveEditor.Core
   (Saves, Catalog, Game,       (Saves, Catalog, Game,
    Data, Addons)                Data)
                 \                         /
        shared/: MechWarrior5.Shared (Unreal save engine, pak/IoStore
        reading, editor stamp) + MechWarrior5.Shared.Ui (UI-neutral seams)
        + MechWarrior5.Shared.Wpf (theme, dialogs, images)
```
### 4.1 Projects
- `src/MechWarrior5.SaveEditor.App` — the WPF app: shell, Mercenaries views, `Clans/` pages, `Localization/`
  (the `{l:T}` markup extension), `Services/` (theme, secondary windows).
- `src/MechWarrior5.SaveEditor.Presentation` — UI strings (`Localization/`, six languages) and the shell, Start, Settings, Company,
  Mechs, Mech Lab, Inventory, Pilots and Factions view models, the Clans view models (`Clans/`), and the settings and
  seams they use (`Services/`, with the 'Mech pictures read from the games' files); no WPF, referenced by the app and the UiHost.
- `src/MechWarrior5.SaveEditor.UiHost` — the Electron app's headless host (M5SE-T230): `EditorHost` runs the view models on one
  `EditorThread`, publishes them as state slices (`Slices/`: `shell`, `dialog`, `mercs.*`, `clans.*`; a page's slice is null
  unless it is on screen) and maps each command to a host method (`Methods/`). Dialogs and the Mech Lab are slices the
  renderer answers; while one is open every other edit is refused as busy.
- `src/MechWarrior5.SaveEditor.Electron` — the Electron app (M5SE-T237), in progress: main starts the UiHost, handing it a save
  named on the command line; the renderer's typed hooks (`src/renderer/host.ts`) read the UiHost's own contract. `src/renderer/hud/` has the
  pieces both games' pages share: `HostDialogs` answers the `dialog` slice (anything but a chosen answer is Cancel),
  `CheckList` (the pilots page ticks pilots for batch edits, which WPF doesn't; the mechs and inventory pages' view models untick what a filter hides),
  `useTopModal` (a modal opened over another makes the one below inert, or their focus traps would fight),
  `MechArt` with its lightbox, the fields (`HudNumber` refuses anything but a whole number, as WPF does; the view
  model limits it; `HudSlider` sends its number once let go) and the button variants. The UiHost refuses a settings folder
  that is missing or isn't the game's (`SaveFolderProblem`, `GameFolderProblem`) before it is remembered. The close guard (`shell/exitCheck.ts`,
  `src/main/closeGuard.ts`) asks about unsaved changes before the window closes, and warns when the UiHost doesn't answer. The
  only web address it opens is `https://www.sarna.net` (`externalLinks` in `src/main/index.ts`, `hud/sarna.ts`). The
  Mech Lab (`pages/mercs/MechLab.tsx`) is a modal over the mechs page: the UiHost holds its changes until Apply. The kit
  is packed into `kit/` by MindAttic.Components' `electron/tools/publish-kit.ps1`.
- `src/MechWarrior5.Mercs.SaveEditor.Core`, `src/MechWarrior5.Clans.SaveEditor.Core` — per-game save logic.
- `shared/src/MechWarrior5.Shared`, `shared/src/MechWarrior5.Shared.Ui` (no WPF: async dialog, picture and settings
  seams), `shared/src/MechWarrior5.Shared.Wpf` — game-neutral code, folded in from the
  archived Mods.MechWarrior5.Shared repo (M5SE-T90); split back out with `git subtree split --prefix shared`.
- `tests/` and `shared/tests/` — NUnit tests, including a headless RenderTargetBitmap UI harness.
- `tools/package.ps1` (release zip, signs the exe when a certificate is set), `tools/virustotal-check.ps1`,
  `tools/nexus-description.ps1`, `tools/AddonPack`, `tools/CatalogCheck`.

### 4.2 Domain model
Save (GVAS / Clans archive), save index (`Campaign.json`, `UserSaveMetaData`), 'Mech, loadout, pilot, trait,
item, company, faction standing, career path, add-on pack, compatibility report, editor stamp.

### 4.3 Key services
Save parse and lossless re-serialise; save index registration; pak and IoStore reading (Clans via an Oodle DLL
already on the PC); mod scan in game load order; add-on pack application; compatibility report.

## 5. The Laws {#M5SE-§5}
Inherits `MindAttic.HouseRules.md` by reference.
1. **Never overwrite an original save.** Only stamped editor saves are updated in place, with a `.bak`. {#M5SE-LAW-1}
2. **Lossless or nothing.** A save that doesn't re-serialise byte for byte is refused; every write is read back
   and swapped in through a temp file. {#M5SE-LAW-2}
3. **No network in the exe.** Nothing is downloaded or bundled from third parties (no Oodle DLL either). The one
   exception is outside the exe: `Install-Requirements.bat`, when the player runs it, installs Microsoft's .NET 10
   Desktop Runtime through winget if it is missing (M5SE-T284). {#M5SE-LAW-3}
4. **Read the game, don't hard-code it.** Game and mod data come from their files; a built-in list is only a
   fallback. {#M5SE-LAW-4}
5. **One package, both pages.** Every release is one zip, byte for byte the same on GitHub and both NexusMods
   pages, holding exactly one exe. {#M5SE-LAW-5}
6. **Whole-number versions.** Each release bumps the major (`Directory.Build.props`). {#M5SE-LAW-6}
7. **Work on copies of real saves** when testing; never on the live save folders. {#M5SE-LAW-7}

## 6. Verified state {#M5SE-§6}
8.0.0 is the version in `Directory.Build.props` (the 7.0.0 editor with current docs and optional exe signing);
7.0.0 is the last GitHub release (e2e9136); 6.0.0 is the last version published to both NexusMods pages
(b2da639, `.publish-state.json`). Details in `docs/RELEASE.md` §6.

## 7. Active frontier {#M5SE-§7}
`docs/RELEASE.md`: milestone MS-31, 8.0.0 on both NexusMods pages and proven in both games.

## 8. Quality bar {#M5SE-§8}
A feature is done when it builds clean (warnings are errors), works for both games where it applies, is
translated in all six languages, is checked by an off-screen render on a copy of a real save, and is in the
changelog in `docs/overview.md` and the user guide.

## 9. Glossary {#M5SE-§9}
- **Stamp** — the `Mech5SaveEditorStamp` property marking a save the editor wrote.
- **Add-on pack** — a JSON file in `Addons` carrying one mod's corrections, active only while that mod is.
- **Oodle** — Epic's compression library; Clans stores its pictures Oodle-compressed.
- **IoStore** — Unreal Engine 5's container format used by Clans.
- **Quarantine** — NexusMods holding a file for review (ticket 278393).
