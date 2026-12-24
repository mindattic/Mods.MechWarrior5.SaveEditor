import { dismissToast, type TextboxProps } from "@mindattic/electron-react";
import { useRef, useState, type KeyboardEvent } from "react";

export interface FolderBox {
  /** For the Textbox. */
  readonly props: Pick<TextboxProps, "value" | "invalid" | "onValueChange" | "onBlur" | "onKeyDown">;
  /** Whether the box shows text the host doesn't have. */
  readonly isEdited: boolean;
  /** Sends what was typed, if anything; false when the host refused it, which a toast explains. */
  readonly commit: () => Promise<boolean>;
  /** Drops what was typed. */
  readonly reset: () => void;
}

/**
 * A text box for a folder the host checks: Enter or leaving it sends what was typed, Escape drops it. Refused text stays
 * to be corrected, marked invalid, while the host keeps the folder it had. `toastId` is the toast that says why it was
 * refused, the host method's name: it goes once that no longer holds.
 */
export function useFolderBox(folder: string, toastId: string, send: (folder: string) => Promise<unknown>): FolderBox {
  const [draft, setDraft] = useState<string>();
  const [refused, setRefused] = useState(false);
  const sending = useRef<{ readonly text: string; readonly done: Promise<boolean> }>(undefined);

  const change = (text: string | undefined) => {
    setDraft(text);
    setRefused(false);
    dismissToast(toastId);
  };
  const commit = (): Promise<boolean> => {
    if (draft === undefined || draft === folder) {
      change(undefined);
      return Promise.resolve(true);
    }
    // Leaving the box for a button that commits it too asks once.
    if (sending.current?.text === draft) return sending.current.done;
    const done = send(draft).then((result) => {
      const accepted = result !== undefined;
      if (sending.current?.done === done) {
        sending.current = undefined;
        setRefused(!accepted);
      }
      if (accepted) {
        dismissToast(toastId);
        setDraft((now) => (now === draft ? undefined : now));
      }
      return accepted;
    });
    sending.current = { text: draft, done };
    return done;
  };

  return {
    props: {
      value: draft ?? folder,
      invalid: refused,
      onValueChange: change,
      onBlur: () => void commit(),
      onKeyDown: ({ key }: KeyboardEvent) => {
        if (key === "Enter") void commit();
        else if (key === "Escape") change(undefined);
      },
    },
    isEdited: draft !== undefined,
    commit,
    reset: () => {
      sending.current = undefined;
      change(undefined);
    },
  };
}
