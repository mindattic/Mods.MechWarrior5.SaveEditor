import { Button, Checkbox, cx, Textbox, usePlatform } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import { useEffect, useMemo, useRef, useState } from "react";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { CheckList } from "../../hud/CheckList";
import { HudCombo, HudNumber } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import type { DialogRequest } from "../../hud/hostDialog";
import { MechArt } from "../../hud/MechArt";
import { MessageDialog } from "../../hud/MessageDialog";
import { PageHeader } from "../../hud/PageHeader";
import { sarnaPage } from "../../hud/sarna";
import { useLoc } from "../../loc";

type Mechs = NonNullable<StateOf<typeof contract, "mercs.mechs">>;
type HangarMech = Mechs["hangar"][number];
type CatalogMech = Mechs["catalog"][number];

interface PartProps {
  readonly mechs: Mechs;
}

/**
 * The company's 'Mechs, and every variant to add to cold storage. The view model filters and sorts both lists, and
 * unticks what a filter hides: a batch button changes only ticked 'Mechs that are on screen.
 */
export function MechsPage() {
  const t = useLoc();
  const mechs = host.useHostState("mercs.mechs");
  if (!mechs) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("mech_logistics")} />
      <div className="mechs-columns">
        <Hangar mechs={mechs} />
        <Requisition mechs={mechs} />
      </div>
      <LabNotice />
    </div>
  );
}

const getLabel = ({ code, title }: HangarMech | CatalogMech) => `${code} ${title}`;

function Hangar({ mechs }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.mechs.edit");
  const tick = useHostCommand("mercs.mechs.tickHangar");
  const selectAll = useHostCommand("mercs.mechs.selectAllHangar");
  const clear = useHostCommand("mercs.mechs.clearHangarSelection");
  const editLoadout = useHostCommand("mercs.mechs.editLoadout");
  const repair = useHostCommand("mercs.mechs.repairSelected");
  const repairAll = useHostCommand("mercs.mechs.repairAll");
  const reset = useHostCommand("mercs.mechs.resetSelected");
  const remove = useHostCommand("mercs.mechs.removeSelected");
  const noneTicked = mechs.hangarSelectedCount === 0;
  return (
    <section className="hud-panel hud-chamfer mechs-panel">
      <header className="mechs-head">
        <h2>{t("company_hangar")}</h2>
        <span id="HangarCounts" className="hud-label">
          {t("bay").trim()} <b>{mechs.bayCount}</b> {t("cold").trim()} <b>{mechs.coldCount}</b>
        </span>
      </header>
      <div className="mechs-only">
        <Checkbox
          id="ColdStorageOnly"
          checked={mechs.showColdStorageOnly}
          onCheckedChange={(on) => void edit({ showColdStorageOnly: on })}
        >
          {t("cold_storage_only")}
        </Checkbox>
      </div>
      <CheckList
        className="mechs-list mechs-hangar"
        rows={mechs.hangar}
        label={t("company_hangar")}
        columns={t("variant")}
        rowHeight={76}
        getLabel={getLabel}
        checkedCount={mechs.hangarSelectedCount}
        onTick={(ids, on) => tick({ ids, on })}
        onOpen={({ id }) => void editLoadout({ id })}
        renderRow={(mech) => (
          <div className="mechs-row" title={t("double_click_a_mech_to_open_it_in_the_mech_lab")}>
            <Portrait mech={mech} />
            <Names mech={mech} />
            <span className="mechs-tags">
              <span className="hud-tag">
                {mech.isColdStorage && <Glyph name="snowflake" size={11} />}
                {mech.location}
              </span>
              {mech.isNew && <span className="hud-tag hud-tag--accent">{t("new")}</span>}
            </span>
          </div>
        )}
        actions={
          <>
            <Button id="SelectAllHangar" variant="hud-link" onClick={() => void selectAll({})}>
              {t("select_all")}
            </Button>
            <Button id="ClearHangar" variant="hud-link" onClick={() => void clear({})}>
              {t("clear")}
            </Button>
            <div className="mechs-batch">
              <Button
                id="EditLoadout"
                variant="hud-command"
                disabled={noneTicked}
                title={t("weapons_equipment_and_armor_for_the_ticked_mech_")}
                onClick={() => void editLoadout({})}
              >
                {t("edit_loadout")}
              </Button>
              <Button
                id="RepairTicked"
                variant="hud"
                icon={<Glyph name="repair" />}
                disabled={noneTicked}
                title={t("restore_armor_structure_and_component_health")}
                onClick={() => void repair({})}
              >
                {t("repair")}
              </Button>
              <Button
                id="RepairAll"
                variant="hud"
                icon={<Glyph name="repair" />}
                title={t("repair_every_mech_the_company_owns")}
                onClick={() => void repairAll({})}
              >
                {t("repair_all")}
              </Button>
              <Button
                id="StockLoadout"
                variant="hud"
                icon={<Glyph name="reset" />}
                disabled={noneTicked}
                title={t("replace_the_loadout_with_the_factory_configurati")}
                onClick={() => void reset({})}
              >
                {t("stock_loadout")}
              </Button>
              <Button
                id="RemoveTicked"
                variant="hud-danger"
                icon={<Glyph name="trash" />}
                disabled={noneTicked}
                title={t("remove_selected_cold_storage_mechs")}
                onClick={() => void remove({})}
              >
                {t("remove_2")}
              </Button>
            </div>
          </>
        }
      />
    </section>
  );
}

