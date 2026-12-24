import { Checkbox, cx, ListView } from "@mindattic/electron-react";
import {
  useCallback,
  useId,
  useMemo,
  useRef,
  type KeyboardEvent,
  type MouseEvent,
  type ReactNode,
  type UIEvent,
} from "react";
import { useLoc } from "../loc";
import { Glyph } from "./Glyph";

export interface CheckRow {
  readonly id: string;
  readonly isChecked: boolean;
}

export interface CheckListProps<T extends CheckRow> {
  /** The rows the filters show, in order. */
  readonly rows: readonly T[];
  /** A row's text, which typing jumps to. */
  readonly getLabel: (row: T) => string;
  /** A row's cells after its check box; the list's `columns` and these share a grid when `className` sets one. */
  readonly renderRow: (row: T) => ReactNode;
  /** Ticks or unticks rows: a host method taking TickParams. Its promise gives the host's answer, undefined when it refused. */
  readonly onTick: (ids: string[], on: boolean) => Promise<unknown>;
  /** A double click or Enter on a row. */
  readonly onOpen?: (row: T) => void;
  /** Every ticked row, those the filters hide too. Default: the ticked rows shown. */
  readonly checkedCount?: number;
  /** The column headings, beside the check box that ticks every row shown. */
  readonly columns?: ReactNode;
  /** What to do with the ticked rows, beside their count under the list. */
  readonly actions?: ReactNode;
  /** Row height in px. Default 44. */
  readonly rowHeight?: number;
  /** The list's accessible name. */
  readonly label: string;
  readonly emptyText?: ReactNode;
  readonly className?: string;
}

const getKey = (row: CheckRow) => row.id;

/** How long after its answer the host's changed rows may take to arrive. */
const ROWS_FOLLOW_MS = 300;

/**
 * A table of rows to tick, as CheckList.cs: a click anywhere on a row ticks it, Shift+click gives every row from the
 * last one clicked that row's state, Space ticks the focused row and Ctrl+A every row shown. Buttons and boxes inside a
 * row keep their own clicks and keys.
 */
export function CheckList<T extends CheckRow>(props: CheckListProps<T>) {
  const {
    rows,
    getLabel,
    renderRow,
    onTick,
    onOpen,
    columns,
    actions,
    rowHeight = 44,
    label,
    emptyText,
    className,
  } = props;
  const t = useLoc();
  const prefix = useId();
  const getItemId = useCallback((row: T) => `${prefix}${row.id}`, [prefix]);
  const ticked = useMemo(() => new Set(rows.filter((row) => row.isChecked).map(getKey)), [rows]);
  const anchor = useRef<string>(undefined);
  // Ticks the rows may not show yet, so the second of two quick clicks undoes the first instead of repeating it.
  const sent = useRef(new Map<string, { readonly on: boolean }>());

  const isOn = (row: T) => sent.current.get(row.id)?.on ?? row.isChecked;
  const tick = (targets: readonly T[], on: boolean) => {
    const ids = targets.filter((row) => isOn(row) !== on).map(getKey);
    if (ids.length === 0) return;
    const mark = { on };
    for (const id of ids) sent.current.set(id, mark);
    const forget = () => {
      for (const id of ids) if (sent.current.get(id) === mark) sent.current.delete(id);
    };
    // The host answers just before it sends the rows as they are now.
    void onTick(ids, on).then((done) => {
      if (done === undefined) forget();
      else window.setTimeout(forget, ROWS_FOLLOW_MS);
    });
  };
  const toggle = (row: T) => {
    anchor.current = row.id;
    tick([row], !isOn(row));
  };

  const onRowClick = (event: MouseEvent, row: T) => {
    if (isNested(event)) return;
    const from = rows.findIndex(({ id }) => id === anchor.current);
    const first = rows[from];
    // An anchor the filters now hide is no anchor: the row is ticked alone and becomes the next one.
    if (!event.shiftKey || !first || first.id === row.id) {
      toggle(row);
      return;
    }
    const to = rows.indexOf(row);
    tick(rows.slice(Math.min(from, to), Math.max(from, to) + 1), isOn(first));
  };

  const onKeyDown = (event: KeyboardEvent<HTMLDivElement>) => {
    if (event.altKey) return;
    const ctrl = event.ctrlKey || event.metaKey;
    if (event.key === " " && !ctrl) {
      const active = event.currentTarget.getAttribute("aria-activedescendant");
      const row = rows.find((candidate) => getItemId(candidate) === active);
      event.preventDefault();
      if (row) toggle(row);
    } else if (ctrl && !event.shiftKey && event.key.toLowerCase() === "a") {
      event.preventDefault();
      tick(rows, true);
    }
  };

  const all = rows.length > 0 && ticked.size === rows.length;
  return (
    <div className={cx("hud-checklist", className)}>
      <div className="hud-checklist__head">
        <Checkbox
          checked={all}
          indeterminate={!all && ticked.size > 0}
          disabled={rows.length === 0}
          aria-label={t("select_all_shown")}
          title={t("select_all_shown")}
          onCheckedChange={(on) => {
            tick(rows, on);
          }}
        />
        <div className="hud-checklist__cells">{columns}</div>
      </div>
      {/* The kit's own selection is only shown here, never changed: it would follow the arrow keys. */}
      <ListView
        items={rows}
        getKey={getKey}
        getLabel={getLabel}
        getItemId={getItemId}
        selectionMode="multiple"
        selectedKeys={ticked}
        rowHeight={rowHeight}
        label={label}
        emptyText={emptyText ?? ""}
        onKeyDown={onKeyDown}
        onScroll={leaveHiddenField}
        onActivate={onOpen}
        renderItem={(row) => (
          <div
            className="hud-checklist__row"
            onClick={(event) => {
              onRowClick(event, row);
            }}
            onDoubleClick={keepNested}
            onKeyDown={keepNested}
          >
            <span className="hud-checklist__box">{row.isChecked && <Glyph name="check" size={10} />}</span>
            <div className="hud-checklist__cells">{renderRow(row)}</div>
          </div>
        )}
      />
      <div className="hud-checklist__foot">
        <span className="hud-checklist__count" role="status">
          <b>{props.checkedCount ?? ticked.size}</b> {t("selected")}
        </span>
        {actions}
      </div>
    </div>
  );
}

/** Whether the event is from a control inside the row. */
function isNested({ target, currentTarget }: MouseEvent | KeyboardEvent): boolean {
  const control = target instanceof Element ? target.closest("button, input, select, textarea, a[href]") : null;
  // A combo box's list is drawn outside the row, but React still bubbles its events through it.
  return (control !== null && currentTarget.contains(control)) || !currentTarget.contains(target as Node);
}

/** Commits a row's box once it scrolls out of sight: the list then drops the row, and what was typed would go with it. */
function leaveHiddenField({ currentTarget: list }: UIEvent<HTMLDivElement>): void {
  const field = document.activeElement;
  if (!(field instanceof HTMLInputElement) || !list.contains(field)) return;
  const { top, bottom } = field.getBoundingClientRect();
  const view = list.getBoundingClientRect();
  if (bottom <= view.top || top >= view.bottom) list.focus({ preventScroll: true });
}

function keepNested(event: MouseEvent | KeyboardEvent): void {
  if (isNested(event)) event.stopPropagation();
}
