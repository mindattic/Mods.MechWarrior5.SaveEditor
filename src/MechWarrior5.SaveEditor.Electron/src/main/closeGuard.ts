import type { MindAtticApp } from "@mindattic/electron-main";
import { dialog } from "electron";
import english from "../../../MechWarrior5.SaveEditor.Presentation/Localization/en.json";
import { CLOSE_ASK, CLOSE_REPORT, type CloseReport, type CloseTexts } from "../preload/closeApi";

/** How long the page gets to show that it can still ask, before Main asks itself. */
const PAGE_TIMEOUT_MS = 10_000;
const MAX_RELOADS_PER_MINUTE = 3;

/** Unreferenced, so that a wait still running doesn't hold up the app's exit. */
const delay = (ms: number) => new Promise<void>((resolve) => setTimeout(resolve, ms).unref());

/**
 * The part of the close guard that works without the page. The page asks the UiHost about unsaved changes (through the
 * kit's close request) and reports when the window may close; a close without that report is stopped here. When the page
 * has crashed or hangs, Main asks the person itself.
 */
export function guardUnsavedChanges({ mainWindow: window }: MindAtticApp): void {
  if (!window) return;
  const contents = window.webContents;
  let texts: CloseTexts = {
    title: english.dlg_unsaved_changes,
    message: english.close_not_answering,
    keepOpen: english.close_keep_open,
    closeAnyway: english.close_anyway,
  };
  let unsaved = false;
  let pageReady = false;
  let confirmed = false;
  let askedPage = false;
  let checking = false;
  let reloads: number[] = [];

  const bringUp = () => {
    if (window.isMinimized()) window.restore();
    window.show();
    window.focus();
  };

  /** Whether the page runs: its script answers, not only its process. */
  const pageAnswers = async () => {
    const deadline = Date.now() + PAGE_TIMEOUT_MS;
    while (!window.isDestroyed() && Date.now() < deadline) {
      if (pageReady) {
        const script = contents.executeJavaScript("true").then(
          () => true,
          () => false,
        );
        if (await Promise.race([script, delay(deadline - Date.now()).then(() => false)])) return true;
      }
      await delay(100);
    }
    return false;
  };

  const check = async (askPage: boolean) => {
    if (checking) return;
    checking = true;
    try {
      const answers = await pageAnswers();
      if (window.isDestroyed()) return;
      if (answers) {
        if (askPage) {
          askedPage = true;
          contents.send(CLOSE_ASK);
        }
        return;
      }
      bringUp();
      const { response } = await dialog.showMessageBox(window, {
        type: "warning",
        title: texts.title,
        message: texts.title,
        detail: texts.message,
        buttons: [texts.keepOpen, texts.closeAnyway],
        defaultId: 0,
        cancelId: 0,
        noLink: true,
      });
      // Not close(): that would ask the page again.
      if (response === 1 && !window.isDestroyed()) window.destroy();
    } finally {
      checking = false;
    }
  };

  contents.ipc.on(CLOSE_REPORT, (event, report: CloseReport) => {
    if (event.senderFrame !== contents.mainFrame) return;
    switch (report.kind) {
      case "state":
        pageReady = true;
        unsaved = report.unsaved;
        texts = report.texts;
        break;
      case "asking":
        bringUp();
        break;
      case "confirmed":
        confirmed = true;
        // The kit closes the window itself when it was the kit that asked.
        if (askedPage) window.close();
        break;
    }
  });

  // createApp's own listener ran first: it has prevented the close when the kit is asking the page.
  window.on("close", (event) => {
    if (event.defaultPrevented) {
      confirmed = false;
      void check(false);
    } else if (!confirmed) {
      event.preventDefault();
      void check(true);
    }
  });

  // Windows then names the app as the one holding up the sign-out or shutdown, and the person decides there.
  window.on("query-session-end", (event) => {
    if (unsaved && !confirmed) event.preventDefault();
  });

  contents.on("did-navigate", () => {
    pageReady = false;
    askedPage = false;
  });
  // The UiHost still holds the edits, so a fresh page brings them back.
  contents.on("render-process-gone", (_event, { reason }) => {
    pageReady = false;
    askedPage = false;
    const now = Date.now();
    reloads = reloads.filter((at) => now - at < 60_000);
    if (reason === "clean-exit" || reloads.length >= MAX_RELOADS_PER_MINUTE) return;
    reloads.push(now);
    setTimeout(() => {
      if (!window.isDestroyed()) contents.reload();
    }, 500);
  });
}
