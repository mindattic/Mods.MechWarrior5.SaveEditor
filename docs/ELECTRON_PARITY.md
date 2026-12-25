# Electron parity check: WPF app and Electron app

Checked 2026-12-25 for M5SE-T278, from commit `2ee1796`. Both apps were built from that commit and run on this PC.

**Result:** every page and dialog of both games is in the Electron app. One small gap was found (two tooltips,
M5SE-T303). Some items could only be read in code; [the list is at the end](#still-to-be-seen).

## How it was run

- A few saves of each game were copied into a scratch profile. Both apps were started with `USERPROFILE`, `APPDATA`
  and `LOCALAPPDATA` pointing at it, from scratch builds with their own `settings.json`, and Electron with its own
  `--user-data-dir`.
- Before the first click, each app showed the scratch save folder on screen (Mercenaries and Clans start pages, and the
  Clans settings page).
- The real save folders of both games had the same file list, sizes, dates and SHA-256 hashes before and after.
- MechWarrior 5: Mercenaries is installed on this PC. MechWarrior 5: Clans was not found.

**seen** means it was watched in the running app. **code** means it was only read in the source.

## Shell

| Item | WPF | Electron | Notes |
| --- | --- | --- | --- |
| Game tabs; each game keeps its own open save | seen | seen | |
| Title bar: save name, unsaved mark, window buttons | seen | seen | |
| Window title with `*` and the save name | code | seen | |
| Sidebar: pages, save name box, Save, Save As, Open, Campaigns | seen | seen | WPF clips "CAMPAIGNS" in the Clans sidebar; Electron does not |
| Status line | seen | seen | |
| Tooltips | code | code | Every WPF string is used except the two in M5SE-T303. The game tabs' tooltip was seen in Electron |
| Ctrl+S | seen | seen | |
| Ctrl+O, Ctrl+Shift+S | code | code | They open the system's file dialogs |
| Every WPF command has a UiHost method | | code | Compared by name |

## Mercenaries

| Page or dialog | WPF | Electron | Notes |
| --- | --- | --- | --- |
| Start: campaigns, saves, Enter opens | seen | seen | |
| Start: no campaigns found | code | code | |
| Opening a save lands on Mechs | seen | seen | |
| Company | seen | seen | |
| Mechs: hangar, requisition, filters, buttons | seen | seen | |
| Mech Lab: weapons and groups, Esc cancels | seen | seen | |
| Mech Lab: equipment, armor, traits, import, export, stock, max armor | code | code | The known loadout question is M5SE-T299 |
| Inventory | seen | seen | |
| Pilots | seen | seen | |
| Factions | seen | seen | |
| Settings: interface, game data, add-ons, limits, compatibility | seen | seen | |
| Settings: change language, game folder, rescan, add-ons off | code | code | |
| Export and import company | code | code | |

## Clans

| Page or dialog | WPF | Electron | Notes |
| --- | --- | --- | --- |
| Start: saves and Open | seen | seen | |
| Start: no saves found | code | code | |
| Resources | seen | seen | |
| Mechs: filter, list, buttons | seen | seen | |
| Mechs: remove asks first | code | seen | Cancelled with Esc |
| Mechs: repair, duplicate, rename | code | code | |
| Pilots | seen | seen | |
| Inventory and requisition | seen | seen | |
| Progress | seen | seen | |
| Settings: save folder, 'Mech art, compatibility, safety | seen | seen | |
| Settings: a missing folder, or one with no Clans saves, is refused | code | seen | See the differences below |
| Settings: Choose Oodle DLL shows new pictures without a restart (M5SE-T268) | code | code | See below |

## Behavior

| Item | WPF | Electron | Notes |
| --- | --- | --- | --- |
| Unsaved changes: leaving the save asks Discard, Cancel, Save | seen | seen | |
| Unsaved changes: closing the window asks | seen | seen | |
| Esc cancels a question | seen | seen | |
| Saving an original game save writes a new save | code | seen | Both games |
| Saving an editor's save updates it and keeps `.bak` | seen (Mercenaries) | code | |
| The load-menu index is backed up to `.bak` | code | seen | Both games |
| Undo of a batch edit | code | seen | Neither app has one. Ctrl+Z does nothing; Discard or reopening drops the edits |
| Lists: click ticks, Space toggles, Ctrl+A ticks all shown | code | seen | |
| Lists: Shift+click ticks a range | code | code | |
| 'Mech pictures in lists and the large view, Esc closes it | seen | seen | |
| Clans 'Mechs show the Mercenaries picture when Clans isn't installed | seen | seen | |
| A save that can't be opened shows the reason | code | code | |
| An unexpected error shows a dialog and leaves the save alone | code | code | |

**Oodle DLL.** Both apps run the same view model, which starts the picture search again. The Electron settings page
then drops the pictures it kept, each time the art status changes and each time the page is opened
(`ClansSettingsPage.tsx`), so the other pages ask again. This needs Clans installed to be seen.

## Deliberate differences

| Electron | WPF | Reason |
| --- | --- | --- |
| A question opens with Cancel focused, so a stray Enter cancels | Enter presses the primary button (Save, Remove) | A stray key must not save, discard or remove (`MessageDialog.tsx`) |
| A save or game folder that can't be used is refused with the reason | The Clans save folder box takes any text | M5SE-T248 |
| Pilots have tick boxes, with Heal and Max skill caps for the ticked ones | Heal and Max for one pilot or all | M5SE-T259 |
| Lists have a heading row with a select-all box; Mercenaries requisition shows how many are listed | Some lists have neither | One shared check list and page layout |
| The Mech Lab is a box inside the window | A window of its own | The Electron app has one window |
| One instance at a time | Several can run | The UiHost is single-instance. A second launch opening its save is M5SE-T295 |

## Gaps

| Ticket | Gap |
| --- | --- |
| M5SE-T303 | No "Click to enlarge" tooltip on 'Mech pictures; the requisition select-all box doesn't mention Ctrl+A |
| M5SE-T304 | Cleanup, not a parity gap: `pages/PagePlaceholder.tsx` is unused |

Already filed before this check: M5SE-T295 (second launch), M5SE-T299 (Mech Lab slots and weapon groups).

## Still to be seen

- Choosing an Oodle DLL, on a PC with MechWarrior 5: Clans installed.
- Everything that opens a system file or folder dialog: Browse, Open, Save As, export, import, choose a folder or DLL.
- The other rows marked **code** above.
