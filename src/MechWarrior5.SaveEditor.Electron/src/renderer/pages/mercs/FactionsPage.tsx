import { Button } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import { useState, type CSSProperties } from "react";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { HudNumber } from "../../hud/fields";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";

type Faction = NonNullable<StateOf<typeof contract, "mercs.factions">>["factions"][number];

/** Every faction's standing with the company; the UiHost holds each to the game's limits. */
export function FactionsPage() {
  const t = useLoc();
  const page = host.useHostState("mercs.factions");
  const setStanding = useHostCommand("mercs.factions.setStanding");
  const setAll = useHostCommand("mercs.factions.setAll");
  if (!page) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("faction_standing")}>
        <Button id="AllNeutral" variant="hud" onClick={() => void setAll({ standing: 0 })}>
          {t("all_neutral_0")}
        </Button>
        <Button id="AllAllied" variant="hud-command" onClick={() => void setAll({})}>
          {page.allAlliedLabel}
        </Button>
      </PageHeader>
      <section className="hud-panel hud-chamfer factions-panel">
        <ul className="factions-list">
          {page.factions.map((faction, index) => {
            const set = (standing: number) => setStanding({ index, standing });
            // The list never reorders, and two factions may have the same name.
            return (
              <li key={index}>
                <b>{faction.name}</b>
                <StandingMeter faction={faction} onSet={set} />
                <HudNumber
                  id={`Standing-${String(index)}`}
                  aria-label={faction.name}
                  value={faction.standing}
                  onCommit={set}
                />
                <span className="factions-mood">{faction.mood}</span>
              </li>
            );
          })}
        </ul>
      </section>
    </div>
  );
}

/** How long after its answer the host's changed standing may take to arrive. */
const STANDING_FOLLOWS_MS = 300;

interface StandingMeterProps {
  readonly faction: Faction;
  readonly onSet: (standing: number) => Promise<unknown>;
}

/** A bar from zero, red to the left and amber to the right, to drag or to move with the arrow keys. */
function StandingMeter({ faction, onSet }: StandingMeterProps) {
  const t = useLoc();
  // Its range too: one that shrinks as an out-of-range standing comes back would move the bar under the pointer.
  const [drag, setDrag] = useState<Pick<Faction, "standing" | "minStanding" | "maxStanding">>();
  const { standing, minStanding, maxStanding } = drag ?? faction;
  const at = (value: number) => (value - minStanding) / (maxStanding - minStanding);
  const zero = at(0);
  const now = at(standing);
  const style: CSSProperties & Record<`--${string}`, number> = {
    "--zero": zero,
    "--from": Math.min(zero, now),
    "--size": Math.abs(now - zero),
  };
  return (
    <div className="factions-meter" style={style} title={t("drag_to_set_standing")}>
      <span className={standing < 0 ? "factions-bar factions-bar--below" : "factions-bar"} />
      <input
        type="range"
        aria-label={faction.name}
        aria-valuetext={`${String(standing)}, ${faction.mood}`}
        min={minStanding}
        max={maxStanding}
        value={standing}
        onChange={({ target }) => {
          const next = { standing: target.valueAsNumber, minStanding, maxStanding };
          setDrag(next);
          void onSet(next.standing).then(() =>
            window.setTimeout(() => {
              setDrag((latest) => (latest === next ? undefined : latest));
            }, STANDING_FOLLOWS_MS),
          );
        }}
      />
    </div>
  );
}
