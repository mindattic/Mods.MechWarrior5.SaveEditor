import { isBridgeError } from "@mindattic/electron-bridge";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import { toast, type Bridge } from "@mindattic/electron-react";
import type contract from "../../../contract";
import { commitFocusedEdit } from "../host";

type State<P extends "mercs.main" | "clans.main" | "mercs.lab" | "dialog"> = StateOf<typeof contract, P>;

const TICK_MS = 250;
/** How long the UiHost may say nothing, with no question open, before the person is told. */
const SILENT_MS = 10_000;
/** The same while there is no connection to it. */
const GONE_MS = 3_000;

const delay = (ms: number) => new Promise<void>((resolve) => setTimeout(resolve, ms));

/** The person's answer to the warning: whether to close anyway. */
export type ChooseClose = (close: boolean) => void;

/**
 * Settles whether the window may close. The UiHost asks about unsaved changes (shell.confirmExit) once any question it
 * already has open is answered. When it is gone or silent the person is warned and chooses; nothing else closes the window.
 */
export class ExitCheck {
  readonly #bridge: Bridge;
  readonly #confirmExit: () => Promise<{ readonly confirmed: boolean }>;
  readonly #warn: (choose: ChooseClose | undefined) => void;
  #running: Promise<boolean> | undefined;
  /** A shell.confirmExit the UiHost hasn't answered. It outlives a check the person ended, and serves the next one. */
  #asked: Promise<{ readonly confirmed: boolean }> | undefined;
  #bringUp: () => void = () => undefined;
  readonly #dirty = { mercs: false, clans: false, lab: false };
  /** Which run of the UiHost the state on screen is from. */
  #epoch: string | undefined;

  constructor(
    bridge: Bridge,
    confirmExit: () => Promise<{ readonly confirmed: boolean }>,
    warn: (choose: ChooseClose | undefined) => void,
  ) {
    this.#bridge = bridge;
    this.#confirmExit = confirmExit;
    this.#warn = warn;
  }

  /** Follows what is unsaved, which stays as it was while the UiHost can't be reached. */
  watch(onChange: (unsaved: boolean) => void): () => void {
    const { mirror } = this.#bridge;
    const follow = <P extends "mercs.main" | "clans.main" | "mercs.lab">(
      path: P,
      game: "mercs" | "clans" | "lab",
      isDirty: (value: State<P>) => boolean,
    ) =>
      mirror.subscribe<State<P>>(path, (value, { epoch }) => {
        this.#dirty[game] = isDirty(value);
        this.#epoch = epoch;
        onChange(this.#unsaved);
      });
    const stops = [
      follow("mercs.main", "mercs", (main) => main.isDirty),
      follow("clans.main", "clans", (main) => main.isDirty),
      // What was changed in the open Mech Lab isn't in the save yet.
      follow("mercs.lab", "lab", (lab) => lab !== null),
      mirror.subscribe("dialog", () => undefined),
    ];
    return () => {
      for (const stop of stops) stop();
    };
  }

  /** Whether the window may close; a second request joins the first. `bringUp` runs when there is something to answer. */
  mayClose(bringUp: () => void): Promise<boolean> {
    this.#bringUp = bringUp;
    if (this.#running) bringUp();
    this.#running ??= this.#run().finally(() => {
      this.#running = undefined;
    });
    return this.#running;
  }

  get #unsaved(): boolean {
    return this.#dirty.mercs || this.#dirty.clans || this.#dirty.lab;
  }

  #connected(): boolean {
    return this.#bridge.client.hello !== undefined;
  }

  #questionOpen(): boolean {
    return this.#connected() && Boolean(this.#bridge.mirror.get<State<"dialog">>("dialog"));
  }

  async #run(): Promise<boolean> {
    // A UiHost that took over from the one with the edits knows of none, so its word doesn't count.
    const epoch = this.#unsaved ? this.#epoch : undefined;
    const lost = () => {
      const now = this.#bridge.client.hello?.epoch;
      return epoch !== undefined && now !== undefined && now !== epoch;
    };
    let choose: ChooseClose = () => undefined;
    const choice = new Promise<boolean>((resolve) => {
      choose = resolve;
    });
    const abort = new AbortController();
    let silentMs = 0;
    let warning = false;
    let asking = false;
    const timer = setInterval(() => {
      const question = this.#questionOpen();
      silentMs = question ? 0 : silentMs + TICK_MS;
      const warn = lost() || silentMs >= (this.#connected() ? SILENT_MS : GONE_MS);
      if (warn !== warning) this.#warn(warn ? choose : undefined);
      warning = warn;
      if ((question || warn) && !asking) this.#bringUp();
      asking = question || warn;
    }, TICK_MS);
    try {
      return await Promise.race([choice, this.#ask(abort.signal, lost, choice)]);
    } finally {
      abort.abort();
      clearInterval(timer);
      this.#warn(undefined);
    }
  }

  async #ask(ended: AbortSignal, lost: () => boolean, choice: Promise<boolean>): Promise<boolean> {
    // The field said why in a toast; closing now would lose what was typed in it.
    if (!(await commitFocusedEdit()) && this.#connected()) return false;
    while (!ended.aborted) {
      if (lost()) return choice;
      if (this.#connected() && !this.#questionOpen()) {
        try {
          this.#asked ??= this.#confirmExit().finally(() => {
            this.#asked = undefined;
          });
          const { confirmed } = await this.#asked;
          return confirmed && lost() ? await choice : confirmed;
        } catch (error) {
          // Busy with a question that has just opened, or gone: ask again. The Mech Lab, though, only the person can close.
          const { mirror } = this.#bridge;
          if (isBridgeError(error) && error.code === "busy" && !this.#questionOpen() && mirror.get("mercs.lab")) {
            toast({ id: "close", kind: "error", message: error.message });
            return false;
          }
        }
      }
      await delay(TICK_MS);
    }
    return false;
  }
}
