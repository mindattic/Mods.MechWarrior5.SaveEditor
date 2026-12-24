import type { StateOf } from "@mindattic/electron-bridge/contract";
import { Button, Checkbox, cx, Modal, type TabItem } from "@mindattic/electron-react";
import { useCallback, useEffect, useId, useMemo, useRef, useState, type ReactNode } from "react";
import type contract from "../../../../contract";
import { commitFocusedEdit, host, useHostCommand } from "../../host";
import { HudCombo, HudNumber, HudTabs } from "../../hud/fields";
import { MechArt } from "../../hud/MechArt";
import { useLoc, type LocKey } from "../../loc";
import { TraitBox } from "./TraitBox";

type Lab = NonNullable<StateOf<typeof contract, "mercs.lab">>;
type LabTab = Lab["tab"];

interface PartProps {
  readonly lab: Lab;
}

const tabs: readonly { readonly key: LabTab; readonly label: LocKey }[] = [
  { key: "weapons", label: "weapons" },
  { key: "equipment", label: "equipment" },
  { key: "armor", label: "armor" },
  { key: "traits", label: "traits" },
];

/** How long after its answer to Apply or Cancel the host may take to close the lab, or to ask why it can't. */
const CLOSE_FOLLOWS_MS = 300;

/**
 * The Mech Lab, from LoadoutEditorWindow.xaml, over the mechs page while the UiHost has one open. The UiHost holds every
 * change until Apply writes them all to the 'Mech; Cancel and Esc drop them without asking, as in WPF.
 */
export function MechLab() {
  const lab = host.useHostState("mercs.lab");
  const asked = Boolean(host.useHostState("dialog"));
  const [shown, setShown] = useState(false);
  // After a reload a question may already be open: the lab waits, or it would cover the question.
  const show = lab !== undefined && lab !== null && (shown || !asked);
  if (show !== shown) setShown(show);
  return show ? <LabWindow lab={lab} /> : null;
}

