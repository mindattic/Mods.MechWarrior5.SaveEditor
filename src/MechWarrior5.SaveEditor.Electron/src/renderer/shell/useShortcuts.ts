import { useBridge } from "@mindattic/electron-react";
import { useEffect, useRef } from "react";
import { commitFocusedEdit, useHostCommand } from "../host";
import type { GameName, OpenSave } from "./slices";

/**
 * Ctrl+O, Ctrl+S and, for Mercenaries, Ctrl+Shift+S do what the sidebar's buttons do, after the field being edited is
 * committed. As in the WPF window they do nothing behind a dialog or the Mech Lab.
 */
export function useShortcuts(game: GameName | undefined, open: OpenSave | undefined): void {
  const { mirror } = useBridge().bridge;
  const mercsBrowse = useHostCommand("mercs.browse");
  const mercsSave = useHostCommand("mercs.save");
  const mercsSaveAs = useHostCommand("mercs.saveAs");
  const clansBrowse = useHostCommand("clans.browse");
  const clansSave = useHostCommand("clans.save");
  const running = useRef(false);

  useEffect(() => {
    const commandFor = (event: KeyboardEvent) => {
      if (!game || !event.ctrlKey || event.altKey || event.metaKey) return undefined;
      const clans = game === "clans";
      const key = letter(event);
      if (key === "o" && !event.shiftKey) return clans ? clansBrowse : mercsBrowse;
      if (key !== "s" || !open?.hasDocument) return undefined;
      if (event.shiftKey) return clans ? undefined : mercsSaveAs;
      return clans ? clansSave : mercsSave;
    };
    const onKeyDown = (event: KeyboardEvent) => {
      const command = commandFor(event);
      if (!command) return;
      event.preventDefault();
      const covered = document.querySelector('[aria-modal="true"]') ?? mirror.get("dialog") ?? mirror.get("mercs.lab");
      if (event.repeat || running.current || covered) return;
      running.current = true;
      // A field that was refused has said so in a toast; saving without it would look as if it had been saved.
      void commitFocusedEdit()
        .then((committed) => (committed ? command({}) : undefined))
        .finally(() => {
          running.current = false;
        });
    };
    // Capturing, so that no control takes the keys first.
    window.addEventListener("keydown", onKeyDown, true);
    return () => {
      window.removeEventListener("keydown", onKeyDown, true);
    };
  }, [game, open?.hasDocument, mirror, mercsBrowse, mercsSave, mercsSaveAs, clansBrowse, clansSave]);
}

/** The key's Latin letter: on a Cyrillic layout, for one, the letter on the same key. */
function letter({ key, code }: KeyboardEvent): string {
  return /^[a-z]$/i.test(key) ? key.toLowerCase() : code.replace(/^Key/, "").toLowerCase();
}
