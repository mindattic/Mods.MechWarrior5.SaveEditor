import { ConnectionBanner } from "@mindattic/electron-shell";
import { useEffect, useLayoutEffect } from "react";
import { host } from "../host";
import { HostDialogs } from "../hud/HostDialogs";
import { MechArtLightbox } from "../hud/MechArtLightbox";
import { LocProvider } from "../loc";
import { ClansShell } from "./ClansShell";
import { EditorTitleBar } from "./EditorTitleBar";
import { MercsShell } from "./MercsShell";

/** The one window: the title bar over the shell of the game on screen, in that game's palette and the chosen language. */
export function EditorWindow() {
  const shell = host.useHostState("shell");
  const mercs = host.useHostState("mercs.main");
  const clans = host.useHostState("clans.main");
  const game = shell?.game;
  const theme = shell?.theme;
  const open = game === "clans" ? clans : mercs;
  const title = open?.windowTitle;

  useLayoutEffect(() => {
    if (theme) document.documentElement.dataset.game = theme;
  }, [theme]);
  useEffect(() => {
    if (title) document.title = title;
  }, [title]);

  return (
    <LocProvider language={shell?.language}>
      <MechArtLightbox>
        <div className="editor-window">
          <EditorTitleBar game={game} open={open} />
          <ConnectionBanner />
          {game === "mercs" && mercs && <MercsShell main={mercs} />}
          {game === "clans" && clans && <ClansShell main={clans} />}
        </div>
      </MechArtLightbox>
      <HostDialogs />
    </LocProvider>
  );
}
