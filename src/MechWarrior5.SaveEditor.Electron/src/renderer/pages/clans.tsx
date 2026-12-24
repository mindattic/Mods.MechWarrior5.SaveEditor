import type { ReactNode } from "react";
import type { ClansPage } from "../shell/slices";
import { ClansSettingsPage } from "./clans/ClansSettingsPage";
import { ClansStartPage } from "./clans/ClansStartPage";
import { PagePlaceholder } from "./PagePlaceholder";

/** Every Clans page; each placeholder goes when its page is built. */
const pages: Record<ClansPage, () => ReactNode> = {
  start: ClansStartPage,
  resources: () => <PagePlaceholder title="resources" />,
  mechs: () => <PagePlaceholder title="mechs" />,
  inventory: () => <PagePlaceholder title="inventory" />,
  pilots: () => <PagePlaceholder title="pilots" />,
  progress: () => <PagePlaceholder title="progress" />,
  settings: ClansSettingsPage,
};

export function ClansPageView({ page }: { readonly page: ClansPage }) {
  const Page = pages[page];
  return <Page />;
}
