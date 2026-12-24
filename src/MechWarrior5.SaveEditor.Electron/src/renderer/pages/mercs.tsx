import type { ReactNode } from "react";
import type { MercsPage } from "../shell/slices";
import { CompanyPage } from "./mercs/CompanyPage";
import { FactionsPage } from "./mercs/FactionsPage";
import { InventoryPage } from "./mercs/InventoryPage";
import { MechsPage } from "./mercs/MechsPage";
import { PilotsPage } from "./mercs/PilotsPage";
import { SettingsPage } from "./mercs/SettingsPage";
import { StartPage } from "./mercs/StartPage";

/** Every Mercenaries page. */
const pages: Record<MercsPage, () => ReactNode> = {
  start: StartPage,
  company: CompanyPage,
  mechs: MechsPage,
  inventory: InventoryPage,
  pilots: PilotsPage,
  factions: FactionsPage,
  settings: SettingsPage,
};

export function MercsPageView({ page }: { readonly page: MercsPage }) {
  const Page = pages[page];
  return <Page />;
}
