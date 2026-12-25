import { Button } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { HudCombo, HudNumber, HudSlider } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";

type Pilots = NonNullable<StateOf<typeof contract, "clans.pilots">>;
type Pilot = Pilots["pilots"][number];

/** The Star's pilots, a card each: unspent XP, and skills to raise, lower, add and remove. */
export function ClansPilotsPage() {
  const t = useLoc();
  const star = host.useHostState("clans.pilots");
  if (!star) return null;
  return (
    <div className="hud-page star-page">
      <PageHeader title={t("pilots")} />
      <p className="star-hint">{t("clans_pilots_hint")}</p>
      {star.pilots.length === 0 && (
        <p id="NoPilots" className="star-none">
          {t("clans_no_pilots")}
        </p>
      )}
      <div className="star-cards">
        {star.pilots.map((pilot) => (
          <PilotCard key={pilot.id} pilot={pilot} maxRank={star.maxRank} />
        ))}
      </div>
    </div>
  );
}

const xpSteps = [
  { step: 1_000, label: "+1K" },
  { step: 10_000, label: "+10K" },
] as const;

function PilotCard({ pilot, maxRank }: { readonly pilot: Pilot; readonly maxRank: number }) {
  const t = useLoc();
  const edit = useHostCommand("clans.pilots.edit");
  const addXp = useHostCommand("clans.pilots.addXp");
  const maxSkills = useHostCommand("clans.pilots.maxSkills");
  const { id, name } = pilot;
  return (
    <section className="hud-panel hud-chamfer star-card" aria-labelledby={`Pilot-${id}`}>
      <header>
        <h2 id={`Pilot-${id}`} title={name}>
          {name}
        </h2>
        <Button id={`MaxSkills-${id}`} variant="hud" onClick={() => void maxSkills({ id })}>
          {t("clans_max_skills")}
        </Button>
      </header>
      <div className="star-xp">
        <label className="hud-label" htmlFor={`Experience-${id}`}>
          {t("clans_unspent_xp")}
        </label>
        <HudNumber
          id={`Experience-${id}`}
          value={pilot.experience}
          onCommit={(experience) => edit({ id, experience })}
        />
        {xpSteps.map(({ step, label }) => (
          <Button
            key={step}
            variant="hud"
            aria-label={`${label} ${t("clans_unspent_xp")}`}
            onClick={() => void addXp({ id, step })}
          >
            {label}
          </Button>
        ))}
      </div>
      <Skills pilot={pilot} maxRank={maxRank} />
    </section>
  );
}

function Skills({ pilot, maxRank }: { readonly pilot: Pilot; readonly maxRank: number }) {
  const t = useLoc();
  const edit = useHostCommand("clans.pilots.edit");
  const setRank = useHostCommand("clans.pilots.setRank");
  const add = useHostCommand("clans.pilots.addSkill");
  const remove = useHostCommand("clans.pilots.removeSkill");
  const { id } = pilot;
  return (
    <>
      <div className="star-skill hud-label">
        <span>{t("skill")}</span>
        <span>{t("clans_rank")}</span>
      </div>
      <ul className="star-skills">
        {pilot.skills.map(({ asset, label, rank }) => (
          <li key={asset} className="star-skill">
            <b title={label}>{label}</b>
            <HudSlider
              id={`Rank-${id}-${asset}`}
              label={`${label} ${t("clans_rank")}`}
              value={rank}
              min={1}
              max={maxRank}
              onCommit={(to) => setRank({ id, asset, rank: to })}
            />
            <Button
              variant="hud-link"
              title={t("remove")}
              aria-label={`${t("remove")} ${label}`}
              onClick={() => void remove({ id, asset })}
            >
              <Glyph name="trash" />
            </Button>
          </li>
        ))}
      </ul>
      {pilot.canAddSkills && (
        <div className="hud-pick">
          <HudCombo
            id={`SkillToAdd-${id}`}
            aria-label={t("clans_pick_skill")}
            choices={pilot.skillChoices}
            value={pilot.skillToAdd}
            placeholder={t("clans_pick_skill")}
            onValueChange={(skillToAdd) => void edit({ id, skillToAdd })}
          />
          <Button
            id={`AddSkill-${id}`}
            variant="hud"
            disabled={pilot.skillToAdd === null}
            onClick={() => void add({ id })}
          >
            {t("add")}
          </Button>
        </div>
      )}
    </>
  );
}
