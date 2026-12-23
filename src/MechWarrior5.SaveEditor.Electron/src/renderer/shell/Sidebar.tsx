import { Button, Textbox, Tooltip } from "@mindattic/electron-react";
import { useState, type ReactNode } from "react";
import { Glyph, type GlyphName } from "../hud/Glyph";
import { useLoc, type LocKey } from "../loc";
import type { OpenSave } from "./slices";

export interface NavItem<P extends string> {
  readonly page: P;
  readonly label: LocKey;
  readonly glyph: GlyphName;
}

export interface SidebarProps<P extends string> {
  readonly open: OpenSave;
  /** What the open save is, above the pages; shown only with one open. */
  readonly header: ReactNode;
  /** The pages that need an open save; Settings, which doesn't, sits below them. */
  readonly pages: readonly NavItem<P>[];
  readonly page: P | "settings";
  readonly onNavigate: (page: P | "settings") => void;
  /** Where the game shows the save's name, for the box's tooltip. */
  readonly saveNameHint: LocKey;
  readonly onSaveName: (name: string) => void;
  readonly onSave: () => void;
  /** The rest of the save buttons, in rows under Save. */
  readonly children: ReactNode;
}

/** The navigation rail: the open save, the game's pages, then the save's name and its buttons. */
export function Sidebar<P extends string>(props: SidebarProps<P>) {
  const { open, header, pages, page, onNavigate, saveNameHint, onSaveName, onSave, children } = props;
  const t = useLoc();
  const item = ({ page: target, label, glyph }: NavItem<P | "settings">, disabled = false) => (
    <Button
      key={target}
      id={`Nav-${target}`}
      variant="hud-nav"
      disabled={disabled}
      aria-current={page === target ? "page" : undefined}
      icon={<Glyph name={glyph} size={16} />}
      onClick={() => {
        onNavigate(target);
      }}
    >
      {t(label)}
    </Button>
  );
  return (
    <aside className="editor-sidebar">
      {open.hasDocument && <div className="editor-sidebar__header">{header}</div>}
      <nav className="editor-sidebar__nav">
        {pages.map((entry) => item(entry, !open.hasDocument))}
        <div className="editor-sidebar__gap" />
        {item({ page: "settings", label: "settings", glyph: "repair" })}
      </nav>
      <div className="editor-sidebar__save">
        {open.hasDocument && (
          <>
            {open.isOriginal && (
              <p id="OriginalSaveNote" className="editor-sidebar__original hud-chamfer">
                {t("original_game_save_saving_creates_a_new_save_thi")}
              </p>
            )}
            <SaveName key={open.fileName} name={open.saveName} hint={saveNameHint} onChange={onSaveName} />
          </>
        )}
        <Tooltip content={t("ctrl_s_original_game_saves_are_never_overwritten")}>
          <Button
            id="Save"
            variant="hud-command"
            disabled={!open.hasDocument}
            icon={<Glyph name="save" />}
            onClick={onSave}
          >
            {open.saveLabel}
          </Button>
        </Tooltip>
        {children}
      </div>
    </aside>
  );
}

interface SaveNameProps {
  readonly name: string;
  readonly hint: LocKey;
  readonly onChange: (name: string) => void;
}

/** The name the save has in the game's load menu, sent as it is typed. */
function SaveName({ name, hint, onChange }: SaveNameProps) {
  const t = useLoc();
  // While typing, the box shows its own text: the slice's answer to an earlier key must not undo a later one.
  const [draft, setDraft] = useState<string>();
  return (
    <>
      <label className="hud-label" htmlFor="SaveName">
        {t("save_name_load_menu")}
      </label>
      {/* A long name doesn't fit the box, so the tooltip carries all of it. */}
      <Tooltip
        content={
          <>
            <b>{draft ?? name}</b>
            <div className="editor-sidebar__hint">{t(hint)}</div>
          </>
        }
      >
        <Textbox
          id="SaveName"
          fieldClassName="editor-sidebar__name"
          value={draft ?? name}
          placeholder={t("name_shown_in_the_game")}
          onValueChange={(next) => {
            setDraft(next);
            onChange(next);
          }}
          onBlur={() => {
            setDraft(undefined);
          }}
        />
      </Tooltip>
    </>
  );
}

export interface SaveButtonProps {
  readonly id: string;
  readonly label: LocKey;
  /** Its keyboard shortcut, as a tooltip. */
  readonly shortcut?: LocKey;
  readonly disabled?: boolean;
  readonly onClick: () => void;
}

/** One of the plain buttons under Save. */
export function SaveButton({ id, label, shortcut, disabled, onClick }: SaveButtonProps) {
  const t = useLoc();
  return (
    <Tooltip content={shortcut && t(shortcut)} disabled={!shortcut}>
      <Button id={id} variant="hud" disabled={disabled} onClick={onClick}>
        {t(label)}
      </Button>
    </Tooltip>
  );
}
