import type { ReactNode } from "react";

export interface GameShellProps {
  readonly sidebar: ReactNode;
  readonly page: ReactNode;
  /** The status bar's left side: what last happened. */
  readonly toast: string | null;
  /** The status bar's right side. */
  readonly facts?: readonly string[];
}

/** A game's part of the window: its sidebar, the open page over the tactical grid, and the status bar. */
export function GameShell({ sidebar, page, toast, facts = [] }: GameShellProps) {
  return (
    <>
      <div className="editor-body">
        {sidebar}
        <main className="editor-page">{page}</main>
      </div>
      <footer className="editor-status">
        <span id="StatusToast" className="editor-status__toast" role="status">
          {toast}
        </span>
        {facts.filter(Boolean).map((fact) => (
          <span key={fact}>{fact}</span>
        ))}
      </footer>
    </>
  );
}
