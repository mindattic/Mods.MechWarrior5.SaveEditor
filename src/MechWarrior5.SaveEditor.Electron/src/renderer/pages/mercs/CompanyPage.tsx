import { Button, Checkbox, cx, Textbox } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { HudCombo, HudNumber } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";
import { useFolderBox } from "../useFolderBox";

type Company = NonNullable<StateOf<typeof contract, "mercs.company">>;

/** The open save's company: its name, reputation and money, the calendar, and what its DLCs add. */
export function CompanyPage() {
  const t = useLoc();
  const company = host.useHostState("mercs.company");
  if (!company) return null;

  return (
    <div className="hud-page">
      <PageHeader title={t("company_overview")} />
      <div className="company-columns">
        <div className="company-column">
          <section className="hud-panel hud-chamfer company-fill">
            <div className="company-scroll">
              <Identity company={company} />
              <Transfer />
              {company.hasCantinas && <Cantinas unlocked={company.cantinasUnlocked} />}
              {company.hasArenaFame && <ArenaFame company={company} />}
              {company.hasCareers && <Careers company={company} />}
              {company.hasMechTraits && <MechTraits company={company} />}
            </div>
          </section>
          <section className="hud-panel hud-chamfer">
            <h2>{t("assets")}</h2>
            <dl className="company-assets">
              <Asset id="MechBayCount" label={t("mechbay")} count={company.mechBayCount} />
              <Asset id="ColdStorageCount" label={t("cold_storage")} count={company.coldStorageCount} />
              <Asset id="PilotCount" label={t("pilots")} count={company.pilotCount} />
              <Asset id="ItemCount" label={t("items")} count={company.itemCount} />
            </dl>
          </section>
        </div>
        <div className="company-column">
          <Finances company={company} />
          <section className="hud-panel hud-chamfer company-fill">
            <h2>{t("dlc_content")}</h2>
            <p id="DlcNote">{company.dlcNote}</p>
            <ul id="Dlcs" className="company-dlcs company-scroll">
              {company.dlcs.map(({ code, name, owned }) => (
                <li key={code}>
                  <span className="hud-tag" title={name}>
                    {code}
                  </span>
                  <span className="company-dlcs__name" title={name}>
                    {name}
                  </span>
                  <b className={cx(owned && "company-owned")}>
                    {t(owned ? "company_active" : "company_not_in_campaign")}
                  </b>
                </li>
              ))}
            </ul>
          </section>
        </div>
      </div>
    </div>
  );
}

function Asset({ id, label, count }: { readonly id: string; readonly label: string; readonly count: number }) {
  return (
    <div>
      <dt className="hud-label">{label}</dt>
      <dd id={id} className="hud-readout">
        {count}
      </dd>
    </div>
  );
}

interface PartProps {
  readonly company: Company;
}

function Identity({ company }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.company.edit");
  const moveDate = useHostCommand("mercs.company.moveDate");
  const name = useFolderBox(company.companyName, "EditCompanyName", (companyName) => edit({ companyName }));
  const date = useFolderBox(company.dateText, "EditDate", (dateText) => edit({ dateText }));
  return (
    <>
      <h2>{t("identity")}</h2>
      <label className="hud-label" htmlFor="EditCompanyName">
        {t("company_name")}
      </label>
      <Textbox id="EditCompanyName" className="company-name" spellCheck={false} {...name.props} />
      <label className="hud-label" htmlFor="EditReputation">
        {t("reputation")}
      </label>
      <HudNumber
        id="EditReputation"
        fieldClassName="company-reputation"
        value={company.reputation}
        onCommit={(reputation) => edit({ reputation })}
      />
      <label className="hud-label" htmlFor="EditDate">
        {t("campaign_date")}
      </label>
      <div id="ShownDate" className="company-date">
        {company.campaignDate}
      </div>
      <div className="company-row">
        <Textbox
          id="EditDate"
          fieldClassName="company-date-box"
          placeholder={t("yyyy_mm_dd")}
          spellCheck={false}
          {...date.props}
        />
        <Button
          id="MoveDate"
          variant="hud"
          title={t("shifts_today_and_every_dated_event_together_so_t")}
          // The host moves to the date it was last given, so what is in the box goes first.
          onClick={() => void date.commit().then((accepted) => (accepted ? moveDate({}) : undefined))}
        >
          {t("move_calendar")}
        </Button>
      </div>
    </>
  );
}

function Transfer() {
  const t = useLoc();
  const exportCompany = useHostCommand("mercs.company.export");
  const importCompany = useHostCommand("mercs.company.import");
  return (
    <>
      <h2>{t("transfer")}</h2>
      <p>{t("move_mechs_pilots_and_stock_between_campaigns")}</p>
      <div className="company-row">
        <Button id="ExportCompany" variant="hud" onClick={() => void exportCompany({})}>
          {t("export_company")}
        </Button>
        <Button id="ImportCompany" variant="hud" onClick={() => void importCompany({})}>
          {t("import_company")}
        </Button>
      </div>
    </>
  );
}

function Cantinas({ unlocked }: { readonly unlocked: boolean }) {
  const t = useLoc();
  const edit = useHostCommand("mercs.company.edit");
  return (
    <>
      <h2>{t("cantinas")}</h2>
      <Checkbox
        id="CantinasUnlocked"
        checked={unlocked}
        title={t("opens_the_cantinas_without_waiting_for_the_story")}
        onCheckedChange={(on) => {
          void edit({ cantinasUnlocked: on });
        }}
      >
        {t("cantinas_unlocked")}
      </Checkbox>
    </>
  );
}

