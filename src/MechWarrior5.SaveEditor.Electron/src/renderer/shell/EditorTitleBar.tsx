import { Button, TitleBar, Tooltip, usePlatform } from "@mindattic/electron-react";
import type { MouseEvent } from "react";
import icon from "../../../build/icon.ico";
import { useHostCommand } from "../host";
import { useLoc } from "../loc";
import { WindowButtons } from "./WindowButtons";
import type { GameName, OpenSave } from "./slices";

export interface EditorTitleBarProps {
  /** The game on screen; undefined until the UiHost says. */
  readonly game: GameName | undefined;
  /** That game's save. */
  readonly open: OpenSave | undefined;
}

/** One line: the game tabs on the far left, the open save beside them, the app's name and window buttons on the right. */
export function EditorTitleBar({ game, open }: EditorTitleBarProps) {
  const t = useLoc();
  const { window: api } = usePlatform();

  // The kit's bar only does this itself with its own maximize button.
  const onDoubleClick = (event: MouseEvent) => {
    if (event.target instanceof Element && !event.target.closest("button")) void api?.toggleMaximize();
  };

  return (
    <TitleBar
      className="editor-titlebar"
      minimizable={false}
      maximizable={false}
      closable={false}
      onDoubleClick={onDoubleClick}
      menu={game && <GameTabs game={game} />}
      actions={<WindowButtons />}
    >
      {open?.hasDocument && (
        <Tooltip content={open.fileName} side="bottom" disabled={!open.fileName}>
          <span id="SaveTitle" className="editor-titlebar__save">
            {open.saveTitle}
          </span>
        </Tooltip>
      )}
      {open?.isDirty && (
        <span id="UnsavedChanges" className="editor-titlebar__dirty">
          {t("unsaved_changes")}
        </span>
      )}
      <span className="editor-titlebar__brand">
        <img src={icon} width={20} height={20} alt="" />
        <span>
          <b>MechWarrior 5</b>
          {t("save_editor")}
        </span>
      </span>
    </TitleBar>
  );
}

/** The two games as one linked control; each keeps its own open save. */
function GameTabs({ game }: { readonly game: GameName }) {
  const t = useLoc();
  const setGame = useHostCommand("shell.setGame");
  const tab = (name: GameName, label: string) => (
    <Button
      id={`GameTab-${name}`}
      variant="hud-tab"
      toggle
      pressed={game === name}
      onClick={() => {
        if (game !== name) void setGame({ game: name });
      }}
    >
      {label}
    </Button>
  );
  return (
    <Tooltip content={t("choose_the_game_to_edit")} side="bottom">
      <div className="editor-game-tabs" role="group" aria-label={t("choose_the_game_to_edit")}>
        {tab("mercs", t("mercenaries"))}
        {tab("clans", t("clans"))}
      </div>
    </Tooltip>
  );
}
