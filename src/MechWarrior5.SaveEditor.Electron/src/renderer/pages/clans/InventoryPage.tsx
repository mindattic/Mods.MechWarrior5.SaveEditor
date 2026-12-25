import { Button } from "@mindattic/electron-react";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../../../contract";
import { host, useHostCommand } from "../../host";
import { CheckList } from "../../hud/CheckList";
import { HudCombo, HudNumber } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { PageHeader } from "../../hud/PageHeader";
import { SearchBox } from "../../hud/SearchBox";
import { useLoc } from "../../loc";

type Inventory = NonNullable<StateOf<typeof contract, "clans.inventory">>;

interface PartProps {
  readonly inventory: Inventory;
}

/** The weapons and equipment in stock, and a picker to add more. The view model unticks what the filter hides. */
export function ClansInventoryPage() {
  const t = useLoc();
  const inventory = host.useHostState("clans.inventory");
  if (!inventory) return null;
  return (
    <div className="hud-page">
      <PageHeader title={t("weapons_and_equipment")} />
      <div className="stock-columns stock-columns--clans">
        <Stock inventory={inventory} />
        <Requisition inventory={inventory} />
      </div>
    </div>
  );
}

const getLabel = ({ label }: { readonly label: string }) => label;

const steps = [
  { amount: 1, label: "1_each" },
  { amount: 5, label: "5_each" },
  { amount: 10, label: "10_each" },
] as const;

function Stock({ inventory }: PartProps) {
  const t = useLoc();
  const edit = useHostCommand("clans.inventory.edit");
  const setQuantity = useHostCommand("clans.inventory.setQuantity");
  const tick = useHostCommand("clans.inventory.tick");
  const selectAll = useHostCommand("clans.inventory.selectAll");
  const clear = useHostCommand("clans.inventory.selectNone");
  const addToTicked = useHostCommand("clans.inventory.addToTicked");
  const remove = useHostCommand("clans.inventory.removeTicked");
  const noneTicked = inventory.checkedCount === 0;
  return (
    <section className="hud-panel hud-chamfer hud-list-panel">
      <header className="hud-list-head">
        <h2>{t("on_hand")}</h2>
      </header>
      <div className="stock-search">
        <SearchBox
          id="Search"
          label={t("filter_your_stock")}
          search={inventory.filter}
          onSearch={(filter) => edit({ filter })}
        />
      </div>
      <CheckList
        className="stock-list stock-star"
        rows={inventory.rows}
        label={t("on_hand")}
        columns={
          <div className="stock-row">
            <span>{t("item")}</span>
            <span className="stock-quantity">{t("quantity")}</span>
          </div>
        }
        rowHeight={56}
        getLabel={getLabel}
        checkedCount={inventory.checkedCount}
        onTick={(ids, on) => tick({ ids, on })}
        renderRow={(item) => (
          <div className="stock-row">
            <span className="stock-names">
              <span className="stock-name">
                <b title={item.label}>{item.label}</b>
              </span>
              <span title={item.asset}>{item.asset}</span>
            </span>
            <HudNumber
              id={`Quantity-${item.id}`}
              aria-label={`${item.label}: ${t("quantity")}`}
              value={item.quantity}
              onCommit={(quantity) => setQuantity({ id: item.id, quantity })}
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
              {steps.map(({ amount, label }) => (
                <Button
                  key={amount}
                  id={`Add${String(amount)}Each`}
                  variant="hud"
                  disabled={noneTicked}
                  onClick={() => void addToTicked({ amount })}
                >
                  {t(label)}
                </Button>
              ))}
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
  const edit = useHostCommand("clans.inventory.edit");
  const add = useHostCommand("clans.inventory.addItem");
  return (
    <section className="hud-panel hud-chamfer hud-list-panel">
      <div className="stock-order">
        <h2>{t("requisition")}</h2>
        <label className="hud-label" htmlFor="ItemToAdd">
          {t("item")}
        </label>
        <HudCombo
          id="ItemToAdd"
          choices={inventory.catalog}
          value={inventory.itemToAdd}
          placeholder={t("clans_pick_item_hint")}
          onValueChange={(itemToAdd) => void edit({ itemToAdd })}
        />
        <label className="hud-label" htmlFor="AddCount">
          {t("quantity")}
        </label>
        <HudNumber
          id="AddCount"
          fieldClassName="stock-order__count"
          value={inventory.addCount}
          onCommit={(addCount) => edit({ addCount })}
        />
        <Button id="AddItem" variant="hud-command" icon={<Glyph name="plus" />} onClick={() => void add({})}>
          {t("add_to_inventory")}
        </Button>
        <p>{t("items_arrive_in_perfect_condition_the_list_cover")}</p>
      </div>
    </section>
  );
}