function LabWindow({ lab }: PartProps) {
  const t = useLoc();
  const titleId = useId();
  const prefix = useId();
  const modal = useRef<HTMLDivElement>(null);
  const closing = useRef(false);
  const seekRefused = useRef(false);
  const showTab = useHostCommand("mercs.lab.showTab");
  const apply = useHostCommand("mercs.lab.apply");
  const cancel = useHostCommand("mercs.lab.cancel");
  const importFile = useHostCommand("mercs.lab.import");
  const exportFile = useHostCommand("mercs.lab.export");
  const toStock = useHostCommand("mercs.lab.resetToStock");
  const maxArmor = useHostCommand("mercs.lab.maxArmor");

  /** Once at a time: the second of two quick clicks would find no lab. */
  const close = useCallback(async (send: () => Promise<unknown>) => {
    if (closing.current) return;
    closing.current = true;
    await send();
    window.setTimeout(() => {
      closing.current = false;
    }, CLOSE_FOLLOWS_MS);
  }, []);
  const onCancel = useCallback(() => void close(() => cancel({})), [close, cancel]);

  // On the document, not the modal: after a click beside a field nothing has the focus, and Esc must still cancel.
  useEffect(() => {
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key !== "Escape" || event.repeat || event.defaultPrevented) return;
      // It answers the question on top, or closes the open list, instead.
      if (modal.current?.inert || modal.current?.querySelector('[aria-expanded="true"]')) return;
      onCancel();
    };
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [onCancel]);

  const refused = () => modal.current?.querySelector<HTMLInputElement>('input[aria-invalid="true"]');
  const onApply = () =>
    close(async () => {
      if (!(await commitFocusedEdit())) return;
      // The 'Mech would get the number before the refused one.
      if (!refused()) {
        await apply({});
        return;
      }
      seekRefused.current = true;
      if (lab.tab === "armor") goToRefused();
      else await showTab({ tab: "armor" });
    });
  const goToRefused = () => {
    if (!seekRefused.current) return;
    seekRefused.current = false;
    refused()?.focus();
  };
  useEffect(() => {
    if (lab.tab === "armor") goToRefused();
  });

  const items = useMemo<TabItem[]>(() => tabs.map(({ key, label }) => ({ key, label: t(label) })), [t]);
  const panel = (key: LabTab, className: string, children: ReactNode) => (
    // Every tab stays mounted, so a number that was refused is still there to correct.
    <section
      id={`${prefix}-panel-${key}`}
      role="tabpanel"
      aria-labelledby={`${prefix}-tab-${key}`}
      hidden={lab.tab !== key}
      className={cx("hud-panel hud-chamfer lab-panel", className)}
    >
      <div className="lab-scroll">{children}</div>
    </section>
  );

  return (
    <Modal
      open
      ref={modal}
      id="MechLab"
      className="lab hud-chamfer"
      tabIndex={-1}
      aria-labelledby={titleId}
      showClose={false}
      closeOnEscape={false}
      closeOnBackdrop={false}
      footer={
        <>
          <Button id="Import" variant="hud" title={t("load_a_mw5loadout_file")} onClick={() => void importFile({})}>
            {t("import")}
          </Button>
          <Button
            id="Export"
            variant="hud"
            title={t("save_this_loadout_to_share_or_reuse")}
            onClick={() => void exportFile({})}
          >
            {t("export")}
          </Button>
          <Button
            id="Stock"
            variant="hud"
            disabled={!lab.hasStock}
            title={t("load_the_factory_loadout_applied_only_when_you_p")}
            onClick={() => void toStock({})}
          >
            {t("stock")}
          </Button>
          <Button id="MaxArmor" variant="hud" disabled={!lab.hasStock} onClick={() => void maxArmor({})}>
            {t("max_armor")}
          </Button>
          <span className="lab-note">{t("fitted_parts_don_t_come_out_of_inventory")}</span>
          <Button id="CancelLab" variant="hud" onClick={onCancel}>
            {t("cancel")}
          </Button>
          <Button id="ApplyLab" variant="hud-command" onClick={() => void onApply()}>
            {t("apply")}
          </Button>
        </>
      }
    >
      <header className="lab-head">
        <MechArt className="lab-portrait" art={lab.art} fallback={<b>{lab.initials}</b>} />
        <div className="lab-title">
          <span className="hud-label">{t("mech_lab")}</span>
          <h2 id={titleId}>{lab.title}</h2>
        </div>
        <HudTabs
          items={items}
          selectedKey={lab.tab}
          onSelectedKeyChange={(tab) => void showTab({ tab: tab as LabTab })}
          label={t("mech_lab")}
          idPrefix={prefix}
          controlsPanels
        />
      </header>
      {panel("weapons", "lab-weapons", <Weapons lab={lab} />)}
      {panel("equipment", "lab-equipment", <Equipment lab={lab} />)}
      {panel("armor", "lab-armor", <Armor lab={lab} />)}
      {panel("traits", "lab-traits", <Traits lab={lab} />)}
    </Modal>
  );
}

function Headings({ labels }: { readonly labels: readonly LocKey[] }) {
  const t = useLoc();
  return (
    <div className="lab-row lab-row--head">
      {labels.map((label) => (
        <span key={label} className="hud-label">
          {t(label)}
        </span>
      ))}
    </div>
  );
}

function Weapons({ lab }: PartProps) {
  const t = useLoc();
  const setGroup = useHostCommand("mercs.lab.setGroup");
  return (
    <>
      <Headings labels={["location", "hardpoint", "weapon", "weapon_groups_1_6"]} />
      {lab.weapons.map((weapon, index) => (
        <div key={weapon.id} className="lab-row">
          <b className="lab-place">{weapon.location}</b>
          <span className="hud-tag lab-hardpoint">{weapon.classLabel}</span>
          <SlotCombo
            kind="Weapon"
            index={index}
            item={weapon}
            title={weapon.slot}
            aria-label={`${weapon.location} ${weapon.classLabel}`}
          />
          <span className="lab-groups">
            {weapon.groups.map((on, group) => (
              <Checkbox
                key={group}
                checked={on}
                title={t("weapon_group")}
                aria-label={`${t("weapon_group")} ${String(group + 1)}`}
                onCheckedChange={(next) => void setGroup({ index, group, on: next })}
              />
            ))}
          </span>
        </div>
      ))}
    </>
  );
}

