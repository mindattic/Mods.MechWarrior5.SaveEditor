import { Textbox } from "@mindattic/electron-react";
import { useEffect, useRef, useState } from "react";
import { Glyph } from "./Glyph";

const SEARCH_DELAY_MS = 120;

export interface SearchBoxProps {
  readonly id: string;
  /** What it searches: its hint while empty, and its accessible name. */
  readonly label: string;
  readonly search: string;
  readonly onSearch: (search: string) => Promise<unknown>;
}

/** Searches while typing, once the keys pause; leaving the box doesn't wait for that. */
export function SearchBox({ id, label, search, onSearch }: SearchBoxProps) {
  const [draft, setDraft] = useState<string>();
  const timer = useRef<number>(undefined);
  useEffect(
    () => () => {
      window.clearTimeout(timer.current);
    },
    [],
  );

  const send = (text: string) => {
    window.clearTimeout(timer.current);
    timer.current = undefined;
    void onSearch(text).then(() => {
      setDraft((now) => (now === text ? undefined : now));
    });
  };
  return (
    <Textbox
      id={id}
      autoComplete="off"
      spellCheck={false}
      prefix={<Glyph name="search" />}
      placeholder={label}
      aria-label={label}
      value={draft ?? search}
      onValueChange={(text) => {
        setDraft(text);
        window.clearTimeout(timer.current);
        timer.current = window.setTimeout(() => {
          send(text);
        }, SEARCH_DELAY_MS);
      }}
      onBlur={() => {
        if (draft !== undefined && timer.current !== undefined) send(draft);
      }}
    />
  );
}
