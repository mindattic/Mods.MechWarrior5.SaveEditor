import { Button, cx } from "@mindattic/electron-react";
import { createContext, use, useEffect, useState, type ReactNode } from "react";
import { host } from "../host";

/** A 'Mech's picture as the slices name it; art.get finds it by asset, else by chassis. */
export interface ArtRef {
  readonly asset: string | null;
  readonly chassis: string;
  /** Its Sarna.net page. */
  readonly sarna: string | null;
}

/** Pictures kept as data URLs, so a list that scrolls doesn't ask for them again. The oldest goes first. */
const kept = new Map<string, string>();
const KEEP = 150;
const loading = new Map<string, Promise<string | null>>();

export interface MechPicture {
  /** The picture's address; undefined until it is loaded, null when the installed games have none. */
  readonly url: string | null | undefined;
}

/** Reads a 'Mech's picture from the installed game through the UiHost. */
export function useMechPicture(art: ArtRef | null): MechPicture {
  const { call } = host.useHostCall("art.get");
  const connected = host.useConnectionState().state === "open";
  // The games' files are still being read when the app opens; once they are, a picture that wasn't found is asked again.
  const gameData = host.useHostState("mercs.main")?.gameDataSummary;
  const asset = art?.asset ?? undefined;
  const chassis = art?.chassis;
  const key = JSON.stringify([asset, chassis]);
  const [loaded, setLoaded] = useState<{ readonly key: string; readonly url: string | null }>();

  useEffect(() => {
    if (!connected || chassis === undefined || kept.has(key)) return;
    let current = true;
    let request = loading.get(key);
    if (!request) {
      request = call({ chassis, asset }).then((result) =>
        result?.data ? keep(key, `data:${result.mime};base64,${result.data}`) : null,
      );
      loading.set(key, request);
      void request.finally(() => loading.delete(key));
    }
    void request.then((url) => {
      if (current) setLoaded({ key, url });
    });
    return () => {
      current = false;
    };
  }, [connected, gameData, key, chassis, asset, call]);

  if (!art) return { url: null };
  return { url: kept.get(key) ?? (loaded?.key === key ? loaded.url : undefined) };
}

/** Asks for every picture again: the Clans settings page may have found better ones than those kept. */
export function forgetPictures(): void {
  kept.clear();
}

function keep(key: string, url: string): string {
  const [oldest] = kept.keys();
  if (oldest !== undefined && kept.size >= KEEP) kept.delete(oldest);
  kept.set(key, url);
  return url;
}

/** Shows a picture large; MechArtLightbox provides it. */
export const ShowMechArt = createContext<(art: ArtRef) => void>(() => undefined);

export interface MechArtProps {
  readonly art: ArtRef | null;
  /** Shown while there is no picture, e.g. the 'Mech's initials. */
  readonly fallback?: ReactNode;
  readonly className?: string;
}

/** A 'Mech's picture, filling its box; a click shows it large. */
export function MechArt({ art, fallback, className }: MechArtProps) {
  const { url } = useMechPicture(art);
  const show = use(ShowMechArt);
  if (!art || !url) return <span className={cx("hud-picture", className)}>{fallback}</span>;
  return (
    <Button
      variant="hud-picture"
      className={className}
      // As in the WPF lists: a list of pictures is no row of tab stops.
      tabIndex={-1}
      aria-label={art.chassis}
      onClick={() => {
        show(art);
      }}
    >
      <img src={url} alt="" draggable={false} />
    </Button>
  );
}