function Equipment({ lab }: PartProps) {
  return (
    <>
      <Headings labels={["location", "slot", "equipment_empty_a_slot_to_free_it"]} />
      {lab.equipment.map((item, index) => (
        <div key={item.id} className="lab-row">
          <b className="lab-place">{item.part}</b>
          <span className="lab-slot">{item.slot}</span>
          <SlotCombo kind="Equipment" index={index} item={item} aria-label={`${item.part} ${item.slot}`} />
        </div>
      ))}
    </>
  );
}

interface SlotComboProps {
  readonly kind: "Weapon" | "Equipment";
  readonly index: number;
  readonly item: { readonly fitted: string; readonly option: number };
  readonly title?: string;
  readonly "aria-label": string;
}

/** What a slot holds. The UiHost lists what it can take, once for each row: a row whose list may differ is a new one. */
function SlotCombo({ kind, index, item, ...props }: SlotComboProps) {
  const weapons = kind === "Weapon";
  const read = useHostCommand(weapons ? "mercs.lab.weaponOptions" : "mercs.lab.equipmentOptions");
  const set = useHostCommand(weapons ? "mercs.lab.setWeapon" : "mercs.lab.setEquipment");
  const connected = host.useConnectionState().state === "open";
  const [labels, setLabels] = useState<readonly string[]>();
  const { fitted, option } = item;

  useEffect(() => {
    if (!connected || labels) return;
    let current = true;
    void read({ index }).then((result) => {
      if (current && result) setLabels(result.labels);
    });
    return () => {
      current = false;
    };
  }, [connected, labels, read, index]);

  const choices = useMemo(
    () => labels?.map((label, at) => ({ key: String(at), label })) ?? [{ key: String(option), label: fitted }],
    [labels, option, fitted],
  );
  return (
    <HudCombo
      id={`${kind}${String(index)}`}
      choices={choices}
      value={String(option)}
      onValueChange={(key) => void set({ index, option: Number(key) })}
      // Until the list is there, one that opened would have the wrong entry under the keys.
      onClick={(event) => {
        if (!labels) event.preventDefault();
      }}
      onKeyDown={(event) => {
        if (!labels && event.key !== "Tab" && event.key !== "Escape") event.preventDefault();
      }}
      {...props}
    />
  );
}

function Armor({ lab }: PartProps) {
  const t = useLoc();
  const setArmor = useHostCommand("mercs.lab.setArmor");
  return (
    <>
      <Headings labels={["location", "front", "rear", "total_max"]} />
      {lab.armor.map(({ id, label, hasRear, front, rear, max, isOverMax }, index) => (
        <div key={id} className="lab-row">
          <b className="lab-place">{label}</b>
          <HudNumber
            id={`Front${String(index)}`}
            fieldClassName="lab-points"
            aria-label={`${label} ${t("front")}`}
            value={front}
            onCommit={(points) => setArmor({ index, front: points })}
          />
          {hasRear ? (
            <HudNumber
              id={`Rear${String(index)}`}
              fieldClassName="lab-points"
              aria-label={`${label} ${t("rear")}`}
              value={rear}
              onCommit={(points) => setArmor({ index, rear: points })}
            />
          ) : (
            <span />
          )}
          <span className={cx("lab-total", isOverMax && "lab-total--over")}>
            <span>{`${String(front)} + ${String(rear)}`}</span>
            <span>/</span>
            <span>{max}</span>
          </span>
        </div>
      ))}
    </>
  );
}

function Traits({ lab }: PartProps) {
  const t = useLoc();
  const pick = useHostCommand("mercs.lab.setTraitToAdd");
  const add = useHostCommand("mercs.lab.addTrait");
  const remove = useHostCommand("mercs.lab.removeTrait");
  return (
    <>
      <span className="hud-label">{t("mech_traits")}</span>
      <p>{t("traits_installed_on_this_mech_applied_with_the_r")}</p>
      <TraitBox
        id="MechTraits"
        traits={lab.traits}
        emptyText={t("mech_has_no_traits")}
        choices={lab.traitChoices}
        traitToAdd={lab.traitToAdd}
        onPick={(asset) => void pick({ asset })}
        onAdd={() => void add({})}
        onRemove={(asset) => void remove({ asset })}
      />
    </>
  );
}
