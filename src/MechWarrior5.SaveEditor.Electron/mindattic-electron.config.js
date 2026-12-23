import { fileURLToPath } from "node:url";

const folder = (path) => fileURLToPath(new URL(path, import.meta.url));

/** Options for `mindattic-electron` (build, dev, release); everything left out is the kit's default. */
export default {
  appName: "Mods.MechWarrior5.SaveEditor",
  main: { bundle: [/^@mindattic\//] },
  renderer: {
    config: {
      // Three things are read from outside this folder, so the dev server may serve them: the UiHost's contract (which
      // imports this app's Bridge, not one installed beside it), the English strings and the HUD font.
      resolve: { dedupe: ["@mindattic/electron-bridge"] },
      server: {
        fs: {
          allow: [
            folder("."),
            folder("../MechWarrior5.SaveEditor.UiHost/contract"),
            folder("../MechWarrior5.SaveEditor.Presentation/Localization"),
            folder("../../shared/src/MechWarrior5.Shared.Wpf/Assets/Fonts"),
          ],
        },
      },
    },
  },
  builder: {
    appId: "com.mindattic.mechwarrior5.saveeditor.electron",
    icon: "build/icon.ico",
    config: { productName: "MW5 Save Editor", executableName: "MechWarrior5.SaveEditor.Electron" },
  },
};
