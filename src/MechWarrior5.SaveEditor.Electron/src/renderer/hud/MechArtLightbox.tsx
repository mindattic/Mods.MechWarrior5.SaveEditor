import { Button, Modal, usePlatform } from "@mindattic/electron-react";
import { useState, type ReactNode } from "react";
import { host } from "../host";
import { useLoc } from "../loc";
import { Glyph } from "./Glyph";
import { ShowMechArt, useMechPicture, type ArtRef } from "./MechArt";

/** Holds the window's one lightbox, for every MechArt inside. */
export function MechArtLightbox({ children }: { readonly children: ReactNode }) {
  const [art, setArt] = useState<ArtRef>();
  // A question from the host takes the picture's place: each would pull the focus back from the other.
  const asked = Boolean(host.useHostState("dialog"));
  return (
    <ShowMechArt value={setArt}>
      {children}
      {art && !asked && (
        <Lightbox
          art={art}
          onClose={() => {
            setArt(undefined);
          }}
        />
      )}
    </ShowMechArt>
  );
}

function Lightbox({ art, onClose }: { readonly art: ArtRef; readonly onClose: () => void }) {
  const t = useLoc();
  const shell = usePlatform();
  const { url } = useMechPicture(art);
  const page = sarnaPage(art.sarna);
  return (
    <Modal
      open
      className="hud-lightbox"
      title={art.chassis}
      showClose={false}
      onClose={onClose}
      footer={
        page && (
          <Button
            id="ViewOnSarna"
            variant="hud-link"
            icon={<Glyph name="link" />}
            onClick={() => {
              shell.openExternal(page);
            }}
          >
            {t("view_on_sarna")}
          </Button>
        )
      }
    >
      <Button
        id="CloseLightbox"
        variant="hud-caption"
        className="hud-lightbox__close"
        aria-label={t("close")}
        onClick={onClose}
      >
        <Glyph name="close" size={11} />
      </Button>
      <div className="hud-lightbox__picture">
        {url ? (
          <img src={url} alt={art.chassis} />
        ) : (
          <span role="status">{t(url === undefined ? "loading_picture" : "no_picture_available")}</span>
        )}
      </div>
    </Modal>
  );
}

/** The address when it is a page of Sarna.net, as SarnaLink.Open checks; nothing else is ever opened. */
function sarnaPage(address: string | null): string | undefined {
  const url = address === null ? null : URL.parse(address);
  return url?.protocol === "https:" && url.host === "www.sarna.net" ? url.href : undefined;
}
