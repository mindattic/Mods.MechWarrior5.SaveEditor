import type { ReactNode } from "react";
import type { ClansPage } from "../shell/slices";
import { ClansInventoryPage } from "./clans/InventoryPage";
import { ClansMechsPage } from "./clans/MechsPage";
import { ClansPilotsPage } from "./clans/PilotsPage";
import { ClansProgressPage } from "./clans/ProgressPage";
import { ClansResourcesPage } from "./clans/ResourcesPage";
import { ClansSettingsPage } from "./clans/ClansSettingsPage";
import { ClansStartPage } from "./clans/ClansStartPage";

/** Every Clans page. */
const pages: Record<ClansPage, () => ReactNode> = {
  start: ClansStartPage,
  resources: ClansResourcesPage,
  mechs: ClansMechsPage,
  inventory: ClansInventoryPage,
  pilots: ClansPilotsPage,
  progress: ClansProgressPage,
  settings: ClansSettingsPage,
};

export function ClansPageView({ page }: { readonly page: ClansPage }) {
  const Page = pages[page];
  return <Page />;
}
