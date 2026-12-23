import { Button, ListView, Tooltip } from "@mindattic/electron-react";
import { useMemo } from "react";
import { host, useHostCommand } from "../../host";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";
import { SaveList, toMinute } from "../SaveList";

/** The Mercenaries start page: pick a campaign, then one of its saves. */
export function StartPage() {
  const t = useLoc();
  const start = host.useHostState("mercs.start");
  const select = useHostCommand("mercs.start.select");
  const open = useHostCommand("mercs.start.open");
  const rescan = useHostCommand("mercs.start.rescan");
  const browse = useHostCommand("mercs.browse");
  const selectedFolder = start?.selectedFolder;
  const selectedKeys = useMemo(() => new Set(selectedFolder ? [selectedFolder] : []), [selectedFolder]);

  if (!start) return null;
  const { campaigns, saveRoot } = start;
  const campaign = campaigns.find(({ folder }) => folder === selectedFolder);

  return (
    <div className="hud-page">
      <PageHeader
        title={t("select_campaign")}
        note={
          <span title={saveRoot}>
            {t("campaigns_found_in")} <span id="SaveRoot">{saveRoot}</span>
          </span>
        }
      >
        <Button id="Rescan" variant="hud" onClick={() => void rescan({})}>
          {t("rescan")}
        </Button>
        <Button id="Browse" variant="hud-command" icon={<Glyph name="open" />} onClick={() => void browse({})}>
          {t("browse_for_save")}
        </Button>
      </PageHeader>
      {campaigns.length === 0 ? (
        <section id="NoCampaigns" className="hud-panel hud-chamfer start-none">
          <h2>{t("no_campaigns_found")}</h2>
          <p>{t("mw5_mercenaries_keeps_campaign_saves_under_local")}</p>
        </section>
      ) : (
        <div className="start-columns">
          <section className="hud-panel hud-chamfer">
            <div className="start-heading">
              <h2>{t("campaigns")}</h2>
            </div>
            <ListView
              id="CampaignList"
              className="hud-rows start-campaigns"
              items={campaigns}
              getKey={({ folder }) => folder}
              getLabel={({ name }) => name}
              rowHeight={68}
              label={t("campaigns")}
              selectedKeys={selectedKeys}
              onSelectionChange={([folder]) => {
                if (folder !== undefined && folder !== selectedFolder) void select({ folder });
              }}
              renderItem={({ name, saves, companyGameDate }) => (
                <div className="start-cell">
                  <div className="start-cell__name">{name}</div>
                  <div className="start-cell__detail">
                    {saves.length} {t("saves")}
                    {companyGameDate && ` / ${companyGameDate}`}
                  </div>
                </div>
              )}
            />
          </section>
          <section className="hud-panel hud-chamfer">
            <div className="start-heading">
              <h2>
                <span className="start-heading__saves">{t("saves")}</span>
                {campaign && ` // ${campaign.name}`}
              </h2>
              <span className="hud-label">{t("double_click_a_save_to_open_it")}</span>
            </div>
            {campaign && (
              <SaveList
                // Another campaign's saves start unselected, at the top.
                key={campaign.folder}
                saves={campaign.saves}
                label={campaign.name}
                rowHeight={64}
                onOpen={(path) => open({ path })}
                renderRow={(save) => (
                  <div className="start-save">
                    <div className="start-cell">
                      <div className="start-cell__name">
                        <span>{save.name}</span>
                        {save.isAutosave && <span className="hud-tag">{t("auto")}</span>}
                        {save.isEditorSave && (
                          <Tooltip content={t("written_by_this_editor")}>
                            <span className="hud-tag hud-tag--accent">{t("edited")}</span>
                          </Tooltip>
                        )}
                      </div>
                      <div className="start-cell__detail">{save.starSystem}</div>
                    </div>
                    <Fact label={t("game_date")} value={save.gameDate} />
                    <Fact label={t("reputation")} value={save.reputation} />
                    <Fact label={t("saved")} value={toMinute(save.lastWrite)} />
                  </div>
                )}
              />
            )}
          </section>
        </div>
      )}
    </div>
  );
}

/** One labelled value of a save; a missing one shows a dash, never an empty label. */
function Fact({ label, value }: { readonly label: string; readonly value: string | number | null }) {
  return (
    <div className="start-fact">
      <div className="hud-label">{label}</div>
      <div>{value ?? "—"}</div>
    </div>
  );
}
