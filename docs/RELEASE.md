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

## 2. The milestone: MW5 Save Editor 8.0.0 on NexusMods {#milestone}
- **Milestone:** MS-31, "8.0.0 live on both NexusMods pages, proven in both games" (it was 7.0.0 until 2026-12-10:
  the owner moved the NexusMods release to 8.0.0, the same editor with current docs and an exe that can be signed,
  M5SE-T283)
- **Published means:** the 8.0.0 zip (`MechWarrior5.SaveEditor-8.0.0.zip`, one exe) is the main file on both
  NexusMods pages, [Mercenaries mod 1677](https://www.nexusmods.com/mechwarrior5mercenaries/mods/1677) and
  [Clans mod 70](https://www.nexusmods.com/mechwarrior5clans/mods/70), byte for byte the GitHub release, out of
  quarantine; the Nexus page itself is made by hand, then `/publish` uploads.
- **The natural stopping point:** the editor already covers both games (seven releases, three bughunt sweeps,
  Mercenaries mod support with add-on packs, Clans pictures, pilots and compatibility report). 7.0.0 is
  released on GitHub only, because NexusMods ticket 278393 (quarantine review) is open. Clearing that review,
  putting 8.0.0 on both pages and confirming in each game that edited saves load is the point where the mod is
  published and working for both games. After that it changes only for real bugs or a new game patch.

## 3. Done when (acceptance checks)
1. build — `MechWarrior5.SaveEditor.sln` builds clean on main and `tools/package.ps1` produces a one-exe zip.
2. exists — `.publish-state.json` records 8.0.0 as the last published version (both NexusMods pages).
3. signoff — the owner confirms both NexusMods pages serve 8.0.0, out of quarantine.
4. signoff — an editor-written save loads in each game (Mercenaries and Clans).

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | M5SE-T166 NexusMods 7.0.0 release (now 8.0.0) | 8.0.0 out of quarantine and the main file on both pages | M5SE-T167 Quarantine clearance (990; task M5SE-T172), M5SE-T168 7.0.0 on both pages (980; tasks M5SE-T173, M5SE-T174) |
| 800 | M5SE-T169 In-game verification | Edited saves proven to load in each game | M5SE-T170 Clans saves in game (890; tasks M5SE-T77, M5SE-T175), M5SE-T171 Mercenaries saves in game (880; task M5SE-T176) |

Outside this tree: M5SE-T163 and M5SE-T164 (deploy to the Release folder, <Release folder>\Mods.MechWarrior5.SaveEditor, then remove the C:\Apps copy) stay under the cross-repo epic MAT-T256, Unify app deploys on R:.

**After this milestone** (`docs/SPEC.md` §7): MS-146 "9.0.0: Clans mod parity", epic M5SE-T206 (700) with
M5SE-T177 Clans mod parity (790: M5SE-T158 Clans mod reader, then M5SE-T160 Clans add-on packs) and M5SE-T207 9.0.0
polish and release (780; its tickets were named for 8.0.0 before the renumbering). It is the finished product.

The whole product, built and unbuilt, is in `docs/SPEC.md`; its permanent rejections are in its §2.2.

## 5. Out of scope (not before this milestone)
A new request that lands here is filed `proposed`, never approved automatically.
- Clans mod stat reading and Clans add-on packs — wanted (owner, 2026-11-17) and scheduled as the next milestone,
  MS-146 (9.0.0), not part of 8.0.0: reading Clans' unversioned IoStore data is a large new subsystem and the 7.0.0
  release must not wait on it.
- Removing the archived Mods.MechWarrior5.Shared rows from the ticket DB — rows are never deleted.

Never in the product (moved to `docs/SPEC.md` §2.2): chain fire, the quest log and active-bay moves; changing chassis;
Pilot Overhaul-specific skill-cap code; reading Clans art from uncompressed IoStore blocks; research spikes and
open-ended bughunt sweeps.

## 6. Current verified state
- 8.0.0 (M5SE-T283): docs brought in line with the code; `tools/package.ps1` signs the exe when a certificate is
  set and `tools/virustotal-check.ps1` checks the zip by hash (M5SE-T282). The editor code is unchanged from 7.0.0.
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
- 2026-11-30 — MAT-T360 consolidation: 17 open → done 0, superseded 0, wont-do 0, kept 17; spec: built 41, active 6,
  next milestones 5 stories (MS-146). Clans mod parity (M5SE-T177) moved from the 7.0.0 epic to its own epic
  M5SE-T206 in MS-146, so this charter and the reopened tickets now agree (MAT-T387).
- 2026-12-10 — the owner moved the NexusMods release to 8.0.0 (docs pass, optional exe signing; M5SE-T283) and
  Clans mod parity to 9.0.0. A Python/HTML port to avoid shipping an exe was considered and declined (M5SE-T282).
