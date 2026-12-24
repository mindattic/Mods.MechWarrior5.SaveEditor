import { Button } from "@mindattic/electron-react";
import { HudCombo, type Choice } from "../../hud/fields";
import { Glyph } from "../../hud/Glyph";
import { useLoc } from "../../loc";

export interface TraitBoxProps {
  /** The list's id. */
  readonly id: string;
  readonly traits: readonly Choice[];
  /** Shown while there are none. */
  readonly emptyText: string;
  readonly choices: readonly Choice[];
  readonly traitToAdd: string | null;
  readonly onPick: (asset: string) => void;
  readonly onAdd: () => void;
  readonly onRemove: (asset: string) => void;
}

/** The traits of a pilot or a 'Mech, each with a remove button, and a picker to add one. */
export function TraitBox({ id, traits, emptyText, choices, traitToAdd, onPick, onAdd, onRemove }: TraitBoxProps) {
  const t = useLoc();
  return (
    <>
      <ul id={id} className="hud-panel hud-chamfer trait-box">
        {traits.length === 0 && <li className="trait-box__none">{emptyText}</li>}
        {traits.map(({ key, label, description }, index) => (
          <li key={index}>
            <div>
              <b>{label}</b>
              {description && <p>{description}</p>}
            </div>
            <Button
              variant="hud-link"
              title={t("remove_trait")}
              aria-label={`${t("remove_trait")} ${label}`}
              onClick={() => {
                onRemove(key);
              }}
            >
              <Glyph name="close" size={11} />
            </Button>
          </li>
        ))}
      </ul>
      <div className="hud-pick">
        <HudCombo
          id="TraitToAdd"
          aria-label={t("pick_a_trait_to_add")}
          choices={choices}
          value={traitToAdd}
          placeholder={t("pick_a_trait_to_add")}
          onValueChange={onPick}
        />
        <Button id="AddTrait" variant="hud" onClick={onAdd}>
          {t("add")}
        </Button>
      </div>
    </>
  );
}
