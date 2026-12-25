# Mods.MechWarrior5.SaveEditor

Read [`../AGENTS.md`](../AGENTS.md) and the shared `mindattic-agent-standard/` first. Project-specific
context only:

- **Names.** Repo, local folder and ticket key are all `Mods.MechWarrior5.SaveEditor` (ticket code `M5SE`;
  renamed from `MW5-SaveEditor` on 2026-11-09, old IDs still resolve). Never push to the `wmtorode`
  remote: it is the original upstream.
- **One app, two games.** `src/MechWarrior5.SaveEditor.App` hosts a Mercenaries shell and a Clans shell,
  switched by the title-bar game tabs (`ShellViewModel`).
  - Mercenaries logic: `src/MechWarrior5.Mercs.SaveEditor.Core`.
  - Clans logic: `src/MechWarrior5.Clans.SaveEditor.Core`.
  - Clans pages: `src/MechWarrior5.SaveEditor.App/Clans/`; their view models:
    `src/MechWarrior5.SaveEditor.Presentation/Clans/` (no WPF).
  - Electron host: `src/MechWarrior5.SaveEditor.UiHost` serves the same view models over the Electron Bridge. A new
    command or page property needs its host method (`Methods/`) or slice field (`Slices/`) there too.
    `Methods/EditorMethods` implements the generated interface, so the build fails while a method or parameter differs
    from the contract; take parameters apart with the `switch` that names each field (M5SE-T294).
    Add it to `contract/mw5saveeditor.contract.ts` first and run `npm install && npm run build` in `contract/`, which
    typechecks it and regenerates the C# records and names in `contract/Generated/` that both folders use.
  - Electron app: `src/MechWarrior5.SaveEditor.Electron`. Run `npm install` and `npm run build` (typecheck and bundle) there;
    `npm run dev` runs it against the UiHost's Debug build, so build the solution first.
    Every edit a page sends goes through `useHostCommand` (`src/renderer/host.ts`), which keeps them in order: a save must not
    overtake the edit before it. No close may skip the unsaved-changes question: `shell/CloseGuard.tsx` asks the UiHost, and
    `src/main/closeGuard.ts` stops whatever the page hasn't confirmed (M5SE-T272).
- **Shared code.** Game-neutral code (the Unreal save engine, pak reading, the editor stamp, and the WPF
  theme, dialogs and image service) lives in `shared/` as ordinary projects of this repo: edit, ticket
  (`M5SE`) and commit it like the rest. It used to be a git subtree of `mindattic/Mods.MechWarrior5.Shared`
  (ticket code `MM5S`); that repo was folded in and archived on 2026-11-10 because this app was its only
  user (M5SE-T90). There is no subtree to pull or push. If a second MechWarrior tool ever needs it, split
  it back out with `git subtree split --prefix shared`.
- **Saves are sacred.** Never overwrite an unstamped (original) game save. Always work on copies of
  real saves:
  - Mercenaries: `%LOCALAPPDATA%\MW5Mercs\Saved\SaveGames`.
  - Clans: `%LOCALAPPDATA%\MW5Clans\Saved\SaveGames`.
- **Verification.** This CLI has no desktop, so check UI by rendering pages offscreen with a
  RenderTargetBitmap harness.

## Publishing (`/publish`)

`nexus.json` is a third kind of publish config, beside the RogueTrader and GTFO ones. It has **one
package and two NexusMods pages** (`targets`): MechWarrior 5: Mercenaries (mod 1677) and MechWarrior 5:
Clans (mod 70). Every release goes to both.

1. **Build:** `powershell -File tools/package.ps1` (Windows PowerShell 5.1 or `pwsh`; it writes the zip itself, the same
   under both) publishes with the **Production** profile
   (`src/MechWarrior5.SaveEditor.App/Properties/PublishProfiles/Production.pubxml`: Release, win-x64, framework-dependent,
   so no bundled .NET runtime and a zip of about 1.4 MB, M5SE-T284) as a folder (`MW5SaveEditor.exe` beside its own
   DLLs, not single-file: that tripped antivirus heuristics, M5SE-T126), plus `tools/package/Install-Requirements.bat`
   (installs the .NET 10 Desktop Runtime with winget when missing), to `obj/package/MW5SaveEditor/`, with an `Addons` folder holding the JSON packs from `addons/`, and zips it to
   `dist/MechWarrior5.SaveEditor-<version>.zip`. That staged folder is the payload to hash. It holds exactly one exe: the script strips the
   runtime's `createdump.exe` (only a self-contained build has it) and the `WebView2Loader.dll` strays (NexusMods quarantine review, M5SE-T149) and fails if any other
   exe appears. It Authenticode-signs the exe when `MW5_SIGN_CERT_THUMBPRINT` (a cert in the user's store) or
   `MW5_SIGN_PFX` + `MW5_SIGN_PFX_PASSWORD` is set, and warns that it ships unsigned otherwise (M5SE-T282). Before the
   release goes up, `powershell -File tools/virustotal-check.ps1` (needs `VT_API_KEY`) looks the zip and its exe up on
   VirusTotal by hash only, never uploading, and exits 1 if any engine flags them.
2. **Hash:** the payload has no per-publish files, so pass no `-ExcludeNames`.
3. **Version:** the canonical version is `<Version>` in `Directory.Build.props`. Whole-number versions only,
   like every MindAttic app: each release bumps the major (1.0.0, 2.0.0, 3.0.0...), never a minor or patch.
   The owner lifted the 1.0.0 hold on 2026-11-10 and set 2.0.0 for the UI rewrite release.
4. **Changelog:** keep the `## Changelog` section in `docs/overview.md` (the former README; `README.md` is a wiki
   pointer), newest first. `tools/nexus-description.ps1` copies it into the NexusMods description on every build.
5. **Release:** cut a GitHub release with the zip attached. `.github/workflows/publish.yml` then downloads that
   release's own zip (`MechWarrior5.SaveEditor-<version>.zip`, fetched from the GitHub release so the bytes and SHA-256
   match) and uploads it as the main file to every target, using `NEXUSMODS_API_KEY`. There is no pointer zip any more
   (`tools/nexus-pointer.html` was deleted for 3.0.0, after the quarantine review asked for the working program on the
   pages). On each page the "Mod manager download" button is removed and a GitHub mirror points at `releases/latest`
   (both set by hand). The program never goes online; `tools/AddonPack` (a developer tool, not shipped) regenerates the
   packs in `addons/` from mods' files.
6. **Local install:** after the release lands, run `pwsh run.ps1 -Republish` from the repo root to build and
   install the just-released commit to `<Release folder>\Mods.MechWarrior5.SaveEditor` (R:\Apps here) (its own single-file build,
   separate from the NexusMods package in step 1) and refresh its Desktop/Start-menu shortcuts, so the owner's
   local copy always matches the latest published version. It fetches `origin` itself, so push the release
   commit/tag before running it.

While any target's `fileId` is `0`, stop and say which page still needs its first file uploaded by
hand. Then put that file's upload-API **File ID** in `fileId`: on the page, Manage files, the file's menu,
**Advanced**, then the **File ID** under **API** (e.g. Clans 8353350), and the **Unique Mod ID** beside it in `modUid` (e.g. Clans
29785598197830): the changelog step needs it. The key in `NEXUSMODS_API_KEY` must be the
**MindAttic** NexusMods account's (it owns both pages); the `nexus-files` workflow prints which account a key is. It is neither the per-page
`file_id` nor the `uid` that the v1 files.json lists (the read-only `nexus-files` workflow shows those); both are
rejected by the upload API.
