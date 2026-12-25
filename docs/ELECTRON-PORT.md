---
layer: port
status: living
ticket: M5SE-T291
---
# Electron port: callers, windows and ids

The caller inventory that section 6 of the Electron standard (`MindAttic.Agency/docs/ELECTRON-STANDARD.md`) asks
for. Taken on 2026-12-25 at `e5d8df8`, after the Electron app, its release step and the switch of the local
default to it (M5SE-T280) landed. The page-by-page
comparison is [ELECTRON_PARITY.md](ELECTRON_PARITY.md).

Searched: the git repos under `D:\Projects\MindAttic` (`git grep`, tracked and untracked files; ignored files, SQL,
JSONL and logs were left out), the shortcuts in `R:\Apps`, the Start menu and the desktop, the scheduled tasks,
`HKCU\Software\Classes`, Auto.GamePlay's TourGroup, MindAttic.Scheduler's `jobs.json` and the MindAttic folders in
`%APPDATA%`. `D:\Projects\GunGreenEyes` was not searched.

The WPF exe is `MW5SaveEditor.exe` (`src/MechWarrior5.SaveEditor.App/MechWarrior5.SaveEditor.App.csproj:9`). The
Electron exe is `MechWarrior5.SaveEditor.Electron.exe` (`src/MechWarrior5.SaveEditor.Electron/mindattic-electron.config.js:29`),
with `resources\backend\MechWarrior5.SaveEditor.UiHost.exe` as its backend. A release installs it in an `Electron`
folder beside the WPF exe, and it is the local default: `run.ps1`'s Run and the shortcuts open it.

Each entry is **kept** (the UiHost, Core or the kit keeps it), **repointed** (a ticket changes the caller) or
**shimmed**. **Nothing is shimmed today.** A forwarder `MW5SaveEditor.exe` would only matter for players'
own shortcuts once the WPF exe is gone; that is part of the decision in M5SE-T305.

## Not covered by the Electron app

| Old name or behaviour | Ticket |
|---|---|
| Opening a save while the app runs: the second launch only focuses the window and drops the path | M5SE-T295 |
| The exe name `MW5SaveEditor.exe` in the NexusMods and GitHub package, its installer script and the player docs | M5SE-T305 |
| `settings.json` and the `Addons` folder beside `MW5SaveEditor.exe` | M5SE-T306 |
| MindAttic.Showcase starting `MW5SaveEditor.exe` | M5SE-T307 |
| The WPF editor kept as fallback in `run.ps1` and under `W` in the installed `run.bat` | M5SE-T292 |
| Two tooltips | M5SE-T303 |
| Several windows at once: the Electron app is single-instance | A listed difference in ELECTRON_PARITY.md |

The kit's `--tour` sets `MINDATTIC_TOUR=1`, but the UiHost does not read it, so there is no safe demo state. The WPF
app has no `--tour` and the TourGroup has no entry for it, so no caller needs it today.

## 1. Programs and files that name the exe or project

### Outside this repo

| Caller | Where | What it does | Mark |
|---|---|---|---|
| MindAttic.Showcase | `MindAttic.Showcase/catalog.json:56` | starts `MW5SaveEditor.exe`, marked `inPlace` | Repointed: M5SE-T307. Filed in this repo, because Showcase has no ticket log yet |
| `R:\Apps\MindAttic Apps\Mods.MechWarrior5.SaveEditor.lnk` | built by `mindattic-agent-standard/shared/refresh-shortcuts.ps1` | opens `R:\Apps\Mods.MechWarrior5.SaveEditor\MW5SaveEditor.exe` | Repointed by M5SE-T280: it follows `run.ps1`'s `ReleaseExe` once redeployed and refreshed |
| `MW5 Save Editor.lnk` on the desktop and in the Start menu's `MindAttic` folder | `tools/deploy.ps1:156`-`160`, `:245`-`246` | open the install folder's `run.bat` | Repointed by M5SE-T280: `[1] Run` opens the Electron app |

