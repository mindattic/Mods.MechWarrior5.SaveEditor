import { useBridge, useCloseGuard, usePlatform } from "@mindattic/electron-react";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import type { CloseTexts } from "../../preload/closeApi";
import { MessageDialog } from "../hud/MessageDialog";
import { useLoc } from "../loc";
import { ExitCheck, type ChooseClose } from "./exitCheck";

const bringUp = () => {
  window.editorClose?.report({ kind: "asking" });
};

/** Asks about unsaved changes before the window closes, and shows the warning when the UiHost can't. */
export function CloseGuard() {
  const t = useLoc();
  const { bridge, api } = useBridge();
  const shell = usePlatform();
  const [choose, setChoose] = useState<ChooseClose>();
  const [unsaved, setUnsaved] = useState(false);
  const letGo = useRef(false);

  const [exit] = useState(
    () =>
      new ExitCheck(
        bridge,
        () => api.call("shell.confirmExit", {}) as Promise<{ readonly confirmed: boolean }>,
        (next) => {
          setChoose(() => next);
        },
      ),
  );
  useEffect(() => exit.watch(setUnsaved), [exit]);

  const texts = useMemo<CloseTexts>(
    () => ({
      title: t("dlg_unsaved_changes"),
      message: t("close_not_answering"),
      keepOpen: t("close_keep_open"),
      closeAnyway: t("close_anyway"),
    }),
    [t],
  );

  const settle = useCallback(
    async (show: () => void) => {
      const close = letGo.current || (await exit.mayClose(show));
      if (close) window.editorClose?.report({ kind: "confirmed" });
      return close;
    },
    [exit],
  );

  useCloseGuard(async (request) => {
    if (request.reason !== "sessionEnd") {
      const close = await settle(() => {
        request.hold();
      });
      return close ? "close" : "stay";
    }
    // Main holds up the sign-out while something is unsaved. The same question is waiting when the person comes back
    // from it, and as Windows takes no answer from here, a yes closes the window.
    if (unsaved && !letGo.current && (await settle(bringUp))) {
      letGo.current = true;
      void shell.window?.close();
    }
    return "stay";
  });

  // After the guard is in place, since this tells Main that the page can answer.
  useEffect(() => {
    window.editorClose?.report({ kind: "state", unsaved, texts });
  }, [unsaved, texts]);
  useEffect(() => window.editorClose?.onAsk(() => void settle(bringUp)), [settle]);

  if (!choose) return null;
  return (
    <MessageDialog
      request={{
        id: "close",
        kind: "confirm",
        tone: "error",
        title: texts.title,
        message: texts.message,
        confirmText: texts.closeAnyway,
        cancelText: texts.keepOpen,
      }}
      onAnswer={(answer) => {
        choose(answer === "confirm");
      }}
    />
  );
}
