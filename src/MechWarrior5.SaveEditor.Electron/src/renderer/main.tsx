import "@mindattic/electron-react/styles.css";
import "@mindattic/electron-shell/styles.css";
import "./theme/fonts.css";
import "./theme/palettes.css";
import "./theme/theme.css";
import "./hud/hud.css";
import "./shell/shell.css";
import "./pages/start.css";
import "./pages/settings.css";
import "./pages/clans/pilots.css";
import "./pages/clans/progress.css";
import "./pages/clans/resources.css";
import "./pages/mercs/company.css";
import "./pages/mercs/factions.css";
import "./pages/mercs/inventory.css";
import "./pages/clans/inventory.css";
import "./pages/mercs/lab.css";
import "./pages/mercs/mechs.css";
import "./pages/clans/mechs.css";
import "./pages/mercs/pilots.css";
import "./pages/mercs/traits.css";
import { createBridge } from "@mindattic/electron-react";
import { defineApp, restoreTheme, ShellRoot } from "@mindattic/electron-shell";
import { createRoot } from "react-dom/client";
import contract from "../../contract";
import { registerHudButtons } from "./hud/buttons";
import { EditorWindow } from "./shell/EditorWindow";

// No pages: which one is open is the UiHost's state (mercs.main and clans.main), not a route of the kit's router.
const app = defineApp({ name: "MW5 Save Editor" });
const bridge = createBridge({ role: "electron" });
const root = document.getElementById("root");
if (!root) throw new Error("index.html has no #root.");

registerHudButtons();
restoreTheme();
// ShellRoot instead of mountApp, which only fills the window with the kit's own frame. The app has no deep-link scheme,
// so Main has no handler for the router to ask.
createRoot(root).render(
  <ShellRoot app={app} bridge={bridge} contract={contract} deepLinks={false}>
    <EditorWindow />
  </ShellRoot>,
);
