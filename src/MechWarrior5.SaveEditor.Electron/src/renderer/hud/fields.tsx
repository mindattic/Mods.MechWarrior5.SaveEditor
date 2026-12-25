import {
  cx,
  Range,
  Select,
  TabStrip,
  Textbox,
  type SelectProps,
  type TabStripProps,
  type TextboxProps,
} from "@mindattic/electron-react";
import { useEffect, useMemo, useRef, useState } from "react";
import { refuseEdit } from "../host";
import { useLoc } from "../loc";
import { useFolderBox } from "../pages/useFolderBox";

export interface HudNumberProps extends Omit<
  TextboxProps,
  "id" | "value" | "defaultValue" | "invalid" | "onValueChange" | "onBlur" | "onKeyDown"
> {
  /** Also the id of the toast that says why a number was refused. */
  readonly id: string;
  readonly value: number;
  /** Sends the number: a host command, whose view model holds it to the game's limits. */
  readonly onCommit: (value: number) => Promise<unknown>;
  /** For a value the UiHost keeps in 64 bits; the others are refused past 32, as in WPF. */
  readonly long?: boolean;
}

const INT_MAX = 2 ** 31 - 1;

/**
 * A box for a whole number, as the WPF ones: Enter or leaving it sends what was typed, Escape drops it. Anything but
 * digits and a sign is refused and stays to be corrected. Not the kit's NumberBox, which reads "1,000" as 1.
 */
export function HudNumber({ id, value, onCommit, long = false, className, ...props }: HudNumberProps) {
  const t = useLoc();
  const box = useFolderBox(String(value), id, (text) => {
    const digits = text.trim();
    const number = Number(digits);
    const whole = /^[+-]?\d+$/.test(digits);
    if (whole && (long || Math.abs(number) <= INT_MAX)) {
      return onCommit(Math.max(-Number.MAX_SAFE_INTEGER, Math.min(Number.MAX_SAFE_INTEGER, number)));
    }
    refuseEdit(id, whole ? t("number_too_large").replace("{0}", digits) : t("number_whole"));
    return Promise.resolve(undefined);
  });

  // A button that changes the value replaces refused text, which would otherwise hide it.
  const shown = useRef(value);
  useEffect(() => {
    if (shown.current === value) return;
    shown.current = value;
    if (box.props.invalid) box.reset();
  });

  return (
    <Textbox
      id={id}
      inputMode="numeric"
      autoComplete="off"
      spellCheck={false}
      className={cx("hud-number", className)}
      {...props}
      {...box.props}
    />
  );
}

export interface HudSliderProps {
  readonly id: string;
  /** The slider's accessible name. */
  readonly label: string;
  readonly value: number;
  /** Default 0. */
  readonly min?: number;
  readonly max: number;
  readonly onCommit: (value: number) => Promise<unknown>;
}

/** A slider with its number beside it. It sends the number once it is let go, not every one it passes. */
export function HudSlider({ id, label, value, min, max, onCommit }: HudSliderProps) {
  const [draft, setDraft] = useState<number>();
  const shown = draft ?? value;
  const commit = () => {
    if (draft === undefined) return;
    if (draft === value) setDraft(undefined);
    else
      void onCommit(draft).then(() => {
        setDraft((now) => (now === draft ? undefined : now));
      });
  };
  return (
    <div className="hud-slider">
      <Range
        id={id}
        aria-label={label}
        min={min}
        max={max}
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
