import { Button } from "@mindattic/electron-react";
import { host, useHostCommand } from "../../host";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";
import { SaveList, toMinute } from "../SaveList";

/** The Clans start page: the saves of every campaign, newest first. */
export function ClansStartPage() {
  const t = useLoc();
  const start = host.useHostState("clans.start");
  const openSave = useHostCommand("clans.start.open");
  const reload = useHostCommand("clans.start.reload");

  if (!start) return null;
  const { folder, saves } = start;

  return (
    <div className="hud-page">
      <PageHeader
        title={t("campaign_saves")}
        note={
          <span title={folder}>
            {t("saves_found_in")} <span id="SaveRoot">{folder}</span>
          </span>
        }
      >
        <Button id="Refresh" variant="hud" onClick={() => void reload({})}>
          {t("refresh")}
        </Button>
      </PageHeader>
      <section className="hud-panel hud-chamfer start-clans">
        {saves.length === 0 ? (
          <p id="NoSaves">{t("no_mechwarrior_5_clans_saves_were_found_here_use")}</p>
        ) : (
          <SaveList
            saves={saves}
            label={t("campaign_saves")}
            rowHeight={62}
            onOpen={(path) => openSave({ path })}
            renderRow={(save, open) => (
              <div className="start-save start-save--clans">
                <div className="start-cell">
                  <div className="start-cell__name">
                    <span>{save.name}</span>
                    {save.isAutoSave && <span className="hud-tag">{t("auto")}</span>}
                  </div>
                  <div className="start-cell__detail">{save.campaign}</div>
                </div>
                <div className="start-save__time">{toMinute(save.savedUtc)} UTC</div>
                <div className="start-save__kerenskies">{save.kerenskies.toLocaleString("en-US")} K</div>
                <Button
                  variant="hud-command"
                  // Enter on the row does the same, so the list stays one tab stop.
                  tabIndex={-1}
                  onClick={open}
                  onDoubleClick={(event) => {
                    event.stopPropagation();
                  }}
                  onKeyDown={(event) => {
                    if (event.key === "Enter" || event.key === " ") event.stopPropagation();
                  }}
                >
                  {t("open")}
                </Button>
              </div>
            )}
          />
        )}
      </section>
    </div>
  );
}
