import { host } from "../../host";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";

/** The campaign's Honor, clock and technicians, and its research. Nothing here can be edited. */
export function ClansProgressPage() {
  const t = useLoc();
  const progress = host.useHostState("clans.progress");
  if (!progress) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("campaign_progress")} />
      <dl className="hud-panel hud-chamfer progress-readouts">
        <Readout id="HonorLevel" label={t("honor_level")} value={progress.honorLevel} />
        <Readout
          id="HonorExperience"
          label={t("honor_experience")}
          value={progress.honorExperience?.toLocaleString("en-US")}
        />
        <Readout id="Cycles" label={t("cycles_elapsed")} value={progress.cycles} />
        <Readout id="Technicians" label={t("technician_pool")} value={progress.technicians} />
      </dl>
      <div className="progress-columns">
        <Research id="ResearchQueue" title={t("research_queue")} entries={progress.queue} />
        <Research id="CompletedResearch" title={t("completed_research")} entries={progress.completed} />
      </div>
    </div>
  );
}

interface ReadoutProps {
  readonly id: string;
  readonly label: string;
  /** Missing when the save doesn't have it. */
  readonly value: number | string | null | undefined;
}

function Readout({ id, label, value }: ReadoutProps) {
  return (
    <div>
      <dt className="hud-label">{label}</dt>
      <dd id={id} className="hud-readout">
        {value ?? "-"}
      </dd>
    </div>
  );
}

interface ResearchProps {
  readonly id: string;
  readonly title: string;
  readonly entries: readonly string[];
}

function Research({ id, title, entries }: ResearchProps) {
  return (
    <section className="hud-panel hud-chamfer hud-list-panel" aria-labelledby={id}>
      <header className="hud-list-head">
        <h2 id={id}>{title}</h2>
      </header>
      <ul className="progress-list">
        {entries.map((entry, index) => (
          <li key={index}>{entry}</li>
        ))}
      </ul>
    </section>
  );
}
