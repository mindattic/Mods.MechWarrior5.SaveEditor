import { Button, cx, Range, TextArea, Textbox } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import { useState } from "react";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { CheckList } from "../../hud/CheckList";
import { HudCombo, HudNumber, type Choice } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";
import { useFolderBox } from "../useFolderBox";

type Pilots = NonNullable<StateOf<typeof contract, "mercs.pilots">>;
type PilotRow = Pilots["pilots"][number];
type PilotDetail = NonNullable<Pilots["selected"]>;

/** The company's MechWarriors: the roster with its ticked pilots' batch edits, and every field of the one selected. */
export function PilotsPage() {
  const t = useLoc();
  const roster = host.useHostState("mercs.pilots");
  const healAll = useHostCommand("mercs.pilots.healAll");
  const maxAllCaps = useHostCommand("mercs.pilots.maxAllCaps");
  if (!roster) return null;

  const { selected } = roster;
  const row = roster.pilots.find(({ id }) => id === selected?.id);
  return (
    <div className="hud-page">
      <PageHeader title={t("mechwarrior_roster")}>
        <Button id="HealAll" variant="hud" onClick={() => void healAll({})}>
          {t("heal_all")}
        </Button>
        <Button id="MaxAllCaps" variant="hud" onClick={() => void maxAllCaps({})}>
          {t("max_all_skill_caps")}
        </Button>
      </PageHeader>
      <div className="pilots-columns">
        <section className="hud-panel hud-chamfer pilots-roster">
          <Roster pilots={roster.pilots} selectedId={selected?.id} />
          <Hiring roster={roster} />
        </section>
        {/* The key drops what was typed for one pilot, so that it can't be sent to the next. */}
        {selected && <Detail key={selected.id} pilot={selected} name={row?.name ?? ""} />}
      </div>
    </div>
  );
}

const getLabel = ({ name }: PilotRow) => name;

/** A click on a pilot, or Enter, selects them; their check box, or Space, ticks them. */
function Roster({ pilots, selectedId }: { readonly pilots: readonly PilotRow[]; readonly selectedId?: string }) {
  const t = useLoc();
  const select = useHostCommand("mercs.pilots.select");
  const tick = useHostCommand("mercs.pilots.tick");
  const heal = useHostCommand("mercs.pilots.healTicked");
  const maxCaps = useHostCommand("mercs.pilots.maxTickedCaps");
  const noneTicked = !pilots.some(({ isChecked }) => isChecked);
  const open = ({ id }: PilotRow) => {
    if (id !== selectedId) void select({ id });
  };
  return (
    <CheckList
      className="pilots-list"
      rows={pilots}
      label={t("mechwarrior_roster")}
      columns={t("pilots")}
      rowHeight={64}
      getLabel={getLabel}
      onTick={(ids, on) => tick({ ids, on })}
      onOpen={open}
      renderRow={(pilot) => (
        <button
          type="button"
          tabIndex={-1}
          className="pilots-row"
          aria-current={pilot.id === selectedId}
          onClick={({ currentTarget }) => {
            // The list keeps the keyboard: its arrows, Enter and Space don't work from a button in a row.
            currentTarget.closest<HTMLElement>("[role=listbox]")?.focus({ preventScroll: true });
            open(pilot);
          }}
        >
          <span className="pilots-initials">
            <svg viewBox="-1 -1 46 46" aria-hidden="true">
              <path d="M11,0 L33,0 L44,22 L33,44 L11,44 L0,22 Z" />
            </svg>
            <b>{pilot.initials}</b>
          </span>
          <span className="pilots-who">
            <b title={pilot.name}>{pilot.name}</b>
            <span>
              {pilot.isPlayer && <b className="pilots-commander">{t("commander").trim()}</b>}
              <span className={cx("pilots-health", !pilot.isHealthy && "pilots-health--hurt")}>{pilot.health}</span>
            </span>
          </span>
        </button>
      )}
      actions={
        <>
          <Button id="HealTicked" variant="hud" disabled={noneTicked} onClick={() => void heal({})}>
            {t("heal")}
          </Button>
          <Button id="MaxTickedCaps" variant="hud" disabled={noneTicked} onClick={() => void maxCaps({})}>
            {t("max_skill_caps")}
          </Button>
        </>
      }
    />
  );
}

