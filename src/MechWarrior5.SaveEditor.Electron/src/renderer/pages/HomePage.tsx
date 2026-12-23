import { EmptyState } from "@mindattic/electron-react";
import { host } from "../host";

const gameNames = { mercs: "Mercenaries", clans: "Clans" };

/** Stands in for both games' shells (M5SE-T239): shows that the UiHost is connected and publishing. */
export function HomePage() {
  const connection = host.useConnectionState();
  const shell = host.useHostState("shell");
  const mercs = host.useHostState("mercs.main");
  const clans = host.useHostState("clans.main");
  const page = shell?.game === "clans" ? clans?.page : mercs?.page;
  const connected = connection.state === "open" && shell !== undefined;
  return (
    <EmptyState
      id="ConnectionPlaceholder"
      title={connected ? "Connected to the UiHost" : "Connecting to the UiHost..."}
      description={
        connected
          ? `Game: ${gameNames[shell.game]}, page: ${page ?? "none"}, language: ${shell.language}`
          : `Connection: ${connection.state}`
      }
    />
  );
}
