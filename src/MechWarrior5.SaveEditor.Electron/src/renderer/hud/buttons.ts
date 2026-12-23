import { registerButtonVariant } from "@mindattic/electron-react";

/** The HUD looks of the kit's Button, by `variant`; hud.css draws them. */
export function registerHudButtons(): void {
  registerButtonVariant("hud", { className: "hud-btn hud-chamfer" });
  registerButtonVariant("hud-command", { className: "hud-btn hud-btn--command hud-chamfer" });
  registerButtonVariant("hud-nav", { className: "hud-btn hud-btn--nav" });
  registerButtonVariant("hud-tab", { className: "hud-btn hud-btn--tab hud-chamfer" });
  registerButtonVariant("hud-caption", { className: "hud-btn hud-btn--caption" });
}
