import type { ReactNode } from "react";

export interface PageHeaderProps {
  readonly title: ReactNode;
  /** Beside the title in muted text, cut short when there is no room for it. */
  readonly note?: ReactNode;
  /** The page's buttons, on the right. */
  readonly children?: ReactNode;
}

/** A page's title row; under it the panels of every page start at the same height. */
export function PageHeader({ title, note, children }: PageHeaderProps) {
  return (
    <header className="hud-page__header">
      <h1>{title}</h1>
      <div className="hud-page__note">{note}</div>
      {children}
    </header>
  );
}
