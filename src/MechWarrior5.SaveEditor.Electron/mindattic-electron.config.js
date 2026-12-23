import { fileURLToPath } from "node:url";

const folder = (path) => fileURLToPath(new URL(path, import.meta.url));

/** Options for `mindattic-electron` (build, dev, release); everything left out is the kit's default. */
export default {
  appName: "Mods.MechWarrior5.SaveEditor",
  main: { bundle: [/^@mindattic\//] },
  renderer: {
    config: {
      // contract.ts reads the UiHost's contract from outside this folder: it imports this app's Bridge, not one
      // installed beside it, and the dev server may serve it.
      resolve: { dedupe: ["@mindattic/electron-bridge"] },
      server: { fs: { allow: [folder("."), folder("../MechWarrior5.SaveEditor.UiHost/contract")] } },
    },
  },
  builder: {
    appId: "com.mindattic.mechwarrior5.saveeditor.electron",
    icon: "build/icon.ico",
    config: { productName: "MW5 Save Editor", executableName: "MechWarrior5.SaveEditor.Electron" },
  },
};