function Requisition({ mechs }: PartProps) {
  const t = useLoc();
  const shell = usePlatform();
  const edit = useHostCommand("mercs.mechs.edit");
  const tick = useHostCommand("mercs.mechs.tickCatalog");
  const selectAll = useHostCommand("mercs.mechs.selectAllVisible");
  const clear = useHostCommand("mercs.mechs.clearSelection");
  const add = useHostCommand("mercs.mechs.addSelected");
  return (
    <section className="hud-panel hud-chamfer mechs-panel mechs-requisition">
      <header className="mechs-head">
        <h2>{t("requisition_add_to_cold_storage")}</h2>
        <span id="ShownCount" className="hud-label">
          <b>{mechs.catalog.length}</b> {t("shown")}
        </span>
      </header>
      <Filters mechs={mechs} />
      <CheckList
        className="mechs-list mechs-catalog"
        rows={mechs.catalog}
        label={t("requisition_add_to_cold_storage")}
        columns={
          <div className="mechs-row">
            <span className="mechs-variant">{t("variant")}</span>
            <span className="mechs-extra">{t("tons")}</span>
            <span className="mechs-extra">{t("class")}</span>
            <span>{t("source")}</span>
            <span>{t("owned")}</span>
          </div>
        }
        rowHeight={76}
        getLabel={getLabel}
        checkedCount={mechs.selectedCount}
        onTick={(ids, on) => tick({ ids, on })}
        renderRow={(mech) => {
          const page = sarnaPage(mech.art?.sarna);
          return (
            <div className="mechs-row">
              <Portrait mech={mech} />
              <Names mech={mech} />
              <b className="mechs-extra mechs-tons">{mech.tons}</b>
              <span className="mechs-extra mechs-class">{mech.classLabel}</span>
              <span
                className={cx("hud-tag", mech.dlcCode && (mech.isDlcOwned ? "mechs-dlc" : "mechs-dlc--missing"))}
                title={mech.dlcName ?? undefined}
              >
                {mech.dlcCode ?? t("base")}
              </span>
              <b className={cx("mechs-owned", mech.ownedCount === 0 && "mechs-owned--none")}>
                <span>x</span>
                {mech.ownedCount}
              </b>
              {page && (
                <Button
                  variant="hud-link"
                  // As the pictures: a list of links is no row of tab stops.
                  tabIndex={-1}
                  title={t("open_on_sarna")}
                  aria-label={t("open_on_sarna")}
                  onClick={() => {
                    shell.openExternal(page);
                  }}
                >
                  <Glyph name="link" size={15} />
                </Button>
              )}
            </div>
          );
        }}
        actions={
          <>
            <Button
              id="SelectAllShown"
              variant="hud-link"
              title={t("ctrl_a_in_the_list")}
              onClick={() => void selectAll({})}
            >
              {t("select_all_shown")}
            </Button>
            <Button id="ClearCatalog" variant="hud-link" onClick={() => void clear({})}>
              {t("clear")}
            </Button>
            <div className="mechs-add">
              <label className="hud-label" htmlFor="Copies">
                {t("copies_each")}
              </label>
              <HudNumber
                id="Copies"
                fieldClassName="mechs-copies"
                value={mechs.copies}
                onCommit={(copies) => edit({ copies })}
              />
              <Button
                id="AddTicked"
                variant="hud-command"
                icon={<Glyph name="plus" />}
                disabled={mechs.selectedCount === 0}
                onClick={() => void add({})}
              >
                {`${t("add")} ${String(mechs.selectedCount)} ${t("to_cold_storage")}`}
              </Button>
            </div>
          </>
        }
      />
    </section>
  );
}

