import { toast, usePlatform, type ShellApi } from "@mindattic/electron-react";
import { useCallback, useEffect, useRef, useState } from "react";
import { MessageDialog } from "./MessageDialog";
import { useHostDialog, type DialogChoice, type DialogRequest } from "./hostDialog";

/** Shows what the UiHost asks: messages and questions as HUD dialogs, files and folders with Windows' own pickers. */
export function HostDialogs() {
  const { question, answer } = useHostDialog();
  const { dialog } = usePlatform();
  const picking = useRef(false);
  const [, setPickersClosed] = useState(0);

  // Runs after every render: a picker that is still open when the next question comes holds it back until it closes.
  useEffect(() => {
    if (!question || !isPicker(question.request) || picking.current) return;
    picking.current = true;
    void pick(dialog, question.request)
      .catch((error: unknown) => {
        toast({ kind: "error", message: String(error) });
        return undefined;
      })
      .then((path) => (path ? answer(question, "confirm", path) : answer(question, "cancel")))
      .finally(() => {
        picking.current = false;
        setPickersClosed((count) => count + 1);
      });
  });

  const onAnswer = useCallback(
    (choice: DialogChoice) => {
      if (question) void answer(question, choice);
    },
    [question, answer],
  );
  if (!question || isPicker(question.request)) return null;
  return (
    <MessageDialog key={`${question.epoch}/${question.request.id}`} request={question.request} onAnswer={onAnswer} />
  );
}

function isPicker({ kind }: DialogRequest): boolean {
  return kind === "openFile" || kind === "saveFile" || kind === "folder";
}

/** The path the person chose, or undefined when they chose none. */
async function pick(dialog: ShellApi["dialog"], request: DialogRequest): Promise<string | undefined> {
  const { kind, title, defaultPath, filters } = request;
  switch (kind) {
    case "openFile":
      return (await dialog?.openFile({ title, defaultPath, filters }))?.[0];
    case "folder":
      return (await dialog?.openFile({ title, defaultPath, directory: true }))?.[0];
    case "saveFile":
      return (await dialog?.saveFile({ title, defaultPath, filters })) ?? undefined;
    default:
      return undefined;
  }
}
