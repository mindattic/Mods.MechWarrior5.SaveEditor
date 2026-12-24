import { Button, Checkbox, cx } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { CheckList } from "../../hud/CheckList";
import { HudCombo, HudNumber } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { SearchBox } from "../../hud/SearchBox";
import { useLoc } from "../../loc";

type Inventory = NonNullable<StateOf<typeof contract, "mercs.inventory">>;
type ItemFilter = Inventory["filter"];

interface PartProps {
  readonly inventory: Inventory;
}

/**
 * The company's stock, and every item to add to it. The view model filters and sorts both lists, holds counts to the
 * game's limits, and unticks what a filter hides: a batch button changes only ticked rows that are on screen.
 */
export function InventoryPage() {
  const t = useLoc();
  const inventory = host.useHostState("mercs.inventory");
  if (!inventory) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("company_inventory")} />
      <div className="stock-columns">
        <Stock inventory={inventory} />
        <Requisition inventory={inventory} />
      </div>
    </div>
  );
}

const getLabel = ({ name }: { readonly name: string }) => name;

function Stock({ inventory }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.inventory.edit");
  const setCount = useHostCommand("mercs.inventory.setCount");
  const tick = useHostCommand("mercs.inventory.tick");
  const selectAll = useHostCommand("mercs.inventory.selectAllVisible");
  const clear = useHostCommand("mercs.inventory.clearSelection");
  const setTicked = useHostCommand("mercs.inventory.setSelectedCount");
  const remove = useHostCommand("mercs.inventory.removeSelected");
  const noneTicked = inventory.selectedCount === 0;
  return (
    <section className="hud-panel hud-chamfer hud-list-panel">
      <header className="hud-list-head">
        <h2>{t("on_hand")}</h2>
        <span id="UnitCount" className="hud-label">
          <b>{inventory.totalCount}</b> {t("units")}
        </span>
      </header>
      <div className="stock-filters">
        <SearchBox
          id="Search"
          label={t("filter_your_stock")}
          search={inventory.search}
          onSearch={(search) => edit({ search })}
        />
        <KindCombo id="Filter" value={inventory.filter} onChange={(filter) => void edit({ filter })} />
      </div>
      <CheckList
        className="stock-list stock-hand"
        rows={inventory.items}
        label={t("on_hand")}
        columns={
          <div className="stock-row">
            <span className="stock-item">{t("item")}</span>
            <span className="stock-quantity">{t("quantity")}</span>
          </div>
        }
        rowHeight={56}
        getLabel={getLabel}
        checkedCount={inventory.selectedCount}
        onTick={(ids, on) => tick({ ids, on })}
        renderRow={(item) => (
          <div className="stock-row">
            <span className="stock-names">
              <Name name={item.name} tier={item.tier} />
              <span title={item.asset}>{item.asset}</span>
            </span>
            <span className="stock-type" title={item.typeLabel}>
              {item.typeLabel}
            </span>
            <span className={cx("stock-health", item.isDamaged && "stock-health--damaged")}>{item.health}</span>
            <HudNumber
              id={`Count-${item.id}`}
              aria-label={`${item.name}: ${t("quantity")}`}
              value={item.count}
              onCommit={(count) => setCount({ id: item.id, count })}
            />
          </div>
        )}
        actions={
          <>
            <Button id="SelectAll" variant="hud-link" onClick={() => void selectAll({})}>
              {t("select_all")}
            </Button>
            <Button id="Clear" variant="hud-link" onClick={() => void clear({})}>
              {t("clear")}
            </Button>
            <div className="stock-actions">
              <HudNumber
                id="SetCount"
                fieldClassName="stock-number"
                aria-label={t("quantity")}
                value={inventory.setCount}
                onCommit={(count) => edit({ setCount: count })}
              />
              <Button id="SetTicked" variant="hud" disabled={noneTicked} onClick={() => void setTicked({})}>
                {t("set_count")}
              </Button>
              <Button
                id="RemoveTicked"
                variant="hud-danger"
                icon={<Glyph name="trash" />}
                disabled={noneTicked}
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

function Requisition({ inventory }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("mercs.inventory.edit");
  const tick = useHostCommand("mercs.inventory.tickCatalog");
  const add = useHostCommand("mercs.inventory.addSelected");
  return (
    <section className="hud-panel hud-chamfer hud-list-panel">
      <header className="hud-list-head">
        <h2>{t("requisition")}</h2>
        <span id="ShownCount" className="hud-label">
          <b>{inventory.catalog.length}</b> {t("shown")}
        </span>
      </header>
      <div className="stock-filters">
        <SearchBox
          id="CatalogSearch"
          label={t("search_weapons_equipment_ammo")}
          search={inventory.catalogSearch}
          onSearch={(catalogSearch) => edit({ catalogSearch })}
        />
        <KindCombo
          id="CatalogFilter"
          value={inventory.catalogFilter}
          onChange={(catalogFilter) => void edit({ catalogFilter })}
        />
      </div>
      <CheckList
        className="stock-list stock-catalog"
        rows={inventory.catalog}
        label={t("requisition")}
        columns={t("item")}
        rowHeight={40}
        getLabel={getLabel}
        checkedCount={inventory.catalogSelectedCount}
        onTick={(ids, on) => tick({ ids, on })}
        renderRow={(item) => (
          <div className="stock-row">
            <Name name={item.name} tier={item.tier} />
            <span className="stock-type" title={item.typeLabel}>
              {item.typeLabel}
            </span>
          </div>
        )}
        actions={
          <div className="stock-actions">
            <label className="stock-pair">
              <span className="hud-label">{t("qty_each")}</span>
              <HudNumber
                id="AddCount"
                fieldClassName="stock-number"
                value={inventory.addCount}
                onCommit={(addCount) => edit({ addCount })}
              />
            </label>
            <div className="stock-pair" title={t("add_matching_ammo_hint")}>
              <Checkbox id="AddAmmo" checked={inventory.addAmmo} onCheckedChange={(addAmmo) => void edit({ addAmmo })}>
                {t("add_matching_ammo")}
              </Checkbox>
              <HudNumber
                id="AmmoCount"
                fieldClassName="stock-number"
                aria-label={t("add_matching_ammo")}
                disabled={!inventory.addAmmo}
                value={inventory.ammoCount}
                onCommit={(ammoCount) => edit({ ammoCount })}
              />
            </div>
            <Button
              id="AddTicked"
              variant="hud-command"
              icon={<Glyph name="plus" />}
              disabled={inventory.catalogSelectedCount === 0}
              onClick={() => void add({})}
            >
              {`${t("add")} ${String(inventory.catalogSelectedCount)}`}
            </Button>
          </div>
        }
      />
    </section>
  );
}

interface KindComboProps {
  readonly id: string;
  readonly value: ItemFilter;
  readonly onChange: (filter: ItemFilter) => void;
}

function KindCombo({ id, value, onChange }: KindComboProps) {
  const t = useLoc();
  const choices: { readonly key: ItemFilter; readonly label: string }[] = [
    { key: "all", label: t("all_items") },
    { key: "weapons", label: t("weapons") },
    { key: "equipment", label: t("equipment") },
    { key: "ammo", label: t("ammo") },
  ];
  return (
    <HudCombo
      id={id}
      aria-label={t("item")}
      choices={choices}
      value={value}
      onValueChange={(key) => {
        const picked = choices.find((choice) => choice.key === key);
        if (picked) onChange(picked.key);
      }}
    />
  );
}

function Name({ name, tier }: { readonly name: string; readonly tier: string | null }) {
  return (
    <span className="stock-name">
      <b title={name}>{name}</b>
      {tier && <span className="hud-tag stock-tier">{tier}</span>}
    </span>
  );
}
