import {
  cx,
  NumberBox,
  Select,
  TabStrip,
  type NumberBoxProps,
  type SelectProps,
  type TabStripProps,
} from "@mindattic/electron-react";
import { useMemo } from "react";

/** A number box without the kit's stepper buttons, as the WPF ones; the arrow keys still step it. */
export function HudNumber({ className, ...props }: NumberBoxProps) {
  return <NumberBox stepper={false} className={cx("hud-number", className)} {...props} />;
}

/** An entry of a pick list, as the slices send them. */
export interface Choice {
  readonly key: string;
  readonly label: string;
  readonly description?: string | null;
}

export interface HudComboProps extends Omit<SelectProps, "options"> {
  readonly choices: readonly Choice[];
}

/** A combo box over a slice's choices; its value is the chosen one's key. */
export function HudCombo({ choices, placeholder = "", ...props }: HudComboProps) {
  const options = useMemo(
    () => choices.map(({ key, label, description }) => ({ value: key, label, description: description ?? undefined })),
    [choices],
  );
  return <Select options={options} placeholder={placeholder} {...props} />;
}

/** A row of tabs that look like the filter chips, as the Mech Lab's; the page shows the selected one's content. */
export function HudTabs({ className, ...props }: TabStripProps) {
  return <TabStrip className={cx("hud-tabs", className)} {...props} />;
}
