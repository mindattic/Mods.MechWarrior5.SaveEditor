import { createContext, use, useEffect, useMemo, type ReactNode } from "react";
import english from "../../../MechWarrior5.SaveEditor.Presentation/Localization/en.json";
import { host } from "./host";

/** A UI string's key in Localization/en.json, which has every one. */
export type LocKey = keyof typeof english;

/** The UI string for a key, in the chosen language. */
export type Translate = (key: LocKey) => string;

const inEnglish: Translate = (key) => english[key];

const LocContext = createContext<Translate>(inEnglish);

/** A language the strings exist in. */
export interface Language {
  readonly code: string;
  readonly name: string;
}

const noLanguages: readonly Language[] = [];
const LanguagesContext = createContext(noLanguages);

/** Reads loc.get's strings for `language`, again each time it changes; English until they arrive. */
export function LocProvider({
  language,
  children,
}: {
  readonly language: string | undefined;
  readonly children: ReactNode;
}) {
  const { call, data } = host.useHostCall("loc.get");
  const connected = host.useConnectionState().state === "open";
  useEffect(() => {
    if (connected && language !== undefined) void call({});
  }, [connected, language, call]);

  useEffect(() => {
    if (data) document.documentElement.lang = data.language;
  }, [data]);

  const strings = data?.strings;
  const translate = useMemo<Translate>(() => (strings ? (key) => strings[key] ?? english[key] : inEnglish), [strings]);
  return (
    <LocContext value={translate}>
      <LanguagesContext value={data?.languages ?? noLanguages}>{children}</LanguagesContext>
    </LocContext>
  );
}

/** `const t = useLoc()`, then `t("save_as")`. */
export function useLoc(): Translate {
  return use(LocContext);
}

/** The languages to choose from; none until loc.get has answered. */
export function useLanguages(): readonly Language[] {
  return use(LanguagesContext);
}
