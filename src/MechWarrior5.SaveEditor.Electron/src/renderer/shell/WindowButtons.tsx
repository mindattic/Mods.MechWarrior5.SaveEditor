import { Button, Tooltip, usePlatform } from "@mindattic/electron-react";
import { useEffect, useState } from "react";
import { Glyph, type GlyphName } from "../hud/Glyph";
import { useLoc } from "../loc";

/** Minimize, maximize or restore, and close, through the kit's window API; the kit's own buttons speak only English. */
export function WindowButtons() {
  const t = useLoc();
  const { window: api } = usePlatform();
  const [maximized, setMaximized] = useState(false);

  useEffect(() => {
    if (!api) return;
    const off = api.onMaximizedChange(setMaximized);
    void api.isMaximized().then(setMaximized);
    return off;
  }, [api]);

  if (!api) return null;
  const button = (id: string, label: string, glyph: GlyphName, onClick: () => void, className?: string) => (
    <Tooltip content={label} side="bottom">
      <Button id={id} variant="hud-caption" className={className} aria-label={label} onClick={onClick}>
        <Glyph name={glyph} size={11} />
      </Button>
    </Tooltip>
  );
  return (
    <>
      {button("Minimize", t("minimize"), "minimize", () => void api.minimize())}
      {button("Maximize", t("maximize"), maximized ? "restore" : "maximize", () => void api.toggleMaximize())}
      {button("Close", t("close"), "close", () => void api.close(), "hud-btn--caption-close")}
    </>
  );
}