Auto.GamePlay's TourGroup, MindAttic.Scheduler's jobs, the scheduled tasks and `HKCU\Software\Classes` do not name
the app. Other repos name it only in docs, catalogues and site data (repo name or title, no exe).

### In this repo

| Caller | Where | What it does | Mark |
|---|---|---|---|
| Run menu | `run.ps1:66`-`70`, `:102`-`106` | `ReleaseExe` is the Electron app; `Exe` (`MW5SaveEditor.exe`) is the fallback while it isn't installed | Default repointed by M5SE-T280; the fallback goes with M5SE-T292 |
| Deploy | `tools/deploy.ps1:34`, `:57`, `:205`, `:214` | publishes the WPF project, `run.bat` keeps it as fallback and under `W`, asks open editors to close | Already builds, starts and closes the Electron app (`:58`, `:210`, `:214`, `:255`); the WPF lines go with M5SE-T292 |
| Release package | `tools/package.ps1:35`, `:53`; `nexus.json:2`-`5` | builds the zip from the WPF project; it must hold only `MW5SaveEditor.exe` | Repointed: M5SE-T305 |
| Player installer | `tools/package/Install-Requirements.bat:47` | starts `MW5SaveEditor.exe` | Repointed: M5SE-T305 |
| Publish workflow | `.github/workflows/publish.yml:45` | fetches `MechWarrior5.SaveEditor-<version>.zip` | Kept while the zip keeps its name |
| Player docs | `docs/USER_GUIDE.md:21`, `docs/overview.md:34`, `:161`, `docs/ADDONS.md:10`, `.github/brochure.json:12` | name the exe | Repointed: M5SE-T305 |
| Developer docs | `AGENTS.md:9`, `docs/BIBLE.md:34`, `:49`, `docs/overview.md:154`-`161` | name the WPF project | Repointed: M5SE-T292 |
| Solution | `MechWarrior5.SaveEditor.sln:16`, `:18` | the App and Shared.Wpf projects | Repointed: M5SE-T292 |
| Headless tests | `tests/MechWarrior5.SaveEditor.Headless.Tests/MechWarrior5.SaveEditor.Headless.Tests.csproj:36`; `UiHeadlessTests.cs:183`; `UiFeatureTests.cs:392` | build and drive the WPF app and read its XAML | Repointed: M5SE-T292. The same project also holds save-logic tests that must be kept |

## 2. Switches

The WPF app has no `--` switches.

| Argument | Where | Caller | Mark |
|---|---|---|---|
| First argument that is an existing file: the save to open | `src/MechWarrior5.SaveEditor.App/App.xaml.cs:47` | no program found; a player can drop a save on the exe | Kept on first launch (`src/MechWarrior5.SaveEditor.Electron/src/main/index.ts:6`, `:23`; `src/MechWarrior5.SaveEditor.UiHost/EditorHost.cs:42`). Second launch: M5SE-T295 |

## 3. Pipes, mutexes, protocol, app bus and other names

- **Named pipes, mutexes, `x://` protocol, app-bus source names:** the WPF app has none. The Electron app adds the
  kit's single-instance lock and the UiHost's `SingleInstance` (`src/MechWarrior5.SaveEditor.UiHost/Program.cs:9`).

