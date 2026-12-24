import { createHostHooks, toast, useBridge } from "@mindattic/electron-react";
import { useCallback, useEffect } from "react";
import contract from "../../contract";

/** The contract's typed hooks: host.useHostState, host.useHostCall, host.useHostEvent. */
export const host = createHostHooks(contract);

type HostMethodName = Parameters<typeof host.useHostCall>[0];

/** The latest command; each waits for the one before it. Never rejects. */
let latest: Promise<unknown> = Promise.resolve();
let failures = 0;

/**
 * A host method for a button: call it and forget it. What it did arrives as slices; a refusal shows as a toast.
 * Commands reach the UiHost one at a time, in the order they were given: it runs calls side by side, so a save sent
 * right after an edit could otherwise be written without it. Every edit goes through here for that reason.
 */
export function useHostCommand<M extends HostMethodName>(method: M) {
  const { client } = useBridge().bridge;
  const { call, error } = host.useHostCall(method);
  useEffect(() => {
    if (error) toast({ id: method, kind: "error", message: error.message });
  }, [error, method]);

  return useCallback<typeof call>(
    (params, options) => {
      // An answer is what a waiting command may need, so it never waits for one.
      if (method === "dialog.answer") return call(params, options);
      const epoch = client.hello?.epoch;
      const run = latest.then(async () => {
        // Meant for the saves the UiHost had open then, not for those of one that has since taken its place.
        const result = client.hello?.epoch === epoch ? await call(params, options) : undefined;
        if (result === undefined) failures++;
        return result;
      });
      latest = run;
      return run;
    },
    [client, call, method],
  );
}

/**
 * Says why what was typed in a field can't be sent to the UiHost, and counts as a failed command, so that Ctrl+S or
 * closing from that field stops as it does when the UiHost refuses. `field` is the toast's id.
 */
export function refuseEdit(field: string, message: string): void {
  failures++;
  toast({ id: field, kind: "error", message });
}

async function settled(): Promise<void> {
  for (let seen; seen !== latest;) {
    seen = latest;
    await seen;
  }
}

/**
 * Commits the field being edited, as leaving it would, and waits until the UiHost has it and every command before it.
 * False when one of them failed.
 */
export async function commitFocusedEdit(): Promise<boolean> {
  const before = failures;
  const field = document.activeElement;
  if (field instanceof HTMLInputElement || field instanceof HTMLTextAreaElement) {
    const { selectionStart, selectionEnd, value } = field;
    field.blur();
    field.focus({ preventScroll: true });
    // A field that shows the slice's text moves the caret to its end when that arrives.
    void settled().then(() =>
      requestAnimationFrame(() => {
        if (document.activeElement !== field || field.value !== value || selectionStart === null) return;
        field.setSelectionRange(selectionStart, selectionEnd);
      }),
    );
  }
  await settled();
  return failures === before;
}
