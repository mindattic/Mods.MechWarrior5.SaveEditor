---
layer: release
status: living
---
# Mods.MechWarrior5.SaveEditor — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
MW5 Save Editor: one standalone Windows program that safely edits MechWarrior 5: Mercenaries and MechWarrior 5:
Clans saves through one HUD-styled interface, for players who download it from NexusMods or GitHub.

## 2. The milestone: MW5 Save Editor 7.0.0 on NexusMods {#milestone}
- **Milestone:** MS-31, "7.0.0 live on both NexusMods pages, proven in both games"
- **Published means:** the 7.0.0 zip (`MechWarrior5.SaveEditor-7.0.0.zip`, one exe) is the main file on both
  NexusMods pages, [Mercenaries mod 1677](https://www.nexusmods.com/mechwarrior5mercenaries/mods/1677) and
  [Clans mod 70](https://www.nexusmods.com/mechwarrior5clans/mods/70), byte for byte the GitHub release, out of
  quarantine; the Nexus page itself is made by hand, then `/publish` uploads.
- **The natural stopping point:** the editor already covers both games (seven releases, three bughunt sweeps,
  Mercenaries mod support with add-on packs, Clans pictures, pilots and compatibility report). 7.0.0 is
  released on GitHub only, because NexusMods ticket 278393 (quarantine review) is open. Clearing that review,
  putting 7.0.0 on both pages and confirming in each game that edited saves load is the point where the mod is
  published and working for both games. After that it changes only for real bugs or a new game patch.

## 3. Done when (acceptance checks)
1. build — `MechWarrior5.SaveEditor.sln` builds clean on main and `tools/package.ps1` produces a one-exe zip.
2. exists — `.publish-state.json` records 7.0.0 as the last published version (both NexusMods pages).
3. signoff — the owner confirms both NexusMods pages serve 7.0.0, out of quarantine.
4. signoff — an editor-written save loads in each game (Mercenaries and Clans).

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | M5SE-T166 NexusMods 7.0.0 release | 7.0.0 out of quarantine and the main file on both pages | M5SE-T167 Quarantine clearance (990; task M5SE-T172), M5SE-T168 7.0.0 on both pages (980; tasks M5SE-T173, M5SE-T174) |
| 800 | M5SE-T169 In-game verification | Edited saves proven to load in each game | M5SE-T170 Clans saves in game (890; tasks M5SE-T77, M5SE-T175), M5SE-T171 Mercenaries saves in game (880; task M5SE-T176) |

Outside this tree: M5SE-T163 and M5SE-T164 (deploy to R:\MindAttic\Apps, then remove the C:\Apps copy) stay under the cross-repo epic MAT-T256, Unify app deploys on R:.

## 5. Out of scope (not before this milestone)
A new request that lands here is filed `proposed`, never approved automatically.
- Clans mod stat reading (items, 'Mechs and ranges from IoStore unversioned data) and Clans add-on packs — Clans
  mods are already recognised and traced in the compatibility report; reading their stats is a large new
  subsystem, documented as a limit in the README.
- The rest of the "parity with JJ's editor" list: chain fire, the quest log and moving 'Mechs in or out of the
  active bay — their save layouts can't be verified without a sample, and the game does them itself (M5SE-T121
  notes). Changing chassis / borrowing hardpoints was skipped by design.
- Pilot Overhaul skill-cap support — dropped by the owner on 2026-11-10 (M5SE-T111).
- Research spikes with no user-facing bug behind them (pak non-encoded index entries, Clans SaveDate timezone,
  a Clans Save As).
- Open-ended bughunt sweeps — three were done (M5SE-T141/T142, T147, T148); real bugs are filed one by one.
- Reading Clans art straight from uncompressed IoStore blocks — superseded by the Oodle-DLL route.
- Removing the archived Mods.MechWarrior5.Shared rows from the ticket DB — rows are never deleted.

## 6. Current verified state
- 7.0.0 released on GitHub (e2e9136, tag v7.0.0): one-exe package (83f47ad), third bughunt sweep (478d486).
- 6.0.0 published to both NexusMods pages (b2da639, `.publish-state.json`); Clans Pilots page (9656c6e).
- Mercenaries mod support: enabled mods read from their own files (ef281e3), add-on packs and compatibility
  report (811b7c6); career paths, ammo pairing, hire options, Arena fame (410508b, 9cf07b2, 53e8d2e, c799d13).
- Clans: pictures from the Clans files via an Oodle DLL already on the PC, Mercenaries art as fallback (c862353);
  Honor ladder from game data (a8fab90); compatibility report naming installed Clans mods (60bff8e).
- No network access in the exe (b1c2c87); Sarna.net links open in the player's browser only (6f12db7).

## 7. Decision record
- 2026-11-27 — charter drafted from README/AGENTS/docs/tickets; Legion vote: Approve, 9/9 voters, plurality quorum reached, consensus 1.0; no dissent.
- Triage: 24 open (excluding this triage job, M5SE-T165) → done 7 (M5SE-T10, T131, T152, T153, T155, T156, T159; containers T119, T121, T122 rolled up), duplicate 0, wont-do 11 (M5SE-T91, T111, T143, T144, T145, T151, T154, T157, T158, T160, T162), kept 1 (M5SE-T77), left in the MAT-T256 tree 2 (M5SE-T163, T164); 5 new tasks (M5SE-T172..T176).
