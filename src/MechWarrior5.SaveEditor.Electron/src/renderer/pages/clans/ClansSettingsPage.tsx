import { Button, Textbox } from "@mindattic/electron-react";
import { useEffect } from "react";
import { host, useHostCommand } from "../../host";
import { forgetPictures } from "../../hud/MechArt";
import { PageHeader } from "../../hud/PageHeader";
import { useLoc } from "../../loc";
import { useFolderBox } from "../useFolderBox";

/** The Clans settings: where the saves are, where 'Mech pictures come from, and what the open save needs. */
export function ClansSettingsPage() {
  const t = useLoc();
  const settings = host.useHostState("clans.settings");
  const chooseOodle = useHostCommand("clans.settings.chooseOodle");
  const searchAgain = useHostCommand("clans.settings.searchAgain");

  // Another Oodle DLL or a new search may find the game's own pictures where Mercenaries' ones stood in.
  const artStatus = settings?.artStatus;
  useEffect(forgetPictures, [artStatus]);

  if (!settings) return null;
  const { saveFolder, folderExists, compatibilitySummary, compatibility, mods } = settings;

  return (
    <div className="hud-page settings-page">
      <PageHeader title={t("settings")} />
      <div className="settings-panels">
        <SaveFolder folder={saveFolder} exists={folderExists} />
        <section className="hud-panel hud-chamfer">
          <h2>{t("mech_art")}</h2>
          <p>{t("settings_pictures_offline")}</p>
          <p id="ArtStatus" className="settings-summary">
            {artStatus}
          </p>
          <div className="settings-buttons">
            <Button id="ChooseOodle" variant="hud" onClick={() => void chooseOodle({})}>
              {t("clans_art_choose")}
            </Button>
            <Button id="SearchAgain" variant="hud" onClick={() => void searchAgain({})}>
              {t("clans_art_search")}
            </Button>
          </div>
        </section>
        <section id="Compatibility" className="hud-panel hud-chamfer settings-wide">
          <h2>{t("compat_title")}</h2>
          <p className="settings-summary">{compatibilitySummary}</p>
          {mods.length > 0 && (
            <>
              <div className="hud-label">{t("clans_mods_installed")}</div>
              <ul id="Mods" className="settings-lines">
                {mods.map((mod, index) => (
                  <li key={index}>{mod}</li>
                ))}
              </ul>
            </>
          )}
          {compatibility.length > 0 && (
            <ul className="settings-rows">
              {compatibility.map(({ asset, mod, version, reason, url }, index) => {
                const from = [mod, version].filter(Boolean).join(" ");
                return (
                  <li key={index}>
                    <strong>{asset}</strong>
                    <p>
                      {from && <b>{from}</b>}
                      {from && " - "}
                      {reason}
                    </p>
                    {url && <p className="settings-url">{url}</p>}
                  </li>
                );
              })}
            </ul>
          )}
        </section>
        <section className="hud-panel hud-chamfer settings-wide">
          <h2>{t("safety")}</h2>
          <p>{t("the_editor_never_changes_a_save_the_game_wrote_s")}</p>
        </section>
      </div>
    </div>
  );
}

function SaveFolder({ folder, exists }: { readonly folder: string; readonly exists: boolean }) {
  const t = useLoc();
  const setFolder = useHostCommand("clans.settings.setSaveFolder");
  const resetFolder = useHostCommand("clans.settings.resetFolder");
  const box = useFolderBox(folder, "clans.settings.setSaveFolder", (typed) => setFolder({ folder: typed }));
  const missing = !exists && !box.isEdited;
  return (
    <section className="hud-panel hud-chamfer">
      <h2 id="SaveFolderLabel">{t("save_folder")}</h2>
      <div className="settings-folder">
        <Textbox
          id="SaveFolder"
          aria-labelledby="SaveFolderLabel"
          aria-describedby={missing ? "SaveFolderMissing" : undefined}
          spellCheck={false}
          {...box.props}
        />
        <Button
          id="DefaultFolder"
          variant="hud"
          onClick={() => {
            box.reset();
            void resetFolder({});
          }}
        >
          {t("default")}
        </Button>
      </div>
      {missing && (
        <p id="SaveFolderMissing" className="settings-problem">
          {/* Not a replacement string: a folder's name may hold a $. */}
          {t("folder_missing").replace("{0}", () => folder)}
        </p>
      )}
      <p>{t("where_mechwarrior_5_clans_keeps_its_campaign_sav")}</p>
    </section>
  );
}