/** DLC 6: the ranks come from the game's fame table, or a mod's. */
function ArenaFame({ company }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.company.edit");
  const nextRank = useHostCommand("mercs.company.arenaNextRank");
  const maxRank = useHostCommand("mercs.company.arenaMaxRank");
  return (
    <>
      <h2>{t("arena_fame")}</h2>
      <div className="company-points">
        <span id="ArenaFameText">{company.arenaFameText}</span>
        <HudNumber
          id="EditArenaFame"
          aria-label={t("arena_fame")}
          value={company.arenaFame}
          onCommit={(arenaFame) => edit({ arenaFame })}
        />
        <Button id="ArenaNextRank" variant="hud" onClick={() => void nextRank({})}>
          {t("arena_next_rank")}
        </Button>
        <Button id="ArenaMaxRank" variant="hud" onClick={() => void maxRank({})}>
          {t("max")}
        </Button>
      </div>
      <p>{t("arena_fame_hint")}</p>
    </>
  );
}

/** Points per Cantina career path; levels and rewards come from the game and its mods. */
function Careers({ company }: PartProps) {
  const t = useLoc();
  const setCareer = useHostCommand("mercs.company.setCareer");
  const nextLevel = useHostCommand("mercs.company.careerNextLevel");
  const max = useHostCommand("mercs.company.careerMax");
  const maxAll = useHostCommand("mercs.company.maxCareers");
  return (
    <>
      <div className="company-heading">
        <h2>{t("career_paths")}</h2>
        <Button id="MaxCareers" variant="hud" onClick={() => void maxAll({})}>
          {t("career_max_all")}
        </Button>
      </div>
      <p>{t("career_hint")}</p>
      {company.careersNeedStart && (
        <p id="CareersNeedStart" className="company-warning">
          {t("career_not_started")}
        </p>
      )}
      <ul className="company-careers">
        {company.careers.map(({ name, points, levelText, canEdit }, index) => (
          <li key={index} className={cx("company-points", !canEdit && "company-off")}>
            <div>
              <strong>{name}</strong>
              <div className="company-careers__level">{levelText}</div>
            </div>
            <HudNumber
              id={`EditCareer-${String(index)}`}
              aria-label={name}
              value={points}
              disabled={!canEdit}
              onCommit={(to) => setCareer({ index, points: to })}
            />
            <Button
              id={`CareerNext-${String(index)}`}
              variant="hud"
              disabled={!canEdit}
              onClick={() => void nextLevel({ index })}
            >
              {t("career_next")}
            </Button>
            <Button
              id={`CareerMax-${String(index)}`}
              variant="hud"
              disabled={!canEdit}
              onClick={() => void max({ index })}
            >
              {t("max")}
            </Button>
          </li>
        ))}
      </ul>
    </>
  );
}

/** The 'Mech traits the whole company has unlocked. */
function MechTraits({ company }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.company.edit");
  const unlock = useHostCommand("mercs.company.unlockTrait");
  const lock = useHostCommand("mercs.company.lockTrait");
  return (
    <>
      <h2>{t("mech_traits_unlocked")}</h2>
      {company.unlockedTraits.length > 0 && (
        <ul id="UnlockedTraits" className="company-traits">
          {company.unlockedTraits.map(({ key, label }, index) => (
            <li key={index} className="hud-tag">
              {label}
              <Button
                variant="hud-link"
                title={t("remove")}
                aria-label={`${t("remove")} ${label}`}
                onClick={() => void lock({ asset: key })}
              >
                <Glyph name="close" size={9} />
              </Button>
            </li>
          ))}
        </ul>
      )}
      <div className="company-row">
        <HudCombo
          id="TraitToUnlock"
          className="company-trait-box"
          aria-label={t("pick_a_trait_to_unlock")}
          placeholder={t("pick_a_trait_to_unlock")}
          choices={company.traitChoices}
          value={company.unlockToAdd ?? undefined}
          onValueChange={(unlockToAdd) => void edit({ unlockToAdd })}
        />
        <Button id="UnlockTrait" variant="hud" onClick={() => void unlock({})}>
          {t("add")}
        </Button>
      </div>
    </>
  );
}

const amounts = [
  { label: "1m", amount: 1_000_000 },
  { label: "10m", amount: 10_000_000 },
  { label: "100m", amount: 100_000_000 },
] as const;

function Finances({ company }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.company.edit");
  const add = useHostCommand("mercs.company.addCBills");
  const max = useHostCommand("mercs.company.maxCBills");
  return (
    <section className="hud-panel hud-chamfer">
      <h2>{t("finances")}</h2>
      <div className="hud-label">{t("available_c_bills")}</div>
      <div id="CBillsText" className="hud-readout company-cbills">
        {company.cBillsText}
      </div>
      <label className="hud-label" htmlFor="EditCBills">
        {t("set_exact_amount")}
      </label>
      <HudNumber
        id="EditCBills"
        fieldClassName="company-cbills-box"
        long
        value={company.cBills}
        onCommit={(cBills) => edit({ cBills })}
      />
      <div className="company-row">
        {amounts.map(({ label, amount }) => (
          <Button key={label} id={`Add-${label}`} variant="hud" onClick={() => void add({ amount })}>
            {t(label)}
          </Button>
        ))}
        <Button
          id="MaxCBills"
          variant="hud-command"
          title={t("2_000_000_000_the_largest_amount_the_game_displa")}
          onClick={() => void max({})}
        >
          {t("max")}
        </Button>
      </div>
    </section>
  );
}
