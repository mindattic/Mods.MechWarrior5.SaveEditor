import type { StateOf } from "@mindattic/electron-bridge/contract";
import { useBridge } from "@mindattic/electron-react";
import { useCallback, useEffect, useState } from "react";
import type contract from "../../../contract";
import { host, useHostCommand } from "../host";

export type DialogRequest = NonNullable<StateOf<typeof contract, "dialog">>;
export type DialogChoice = "confirm" | "discard" | "cancel";

/** A question the UiHost is waiting on. */
export interface HostQuestion {
  readonly request: DialogRequest;
  /** Which run of the UiHost asked: a restarted one counts its ids from the start again. */
  readonly epoch: string;
}

export interface HostDialog {
  /** The question to show; undefined while there is none, once it is answered, and while its host can't be reached. */
  readonly question: HostQuestion | undefined;
  /** Answers it; `path` only as the person chose it in a native picker. */
  readonly answer: (question: HostQuestion, choice: DialogChoice, path?: string) => Promise<void>;
}

/**
 * The `dialog` slice as a question to answer. Nothing but `answer` ever answers it: when the connection or the UiHost
 * goes away the question only leaves the screen, and comes back if the same host still asks it.
 */
export function useHostDialog(): HostDialog {
  const { bridge } = useBridge();
  const call = useHostCommand("dialog.answer");
  const connected = host.useConnectionState().state === "open";
  const [asked, setAsked] = useState<HostQuestion>();
  const [answered, setAnswered] = useState<HostQuestion>();

  // Not useHostState: it doesn't say which run of the host a value is from, and right after a reconnect it still holds
  // the last one's.
  useEffect(
    () =>
      bridge.mirror.subscribe("dialog", (value, { epoch }) => {
        setAsked(value ? { request: value as DialogRequest, epoch } : undefined);
      }),
    [bridge],
  );

  const answer = useCallback<HostDialog["answer"]>(
    async (question, choice, path) => {
      if (bridge.client.hello?.epoch !== question.epoch) return;
      setAnswered(question);
      const done = await call({ id: question.request.id, choice, path });
      // Not received, so it is still open: ask again.
      if (!done) setAnswered(undefined);
    },
    [bridge, call],
  );

  const open = connected && asked !== undefined && asked !== answered && asked.epoch === bridge.client.hello?.epoch;
  return { question: open ? asked : undefined, answer };
}
