import { Button } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { HudNumber } from "../../hud/fields";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";

type Amount = NonNullable<StateOf<typeof contract, "clans.resources">>["currencies"][number];

/** The open save's currencies, salvage, crew and per-chassis 'Mech XP, each an amount to set or raise. */
export function ClansResourcesPage() {
  const t = useLoc();
  const resources = host.useHostState("clans.resources");
  if (!resources) return null;
  const { currencies, salvage, crew, mechXp, honorLevel } = resources;
  return (
    <div className="hud-page res-page">
      <PageHeader title={t("resources")}>
        {honorLevel !== null && (
          <span id="HonorLevel" className="hud-tag res-honor">
            {t("honor_level")} {honorLevel}
          </span>
        )}
      </PageHeader>
      <div className="res-panels">
        <section className="hud-panel hud-chamfer">
          <h2>{t("currencies")}</h2>
          <Amounts rows={currencies} />
        </section>
        <section className="hud-panel hud-chamfer">
          <h2>{t("salvage")}</h2>
          <Amounts rows={salvage} />
        </section>
        <section className="hud-panel hud-chamfer res-wide">
          <h2>{t("crew")}</h2>
          <Amounts rows={crew} />
        </section>
        <section className="hud-panel hud-chamfer res-wide">
          <h2>{t("mech_experience_mxp")}</h2>
          <p>{t("per_chassis_experience_spent_on_mech_upgrades")}</p>
          <Amounts rows={mechXp} />
        </section>
      </div>
    </div>
  );
}

const steps = [
  { step: 10, label: "+10" },
  { step: 100, label: "+100" },
  { step: 1_000, label: "+1K" },
] as const;

function Amounts({ rows }: { readonly rows: readonly Amount[] }) {
  const setAmount = useHostCommand("clans.resources.setAmount");
  const add = useHostCommand("clans.resources.add");
  return (
    <ul className="res-amounts">
      {rows.map(({ asset, label, hint, amount }) => (
        <li key={asset}>
          <div className="res-name">
            <label htmlFor={`Amount-${asset}`}>{label}</label>
            {hint && <div>{hint}</div>}
          </div>
          <HudNumber id={`Amount-${asset}`} value={amount} onCommit={(to) => setAmount({ asset, amount: to })} />
          {steps.map(({ step, label: text }) => (
            <Button key={step} variant="hud" aria-label={`${text} ${label}`} onClick={() => void add({ asset, step })}>
              {text}
            </Button>
          ))}
        </li>
      ))}
    </ul>
  );
}
