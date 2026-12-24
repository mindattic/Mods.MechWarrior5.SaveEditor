import { Button, cx, Modal } from "@mindattic/electron-react";
import { useEffect, useRef } from "react";
import type { DialogChoice, DialogRequest } from "./hostDialog";
import { useTopModal } from "./useTopModal";

export interface MessageDialogProps {
  /** A message, confirm or saveChanges request; its texts come in the chosen language. */
  readonly request: DialogRequest;
  readonly onAnswer: (choice: DialogChoice) => void;
}

/**
 * The HUD's message box. Esc cancels, and so does a stray Enter: a question opens with Cancel focused, never with the
 * button that saves, discards or removes something.
 */
export function MessageDialog({ request, onAnswer }: MessageDialogProps) {
  const { kind, title, tone, message, sections = [], confirmText, discardText, cancelText } = request;
  const safe = useRef<HTMLButtonElement>(null);
  const modal = useTopModal();
  const asks = kind !== "message";

  // On the document, not the box: after a click beside it the focus is on neither, and Esc must still cancel.
  useEffect(() => {
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key !== "Escape" || event.repeat || modal.current?.inert) return;
      // Used here: a modal below that hears it next is no longer inert.
      event.preventDefault();
      onAnswer("cancel");
    };
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [onAnswer, modal]);

  return (
    <Modal
      open
      ref={modal}
      role="alertdialog"
      className={cx("hud-dialog hud-chamfer", `hud-tone--${tone}`)}
      title={title}
      showClose={false}
      closeOnBackdrop={false}
      initialFocus={safe}
      footer={
        <>
          {kind === "saveChanges" && (
            <Button
              id="DialogDiscard"
              variant="hud-danger"
              onClick={() => {
                onAnswer("discard");
              }}
            >
              {discardText}
            </Button>
          )}
          {asks && (
            <Button
              id="DialogCancel"
              ref={safe}
              variant="hud"
              onClick={() => {
                onAnswer("cancel");
              }}
            >
              {cancelText}
            </Button>
          )}
          <Button
            id="DialogConfirm"
            ref={asks ? undefined : safe}
            variant={asks && tone === "error" ? "hud-danger" : "hud-command"}
            onClick={() => {
              onAnswer("confirm");
            }}
          >
            {confirmText}
          </Button>
        </>
      }
    >
      {message && <p className="hud-dialog__message">{message}</p>}
      {sections.map((section, index) => (
        <section key={index} className={cx("hud-dialog__section", `hud-tone--${section.tone}`)}>
          <h3>{section.header}</h3>
          <ul>
            {section.lines.map((line, at) => (
              <li key={at}>{line}</li>
            ))}
          </ul>
        </section>
      ))}
    </Modal>
  );
}
