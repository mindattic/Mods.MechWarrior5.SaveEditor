import { useHostCommand } from "../host";
import { useLoc } from "../loc";
import { ClansPageView } from "../pages/clans";
import { GameShell } from "./GameShell";
import { SaveButton, Sidebar, type NavItem } from "./Sidebar";
import type { ClansMain, ClansPage } from "./slices";

const pages: readonly NavItem<ClansPage>[] = [
  { page: "resources", label: "resources", glyph: "company" },
  { page: "mechs", label: "mechs", glyph: "mech" },
  { page: "pilots", label: "pilots", glyph: "pilot" },
  { page: "inventory", label: "inventory", glyph: "inventory" },
  { page: "progress", label: "progress", glyph: "faction" },
];

/** The Clans editor. */
export function ClansShell({ main }: { readonly main: ClansMain }) {
  const t = useLoc();
  const navigate = useHostCommand("clans.navigate");
  const setSaveName = useHostCommand("clans.setSaveName");
  const save = useHostCommand("clans.save");
  const browse = useHostCommand("clans.browse");
  const close = useHostCommand("clans.close");

  const sidebar = (
    <Sidebar
      open={main}
      header={
        <>
          <div className="hud-label">{t("campaign_save")}</div>
          <div id="CampaignName" className="editor-sidebar__title">
            {main.saveName}
          </div>
          <div className="hud-label">{t("kerenskies")}</div>
          <div id="Kerenskies" className="hud-readout">
            {main.kerenskiesText}
          </div>
        </>
      }
      pages={pages}
      page={main.page}
      onNavigate={(page) => void navigate({ page })}
      saveNameHint="how_this_save_is_listed_in_the_game_s_load_menu"
      onSaveName={(name) => void setSaveName({ name })}
      onSave={() => void save({})}
    >
      <div className="editor-sidebar__row">
        <SaveButton id="Open" label="open" shortcut="ctrl_o" onClick={() => void browse({})} />
        <SaveButton id="Campaigns" label="campaigns" onClick={() => void close({})} />
      </div>
    </Sidebar>
  );
  return <GameShell sidebar={sidebar} page={<ClansPageView page={main.page} />} toast={main.toast} />;
}
