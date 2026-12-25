import { Button, cx, Textbox } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { CheckList } from "../../hud/CheckList";
import { HudNumber } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { MechArt } from "../../hud/MechArt";
import { PageHeader } from "../../hud/PageHeader";
import { SearchBox } from "../../hud/SearchBox";
import { useLoc } from "../../loc";
import { useFolderBox } from "../useFolderBox";

type Mechs = NonNullable<StateOf<typeof contract, "clans.mechs">>;
type Mech = Mechs["rows"][number];

interface PartProps {
  readonly mechs: Mechs;
}

/**
 * The company's 'Mechs, to repair, copy, rename or remove the ticked ones. The view model unticks what the filter
 * hides, so a batch button changes only 'Mechs that are on screen; each says how many that is.
 */
export function ClansMechsPage() {
  const t = useLoc();
  const mechs = host.useHostState("clans.mechs");
  const edit = useHostCommand("clans.mechs.edit");
  const tick = useHostCommand("clans.mechs.tick");
  if (!mechs) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("mechs")}>
        <span id="MechsSummary" className="hud-label star-mechs-summary">
          {mechs.summary}
        </span>
      </PageHeader>
      <section className="hud-panel hud-chamfer hud-list-panel star-mechs-panel">
        <div className="star-mechs-search">
          <SearchBox
            id="Search"
            label={t("clans_filter_mechs")}
            search={mechs.filter}
            onSearch={(filter) => edit({ filter })}
          />
        </div>
        <CheckList
          className="mechs-list star-mechs"
          rows={mechs.rows}
          label={t("mechs")}
          columns={t("variant")}
          rowHeight={100}
          getLabel={getLabel}
          checkedCount={mechs.checkedCount}
          onTick={(ids, on) => tick({ ids, on })}
          renderRow={(mech) => <MechCells mech={mech} />}
          actions={<Actions mechs={mechs} />}
        />
      </section>
    </div>
  );
}

const getLabel = ({ title }: Mech) => title;

function MechCells({ mech }: { readonly mech: Mech }) {
  const t = useLoc();
  return (
    <div className="mechs-row">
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
      <span className="mechs-names">
        <b title={mech.title}>{mech.title}</b>
        <span>{mech.subtitle}</span>
        <span className="star-mechs-gear" title={mech.gear}>
          {mech.gear}
        </span>
      </span>
      {/* Both words are laid out and one is shown, so every tag is as wide as the wider word in this language. */}
      <span className="hud-tag star-mechs-status">
        <span className={cx("star-mechs-ready", mech.isDamaged && "star-mechs-hidden")}>{t("status_ready")}</span>
        <span className={cx("star-mechs-damaged", !mech.isDamaged && "star-mechs-hidden")}>{t("status_damaged")}</span>
      </span>
    </div>
  );
}

function Actions({ mechs }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("clans.mechs.edit");
  const selectAll = useHostCommand("clans.mechs.selectAll");
  const selectDamaged = useHostCommand("clans.mechs.selectDamaged");
  const clear = useHostCommand("clans.mechs.selectNone");
  const repair = useHostCommand("clans.mechs.repair");
  const duplicate = useHostCommand("clans.mechs.duplicate");
  const rename = useHostCommand("clans.mechs.rename");
  const remove = useHostCommand("clans.mechs.remove");
  const name = useFolderBox(mechs.newName, "NewName", (newName) => edit({ newName }));
  const count = mechs.checkedCount;
  const noneTicked = count === 0;
  const counted = (label: string) => (noneTicked ? label : `${label} (${String(count)})`);
  return (
    <>
      <Button id="SelectAll" variant="hud-link" onClick={() => void selectAll({})}>
        {t("select_all")}
      </Button>
      <Button id="SelectDamaged" variant="hud-link" onClick={() => void selectDamaged({})}>
        {t("select_damaged")}
      </Button>
      <Button id="Clear" variant="hud-link" onClick={() => void clear({})}>
        {t("clear")}
      </Button>
      <div className="star-mechs-batch">
        <Button
          id="RepairTicked"
          variant="hud-command"
          icon={<Glyph name="repair" />}
          disabled={noneTicked}
          onClick={() => void repair({})}
        >
          {counted(t("repair"))}
        </Button>
        <div className="star-mechs-pair">
          <HudNumber
            id="Copies"
            fieldClassName="star-mechs-copies"
            aria-label={t("copies_of_each_ticked_mech")}
            title={t("copies_of_each_ticked_mech")}
            value={mechs.copies}
            onCommit={(copies) => edit({ copies })}
          />
          <Button
            id="DuplicateTicked"
            variant="hud"
            icon={<Glyph name="plus" />}
            disabled={noneTicked}
            title={t("adds_copies_with_the_same_loadout_fully_repaired")}
            onClick={() => void duplicate({})}
          >
            {counted(t("duplicate"))}
          </Button>
        </div>
        <div className="star-mechs-pair star-mechs-rename">
          <Textbox
            id="NewName"
            autoComplete="off"
            spellCheck={false}
            placeholder={t("clans_mech_name_hint")}
            aria-label={t("clans_mech_name_hint")}
            {...name.props}
          />
          <Button id="RenameTicked" variant="hud" disabled={noneTicked} onClick={() => void rename({})}>
            {counted(t("rename"))}
          </Button>
        </div>
        <Button
          id="RemoveTicked"
          variant="hud-danger"
          icon={<Glyph name="trash" />}
          disabled={noneTicked}
          onClick={() => void remove({})}
        >
          {counted(t("remove_2"))}
        </Button>
      </div>
    </>
  );
}