function Hiring({ roster }: { readonly roster: Pilots }) {
  const t = useLoc();
  const setHireAs = useHostCommand("mercs.pilots.setHireAs");
  const hire = useHostCommand("mercs.pilots.hire");
  const release = useHostCommand("mercs.pilots.release");
  const moveUp = useHostCommand("mercs.pilots.moveUp");
  const moveDown = useHostCommand("mercs.pilots.moveDown");
  return (
    <div className="pilots-hiring">
      <HudCombo
        id="HireAs"
        aria-label={t("hire_as")}
        choices={roster.hireOptions.map(({ style, label }) => ({ key: style, label }))}
        value={roster.hireAs}
        onValueChange={(key) => {
          const option = roster.hireOptions.find(({ style }) => style === key);
          if (option) void setHireAs({ style: option.style });
        }}
      />
      <Button
        id="Hire"
        variant="hud"
        title={t("hire_a_recruit_modelled_on_the_selected_pilot")}
        onClick={() => void hire({})}
      >
        {t("hire")}
      </Button>
      <Button id="Release" variant="hud-danger" onClick={() => void release({})}>
        {t("release")}
      </Button>
      <Button id="MoveUp" variant="hud" title={t("move_up_the_roster")} onClick={() => void moveUp({})}>
        {t("up")}
      </Button>
      <Button id="MoveDown" variant="hud" title={t("move_down_the_roster")} onClick={() => void moveDown({})}>
        {t("down")}
      </Button>
    </div>
  );
}

interface PartProps {
  readonly pilot: PilotDetail;
}

function Detail({ pilot, name }: PartProps & { readonly name: string }) {
  const t = useLoc();
  const heal = useHostCommand("mercs.pilot.heal");
  const maxCaps = useHostCommand("mercs.pilot.maxCaps");
  return (
    <section className="hud-panel hud-chamfer pilots-detail">
      <header>
        <h2 id="PilotName" title={name}>
          {name}
        </h2>
        <Button id="Heal" variant="hud" onClick={() => void heal({})}>
          {t("heal")}
        </Button>
        <Button id="MaxCaps" variant="hud-command" onClick={() => void maxCaps({})}>
          {t("max_skill_caps")}
        </Button>
      </header>
      <div className="pilots-scroll">
        <div className="pilots-parts">
          <div>
            <Identity pilot={pilot} />
            <Appearance pilot={pilot} />
            <Traits pilot={pilot} />
          </div>
          <Skills pilot={pilot} />
        </div>
      </div>
    </section>
  );
}

function Identity({ pilot }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.pilot.edit");
  const fullName = useFolderBox(pilot.fullName, "EditFullName", (text) => edit({ fullName: text }));
  const callsign = useFolderBox(pilot.callsign, "EditCallsign", (text) => edit({ callsign: text }));
  // A text area has only \n: the bio keeps the line ends it had, and a first one is what WPF's box types.
  const shownBio = pilot.bio.replaceAll("\r\n", "\n");
  const lineEnd = shownBio.includes("\n") && !pilot.bio.includes("\r\n") ? "\n" : "\r\n";
  const bio = useFolderBox(shownBio, "EditBio", (text) => edit({ bio: text.replaceAll("\n", lineEnd) }));
  return (
    <>
      <h3>{t("identity")}</h3>
      <label className="hud-label" htmlFor="EditFullName">
        {t("full_name")}
      </label>
      <Textbox id="EditFullName" spellCheck={false} {...fullName.props} />
      <label className="hud-label" htmlFor="EditCallsign">
        {t("callsign")}
      </label>
      <Textbox id="EditCallsign" spellCheck={false} {...callsign.props} />
      <label className="hud-label" htmlFor="EditBio">
        {t("bio")}
      </label>
      <TextArea
        id="EditBio"
        className="pilots-bio"
        rows={3}
        resize="none"
        value={bio.props.value}
        invalid={bio.props.invalid}
        onValueChange={bio.props.onValueChange}
        onBlur={() => void bio.commit()}
        // Enter starts a new line here.
        onKeyDown={(event) => {
          if (event.key === "Escape") bio.reset();
        }}
      />
      <label className="hud-label" htmlFor="EditSalary">
        {t("monthly_salary")}
      </label>
      <HudNumber
        id="EditSalary"
        fieldClassName="pilots-salary"
        value={pilot.salary}
        onCommit={(salary) => edit({ salary })}
      />
    </>
  );
}

/** The names to pick from, with the save's own first when it isn't one of them (a mod's), so the box shows it. */
function toChoices(names: readonly string[], own: string | null): Choice[] {
  const all = own === null || names.includes(own) ? names : [own, ...names];
  return all.map((name) => ({ key: name, label: name }));
}

