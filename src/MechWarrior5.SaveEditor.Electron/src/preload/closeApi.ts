/** What the page and Main tell each other about closing, besides the kit's own close request. */
export const CLOSE_REPORT = "mw5saveeditor:close:report";
export const CLOSE_ASK = "mw5saveeditor:close:ask";

/** The warning Main shows itself when the page can't, in the chosen language. */
export interface CloseTexts {
  readonly title: string;
  readonly message: string;
  readonly keepOpen: string;
  readonly closeAnyway: string;
}

export type CloseReport =
  | { readonly kind: "state"; readonly unsaved: boolean; readonly texts: CloseTexts }
  /** The person has a question to answer, so the window must be seen. */
  | { readonly kind: "asking" }
  /** The UiHost or the person let the window close. Main lets no close through without it. */
  | { readonly kind: "confirmed" };

export interface CloseApi {
  readonly report: (report: CloseReport) => void;
  /** Main asks the page to settle a close that the kit's close request didn't reach it with. */
  readonly onAsk: (listener: () => void) => () => void;
}

declare global {
  interface Window {
    /** Exposed by this app's preload; missing in a browser. */
    readonly editorClose?: CloseApi;
  }
}