function Filters({ mechs }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.mechs.edit");
  const clearFilters = useHostCommand("mercs.mechs.clearFilters");
  const { light, medium, heavy, assault, heroesOnly, ownedDlcOnly } = mechs;
  const sources = useMemo(() => mechs.sources.map((label, index) => ({ key: String(index), label })), [mechs.sources]);
  return (
    <div className="mechs-filters">
      <SearchBox search={mechs.search} onSearch={(search) => edit({ search })} />
      <HudCombo
        id="Source"
        aria-label={t("source")}
        choices={sources}
        value={String(mechs.source)}
        onValueChange={(key) => void edit({ source: Number(key) })}
      />
      <div className="mechs-chips">
        <Button id="Light" variant="hud-chip" toggle pressed={light} onClick={() => void edit({ light: !light })}>
          {t("light")}
        </Button>
        <Button id="Medium" variant="hud-chip" toggle pressed={medium} onClick={() => void edit({ medium: !medium })}>
          {t("medium")}
        </Button>
        <Button id="Heavy" variant="hud-chip" toggle pressed={heavy} onClick={() => void edit({ heavy: !heavy })}>
          {t("heavy")}
        </Button>
        <Button
          id="Assault"
          variant="hud-chip"
          toggle
          pressed={assault}
          onClick={() => void edit({ assault: !assault })}
        >
          {t("assault")}
        </Button>
        <Button
          id="HeroesOnly"
          variant="hud-chip"
          toggle
          pressed={heroesOnly}
          onClick={() => void edit({ heroesOnly: !heroesOnly })}
        >
          {t("heroes")}
        </Button>
        <Button
          id="OwnedDlcOnly"
          variant="hud-chip"
          toggle
          pressed={ownedDlcOnly}
          disabled={!mechs.hasDlcInfo}
          title={t("hide_mechs_from_dlc_this_campaign_doesn_t_have")}
          onClick={() => void edit({ ownedDlcOnly: !ownedDlcOnly })}
        >
          {t("owned_dlc_only")}
        </Button>
        <Button id="ResetFilters" variant="hud-link" onClick={() => void clearFilters({})}>
          {t("reset_filters")}
        </Button>
      </div>
    </div>
  );
}

const SEARCH_DELAY_MS = 120;

interface SearchBoxProps {
  readonly search: string;
  readonly onSearch: (search: string) => Promise<unknown>;
}

/** Searches while typing, once the keys pause; leaving the box doesn't wait for that. */
function SearchBox({ search, onSearch }: SearchBoxProps) {
  const t = useLoc();
  const [draft, setDraft] = useState<string>();
  const timer = useRef<number>(undefined);
  useEffect(
    () => () => {
      window.clearTimeout(timer.current);
    },
    [],
  );

  const send = (text: string) => {
    window.clearTimeout(timer.current);
    timer.current = undefined;
    void onSearch(text).then(() => {
      setDraft((now) => (now === text ? undefined : now));
    });
  };
  return (
    <Textbox
      id="Search"
      autoComplete="off"
      spellCheck={false}
      prefix={<Glyph name="search" />}
      placeholder={t("search_code_chassis_hero_or_dlc")}
      aria-label={t("search_code_chassis_hero_or_dlc")}
      value={draft ?? search}
      onValueChange={(text) => {
        setDraft(text);
        window.clearTimeout(timer.current);
        timer.current = window.setTimeout(() => {
          send(text);
        }, SEARCH_DELAY_MS);
      }}
      onBlur={() => {
        if (draft !== undefined && timer.current !== undefined) send(draft);
      }}
    />
  );
}

interface RowPartProps {
  readonly mech: HangarMech | CatalogMech;
}

/** The game's own picture, or a badge with the chassis initials while there is none. */
function Portrait({ mech }: RowPartProps) {
  return (
    <MechArt
      className="mechs-portrait"
      art={mech.art}
      fallback={
        <span className="mechs-initials">
          <svg viewBox="-1 -1 58 50" aria-hidden="true">
            <path d="M14,0 L42,0 L56,24 L42,48 L14,48 L0,24 Z" />
          </svg>
          <b>{mech.initials}</b>
        </span>
      }
    />
  );
}

function Names({ mech }: RowPartProps) {
  return (
    <span className="mechs-names">
      <b className="mechs-code">{mech.code}</b>
      <b title={mech.title}>{mech.title}</b>
      <span>{mech.subtitle}</span>
    </span>
  );
}

/**
 * Stands in for the Mech Lab until M5SE-T258 builds it: says so and closes the one the UiHost opened, which would
 * otherwise refuse every other command.
 */
function LabNotice() {
  const t = useLoc();
  const lab = host.useHostState("mercs.lab");
  const cancel = useHostCommand("mercs.lab.cancel");
  if (!lab) return null;
  const request: DialogRequest = {
    id: "lab",
    kind: "message",
    tone: "info",
    title: t("mech_lab"),
    message: `${lab.title}\n\n${t("mech_lab_not_built")}`,
    confirmText: t("close"),
  };
  return <MessageDialog request={request} onAnswer={() => void cancel({})} />;
}