function Appearance({ pilot }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.pilot.edit");
  const applyPersona = useHostCommand("mercs.pilot.applyPersona");
  return (
    <>
      <h3>{t("appearance")}</h3>
      <label className="hud-label" htmlFor="Portrait">
        {t("portrait")}
      </label>
      <HudCombo
        id="Portrait"
        choices={toChoices(pilot.portraits, pilot.portrait)}
        value={pilot.portrait}
        onValueChange={(portrait) => void edit({ portrait })}
      />
      <label className="hud-label" htmlFor="Voice">
        {t("dialogue_voice")}
      </label>
      <HudCombo
        id="Voice"
        choices={toChoices(pilot.voices, pilot.voice)}
        value={pilot.voice}
        placeholder={t("pick_a_voice")}
        onValueChange={(voice) => void edit({ voice })}
      />
      <label className="hud-label" htmlFor="Persona">
        {t("persona_preset_name_callsign_portrait_voice")}
      </label>
      <div className="pilots-pick">
        <HudCombo
          id="Persona"
          choices={pilot.personas}
          value={pilot.persona}
          placeholder={t("pick_a_persona")}
          onValueChange={(persona) => void edit({ persona })}
        />
        <Button id="ApplyPersona" variant="hud" onClick={() => void applyPersona({})}>
          {t("apply")}
        </Button>
      </div>
    </>
  );
}

function Traits({ pilot }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.pilot.edit");
  const add = useHostCommand("mercs.pilot.addTrait");
  const remove = useHostCommand("mercs.pilot.removeTrait");
  return (
    <>
      <h3>{t("pilot_traits")}</h3>
      <ul id="PilotTraits" className="hud-panel hud-chamfer pilots-traits">
        {pilot.traits.length === 0 && <li className="pilots-traits__none">{t("pilot_has_no_traits")}</li>}
        {pilot.traits.map(({ key, label, description }, index) => (
          <li key={index}>
            <div>
              <b>{label}</b>
              {description && <p>{description}</p>}
            </div>
            <Button
              variant="hud-link"
              title={t("remove_trait")}
              aria-label={`${t("remove_trait")} ${label}`}
              onClick={() => void remove({ asset: key })}
            >
              <Glyph name="close" size={11} />
            </Button>
          </li>
        ))}
      </ul>
      <div className="pilots-pick">
        <HudCombo
          id="TraitToAdd"
          aria-label={t("pick_a_trait_to_add")}
          choices={pilot.traitChoices}
          value={pilot.traitToAdd}
          placeholder={t("pick_a_trait_to_add")}
          onValueChange={(traitToAdd) => void edit({ traitToAdd })}
        />
        <Button id="AddTrait" variant="hud" onClick={() => void add({})}>
          {t("add")}
        </Button>
      </div>
    </>
  );
}

/** Gunnery and Piloting are the parents of the skills below them and have no cap. */
function Skills({ pilot }: PartProps) {
  const t = useLoc();
  const editSkill = useHostCommand("mercs.pilot.editSkill");
  return (
    <div>
      <h3>{t("skills")}</h3>
      <div className="pilots-skill hud-label">
        <span>{t("skill")}</span>
        <span>{pilot.capHeader}</span>
        <span>{t("total_xp")}</span>
      </div>
      <ul id="Skills" className="pilots-skills">
        {pilot.skills.map(({ name, hasCap, cap, capCeiling, experience }, index) => (
          <li key={index} className="pilots-skill">
            <b className={cx(!hasCap && "pilots-skill__parent")}>{name}</b>
            {hasCap ? (
              <CapSlider
                id={`EditCap-${String(index)}`}
                label={`${name} ${pilot.capHeader}`}
                cap={cap}
                ceiling={capCeiling}
                onCommit={(to) => editSkill({ index, cap: to })}
              />
            ) : (
              <span />
            )}
            <HudNumber
              id={`EditXp-${String(index)}`}
              aria-label={`${name} ${t("total_xp")}`}
              value={experience}
              onCommit={(to) => editSkill({ index, experience: to })}
            />
          </li>
        ))}
      </ul>
    </div>
  );
}

interface CapSliderProps {
  readonly id: string;
  readonly label: string;
  readonly cap: number;
  /** The active limit, or a higher cap the save already has, which showing it must not lower. */
  readonly ceiling: number;
  readonly onCommit: (cap: number) => Promise<unknown>;
}

/** Sends the cap once the slider is let go, not every one it passes. */
function CapSlider({ id, label, cap, ceiling, onCommit }: CapSliderProps) {
  const [draft, setDraft] = useState<number>();
  const shown = draft ?? cap;
  const commit = () => {
    if (draft === undefined) return;
    if (draft === cap) setDraft(undefined);
    else
      void onCommit(draft).then(() => {
        setDraft((now) => (now === draft ? undefined : now));
      });
  };
  return (
    <div className="pilots-cap">
      <Range
        id={id}
        aria-label={label}
        max={ceiling}
        value={shown}
        onValueChange={setDraft}
        onPointerUp={commit}
        onKeyUp={commit}
        onBlur={commit}
      />
      <output htmlFor={id}>{shown}</output>
    </div>
  );
}
