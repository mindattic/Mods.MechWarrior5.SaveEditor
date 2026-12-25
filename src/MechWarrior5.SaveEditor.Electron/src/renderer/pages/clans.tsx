import type { ReactNode } from "react";
import type { ClansPage } from "../shell/slices";
import { ClansInventoryPage } from "./clans/InventoryPage";
import { ClansPilotsPage } from "./clans/PilotsPage";
import { ClansProgressPage } from "./clans/ProgressPage";
import { ClansResourcesPage } from "./clans/ResourcesPage";
import { ClansSettingsPage } from "./clans/ClansSettingsPage";
import { ClansStartPage } from "./clans/ClansStartPage";
import { PagePlaceholder } from "./PagePlaceholder";

/** Every Clans page; each placeholder goes when its page is built. */
const pages: Record<ClansPage, () => ReactNode> = {
  start: ClansStartPage,
  resources: ClansResourcesPage,
  mechs: () => <PagePlaceholder title="mechs" />,
  inventory: ClansInventoryPage,
  pilots: ClansPilotsPage,
  progress: ClansProgressPage,
  settings: ClansSettingsPage,
};

export function ClansPageView({ page }: { readonly page: ClansPage }) {
  const Page = pages[page];
  return <Page />;
}
