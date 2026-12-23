import { cx, ListView } from "@mindattic/electron-react";
import { useRef, type ReactNode } from "react";

export interface SaveListProps<T> {
  readonly saves: readonly T[];
  /** The list's accessible name. */
  readonly label: string;
  /** Row height in px. */
  readonly rowHeight: number;
  readonly className?: string;
  /** Asks the host to open a save; its promise settles when the host has answered. */
  readonly onOpen: (path: string) => Promise<unknown>;
  /** A row's cells; `open` opens its save, for a button in the row. */
  readonly renderRow: (save: T, open: () => void) => ReactNode;
}

const getKey = ({ path }: { readonly path: string }) => path;
const getLabel = ({ name }: { readonly name: string }) => name;

/** A start page's saves; a double click or Enter on a row opens it. */
export function SaveList<T extends { readonly path: string; readonly name: string }>(props: SaveListProps<T>) {
  const { saves, label, rowHeight, className, onOpen, renderRow } = props;
  // A second click while the first one's save is opening must not open it again.
  const opening = useRef(false);
  const open = ({ path }: T) => {
    if (opening.current) return;
    opening.current = true;
    void onOpen(path).finally(() => {
      opening.current = false;
    });
  };
  return (
    <ListView
      id="Saves"
      className={cx("hud-rows start-saves", className)}
      items={saves}
      getKey={getKey}
      getLabel={getLabel}
      rowHeight={rowHeight}
      label={label}
      emptyText=""
      onActivate={open}
      onKeyDown={(event) => {
        // A held Enter would try a save that can't be opened over and over.
        if (event.key === "Enter" && event.repeat) event.preventDefault();
      }}
      renderItem={(save) =>
        renderRow(save, () => {
          open(save);
        })
      }
    />
  );
}

/** A slice's ISO time to the minute, on the clock the host wrote it in. */
export function toMinute(iso: string): string {
  return iso.slice(0, 16).replace("T", " ");
}
