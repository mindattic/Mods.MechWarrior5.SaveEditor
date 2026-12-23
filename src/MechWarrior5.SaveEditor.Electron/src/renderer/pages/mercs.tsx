import type { ReactNode } from "react";
import type { MercsPage } from "../shell/slices";
import { StartPage } from "./mercs/StartPage";
import { PagePlaceholder } from "./PagePlaceholder";

/** Every Mercenaries page; each placeholder goes when its page is built. */
const pages: Record<MercsPage, () => ReactNode> = {
  start: StartPage,
  company: () => <PagePlaceholder title="company" />,
  mechs: () => <PagePlaceholder title="mechs" />,
  inventory: () => <PagePlaceholder title="inventory" />,
  pilots: () => <PagePlaceholder title="pilots" />,
  factions: () => <PagePlaceholder title="factions" />,
  settings: () => <PagePlaceholder title="settings" />,
};

export function MercsPageView({ page }: { readonly page: MercsPage }) {
  const Page = pages[page];
  return <Page />;
}
