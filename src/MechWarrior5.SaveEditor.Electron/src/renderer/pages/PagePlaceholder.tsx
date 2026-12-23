import { EmptyState } from "@mindattic/electron-react";
import { useLoc, type LocKey } from "../loc";

/** Stands in for a page that isn't built yet: only its name. */
export function PagePlaceholder({ title }: { readonly title: LocKey }) {
  return <EmptyState id={`Placeholder-${title}`} title={useLoc()(title)} />;
}
