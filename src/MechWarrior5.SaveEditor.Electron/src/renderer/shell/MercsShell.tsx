import { useHostCommand } from "../host";
import { useLoc } from "../loc";
import { MercsPageView } from "../pages/mercs";
import { GameShell } from "./GameShell";
import { SaveButton, Sidebar, type NavItem } from "./Sidebar";
import type { MercsMain, MercsPage } from "./slices";

const pages: readonly NavItem<MercsPage>[] = [
  { page: "company", label: "company", glyph: "company" },
  { page: "mechs", label: "mechs", glyph: "mech" },
  { page: "inventory", label: "inventory", glyph: "inventory" },
  { page: "pilots", label: "pilots", glyph: "pilot" },
  { page: "factions", label: "factions", glyph: "faction" },
];

/** The Mercenaries editor. */
export function MercsShell({ main }: { readonly main: MercsMain }) {
  const t = useLoc();
  const navigate = useHostCommand("mercs.navigate");
  const setSaveName = useHostCommand("mercs.setSaveName");
  const save = useHostCommand("mercs.save");
  const saveAs = useHostCommand("mercs.saveAs");
  const browse = useHostCommand("mercs.browse");
  const close = useHostCommand("mercs.close");
  const { company } = main;
  const version = company?.gameVersion;

  const sidebar = (
    <Sidebar
      open={main}
      header={
        company && (
          <>
            <div className="hud-label">{t("mercenary_company")}</div>
            <div id="CompanyName" className="editor-sidebar__title">
              {company.name}
            </div>
            <div className="hud-label">{t("c_bills")}</div>
            <div id="CBills" className="hud-readout">
              {company.cBillsText}
            </div>
            <div id="CampaignDate" className="editor-sidebar__date">
              {company.campaignDate}
            </div>
          </>
        )
      }
      pages={pages}
      page={main.page}
      onNavigate={(page) => void navigate({ page })}
      saveNameHint="how_this_save_is_listed_in_mw5_s_load_menu"
      onSaveName={(name) => void setSaveName({ name })}
      onSave={() => void save({})}
    >
      <div className="editor-sidebar__row">
        <SaveButton
          id="SaveAs"
          label="save_as"
          shortcut="ctrl_shift_s"
          disabled={!main.hasDocument}
          onClick={() => void saveAs({})}
        />
        <SaveButton id="Open" label="open" shortcut="ctrl_o" onClick={() => void browse({})} />
      </div>
      {main.hasDocument && <SaveButton id="Campaigns" label="campaigns" onClick={() => void close({})} />}
    </Sidebar>
  );
  return (
    <GameShell
      sidebar={sidebar}
      page={<MercsPageView page={main.page} />}
      toast={main.toast}
      facts={[main.gameDataSummary, main.dlcSummary, version ? `GAME v${version}` : ""]}
    />
  );
}
