import "@mindattic/electron-react/styles.css";
import "@mindattic/electron-shell/styles.css";
import { defineApp, mountApp } from "@mindattic/electron-shell";
import contract from "../../contract";
import { HomePage } from "./pages/HomePage";

const app = defineApp({
  name: "MW5 Save Editor",
  pages: [{ id: "home", title: "Home", path: "/", component: HomePage }],
});

// The app has no deep-link scheme, so Main has no handler for the router to ask.
mountApp(app, "#root", { contract, role: "electron", deepLinks: false });
