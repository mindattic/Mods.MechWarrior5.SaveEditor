import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../contract";

type State<P extends "shell" | "mercs.main" | "clans.main"> = StateOf<typeof contract, P>;

export type MercsMain = State<"mercs.main">;
export type ClansMain = State<"clans.main">;
export type GameName = State<"shell">["game"];
export type MercsPage = MercsMain["page"];
export type ClansPage = ClansMain["page"];

/** What both games say about their open save: the title bar and the save buttons show only this. */
export type OpenSave = Pick<
  MercsMain & ClansMain,
  "hasDocument" | "fileName" | "saveTitle" | "saveName" | "saveLabel" | "isOriginal" | "isDirty"
>;