| Name | Where | Mark |
|---|---|---|
| `settings.json` beside the exe (language, theme, folders, Oodle path) | `shared/src/MechWarrior5.Shared.Ui/Services/JsonSettings.cs:16` | **Not carried over:** the UiHost's copy is in `Electron\resources\backend`. M5SE-T306 |
| `Addons` folder beside the exe | `src/MechWarrior5.SaveEditor.Presentation/ViewModels/MainViewModel.cs:36` | Shipped packs are copied (`tools/publish-electron.ps1`); **packs a player added are not.** M5SE-T306 |
| Game save folders, `.bak` files, the editor stamp | the Core projects | Kept: same code |
| Window title with the open save's name | `ViewModels/MainViewModel.cs:235` (Presentation) | Kept: `src/MechWarrior5.SaveEditor.Electron/src/renderer/shell/EditorWindow.tsx:28` |
| `https://www.sarna.net` links | `shared/src/MechWarrior5.Shared.Ui/Services/SarnaLink.cs:26` | Kept: `src/main/index.ts:15` (Electron) |
| Process name `MW5SaveEditor` | `tools/deploy.ps1:214` | Repointed: M5SE-T292 |
| Assembly identity `MindAttic.MW5SaveEditor` | `src/MechWarrior5.SaveEditor.App/app.manifest:3` | Goes with the WPF app; nothing found reads it |

## 4. Windows and views

| Window | Size | Minimum |
|---|---|---|
| `MainWindow`, custom title bar, centred | 1440 x 900 | 1100 x 680 |
| `LoadoutEditorWindow` (Mech Lab), modal | 1080 x 800 | 900 x 600 |
| `MessageDialog` (Shared.Wpf), modal | 560 wide, height to content up to 720 | - |

For `createApp({ window })`: `width: 1440, height: 900, minWidth: 1100, minHeight: 680`, already set at
`src/MechWarrior5.SaveEditor.Electron/src/main/index.ts:13`.

XAML lines, all ported (see ELECTRON_PARITY.md). Under `src/MechWarrior5.SaveEditor.App/`:

| View | Lines | View | Lines |
|---|---|---|---|
| `MainWindow` | 68 | `Clans/Views/ClansShell` | 130 |
| `Views/MercsShell` | 142 | `Clans/Views/ClansStartView` | 68 |
| `Views/StartView` | 164 | `Clans/Views/ClansResourcesView` | 100 |
| `Views/CompanyView` | 238 | `Clans/Views/ClansMechsView` | 118 |
| `Views/MechsView` | 300 | `Clans/Views/ClansPilotsView` | 94 |
| `Views/LoadoutEditorWindow` | 344 | `Clans/Views/ClansInventoryView` | 98 |
| `Views/PilotsView` | 255 | `Clans/Views/ClansProgressView` | 66 |
| `Views/InventoryView` | 163 | `Clans/Views/ClansSettingsView` | 88 |
| `Views/FactionsView` | 81 | `App.xaml` (resources, not a view) | 36 |
| `Views/SettingsView` | 176 | | |

Under `shared/src/MechWarrior5.Shared.Wpf/`: `Controls/MechArtLightbox` 26, `Dialogs/MessageDialog` 63, and the
themes `Theme/Controls` 581, `Base` 26, `MechWarrior5Theme` 14, `Palette.Mercs` 73, `Palette.Clans` 73.

That is 20 windows and views, 2782 lines, plus 803 lines of theme and 36 of `App.xaml`.

## 5. Who else uses the shared projects

`shared/` is no longer a subtree: it is ordinary projects of this repo (M5SE-T90), and the old
`Mods.MechWarrior5.Shared` repo is archived. No project outside this repo references `MechWarrior5.Shared.Wpf` or
the other shared projects. Inside it, `Shared.Wpf` is used by the WPF app, and by the headless tests through it.

The Electron app reads the Rajdhani fonts from `shared/src/MechWarrior5.Shared.Wpf/Assets/Fonts`
(`src/renderer/theme/fonts.css:6`-`21`, `mindattic-electron.config.js`). **Move the fonts and `OFL.txt` before
`Shared.Wpf` is deleted** (M5SE-T292), and update `THIRD-PARTY-NOTICES.md:60`.

## 6. `x:Name` and `AutomationId`

No TourGroup stop, test or doc names an element of this app by `x:Name` or `AutomationId`, and the XAML sets no
`AutomationId`. So there are no ids the Electron DOM has to keep. The `x:Name`s in the XAML (`Root`, `Saves`,
`NegativeHalf`, `PositiveHalf`, template parts) are WPF internals.
