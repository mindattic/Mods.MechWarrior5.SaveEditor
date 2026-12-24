import { createApp } from "@mindattic/electron-main";
import { guardUnsavedChanges } from "./closeGuard";
import { savePath } from "./savePath";

// Unpackaged, the first argument is this app's folder, which is not a file.
const save = savePath(process.argv.slice(1));

void createApp({
  name: "mw5saveeditor",
  title: "MechWarrior 5 // Save Editor",
  bridgeRole: "electron",
  // The renderer draws the title bar; the colour is the Mercenaries palette's base, shown until its first paint.
  window: { width: 1440, height: 900, minWidth: 1100, minHeight: 680, frameless: true, backgroundColor: "#0c1014" },
  // The only site the app ever opens, in the player's browser: the 'Mechs' pages.
  externalLinks: ["https://www.sarna.net"],
  // The page answers a close when the person has. A page that can't is guardUnsavedChanges' to notice: the kit would
  // close the window without an answer, so its limit is as long as a timer can be.
  closeTimeoutMs: 2 ** 31 - 1,
  backend: {
    appName: "Mods.MechWarrior5.SaveEditor",
    exeName: "MechWarrior5.SaveEditor.UiHost.exe",
    devPath: "../MechWarrior5.SaveEditor.UiHost/bin/Debug/net10.0/MechWarrior5.SaveEditor.UiHost.exe",
    args: save === undefined ? [] : [save],
    // On quit the UiHost first finishes writing a save, for which it takes up to 15 seconds.
    shutdownGraceMs: 20_000,
  },
}).then((app) => {
  if (app) guardUnsavedChanges(app);
});
