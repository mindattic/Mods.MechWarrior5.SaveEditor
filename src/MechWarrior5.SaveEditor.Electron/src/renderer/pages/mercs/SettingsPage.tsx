import { Button, Checkbox, cx, Textbox } from "@mindattic/electron-react";
import { useMemo } from "react";
import { host, useHostCommand } from "../../host";
import { HudCombo } from "../../hud/fields";
import { PageHeader } from "../../hud/PageHeader";
import { useLanguages, useLoc } from "../../loc";
import { useFolderBox } from "../useFolderBox";

/** The Mercenaries settings: language, the game's folder, add-on packs, and what the open save needs. */
export function SettingsPage() {
  const t = useLoc();
  const settings = host.useHostState("mercs.settings");

  if (!settings) return null;
  const { compatibility } = settings;

  return (
    <div className="hud-page settings-page">
      <PageHeader title={t("settings_title")} />
      <div className="settings-panels">
        <section className="hud-panel hud-chamfer">
          <h2>{t("settings_interface")}</h2>
          <LanguageBox />
          <p>{t("settings_theme_hint")}</p>
          <h2>{t("settings_pictures")}</h2>
          <p>{t("settings_pictures_offline")}</p>
        </section>
        <GameData folder={settings.gameFolder} summary={settings.gameDataSummary} />
        <Addons settings={settings} />
        <section id="Compatibility" className="hud-panel hud-chamfer settings-wide">
          <h2>{t("compat_title")}</h2>
          <p className="settings-summary">{settings.compatibilitySummary}</p>
          {compatibility.length > 0 && (
            <ul className="settings-rows">
              {compatibility.map((line, index) => (
                <li key={index}>
                  <div className="settings-compat">
                    <b className={line.isProblem ? "settings-problem" : "settings-active"}>{line.severity}</b>
                    <span>{line.category}</span>
                    <strong>{line.subject}</strong>
                    <span>{line.value}</span>
                  </div>
                  <p>
                    <b>{line.mod}</b> {line.reason}
                  </p>
                  {line.url && <p className="settings-url">{line.url}</p>}
                </li>
              ))}
            </ul>
          )}
        </section>
        <section className="hud-panel hud-chamfer settings-wide">
          <h2>{t("settings_about")}</h2>
          <p className="settings-app">
            <b>MW5 Mercs Save Editor</b> <span>{settings.version}</span>
          </p>
          <p>{t("settings_about_text")}</p>
          <p>
            {t("settings_file")} <span id="SettingsFile">{settings.settingsFile}</span>
          </p>
          <p>{t("settings_source")} github.com/mindattic/Mods.MechWarrior5.SaveEditor</p>
        </section>
      </div>
    </div>
  );
}

function LanguageBox() {
  const t = useLoc();
  const languages = useLanguages();
  const language = host.useHostState("shell")?.language;
  const setLanguage = useHostCommand("shell.setLanguage");
  const choices = useMemo(() => languages.map(({ code, name }) => ({ key: code, label: name })), [languages]);
  return (
    <>
      <label className="hud-label" htmlFor="Language">
        {t("settings_language")}
      </label>
      <HudCombo
        id="Language"
        className="settings-language"
        choices={choices}
        value={language}
        onValueChange={(code) => {
          if (code !== language) void setLanguage({ code });
        }}
      />
    </>
  );
}

function GameData({ folder, summary }: { readonly folder: string; readonly summary: string }) {
  const t = useLoc();
  const edit = useHostCommand("mercs.settings.edit");
  const browse = useHostCommand("mercs.settings.browseGameFolder");
  const rescan = useHostCommand("mercs.settings.rescanGame");
  const box = useFolderBox(folder, "mercs.settings.edit", (gameFolder) => edit({ gameFolder }));
  return (
    <section className="hud-panel hud-chamfer">
      <h2>{t("settings_game_data")}</h2>
      <p id="GameDataSummary" className="settings-summary settings-summary--large">
        {summary}
      </p>
      <label className="hud-label" htmlFor="GameFolder">
        {t("settings_game_folder")}
      </label>
      <div className="settings-folder">
        <Textbox id="GameFolder" placeholder={t("settings_auto_detect")} spellCheck={false} {...box.props} />
        <Button
          id="BrowseGameFolder"
          variant="hud"
          onClick={() => {
            box.reset();
            void browse({});
          }}
        >
          {t("settings_browse")}
        </Button>
      </div>
      <Button
        id="RescanGame"
        variant="hud-command"
        // The host scans, and remembers, the folder it was last given, so what is in the box goes first.
        onClick={() => void box.commit().then((accepted) => (accepted ? rescan({}) : undefined))}
      >
        {t("settings_rescan")}
      </Button>
      <p>{t("settings_game_data_hint")}</p>
    </section>
  );
}

type MercsSettings = NonNullable<ReturnType<typeof host.useHostState<"mercs.settings">>>;

/** Optional data for mods; each pack applies only while its mod is installed, enabled and a version it lists. */
function Addons({ settings }: { readonly settings: MercsSettings }) {
  const t = useLoc();
  const edit = useHostCommand("mercs.settings.edit");
  const setAddon = useHostCommand("mercs.settings.setAddon");
  const openFolder = useHostCommand("mercs.settings.openAddonsFolder");
  const { addons, addonsOff, limitLines, collisions } = settings;
  return (
    <section id="Addons" className="hud-panel hud-chamfer settings-wide">
      <div className="settings-heading">
        <h2>{t("addons_title")}</h2>
        <Checkbox
          id="AddonsOff"
          checked={addonsOff}
          onCheckedChange={(on) => {
            void edit({ addonsOff: on });
          }}
        >
          {t("addons_all_off")}
        </Checkbox>
        <Button id="OpenAddonsFolder" variant="hud" onClick={() => void openFolder({})}>
          {t("addons_open_folder")}
        </Button>
      </div>
      <p>{t("addons_hint")}</p>
      {addons.length === 0 ? (
        <p id="NoAddons">{t("addons_none")}</p>
      ) : (
        <ul className="settings-rows">
          {addons.map((addon) => (
            <li key={addon.file} className="settings-addon">
              <Checkbox
                aria-label={addon.name}
                checked={addon.isOn}
                disabled={!addon.canToggle}
                onCheckedChange={(on) => {
                  void setAddon({ name: addon.name, on });
                }}
              />
              <div>
                <strong>{addon.name}</strong>
                {addon.requires && <p>{addon.requires}</p>}
                {addon.source && <p className="settings-url">{addon.source}</p>}
              </div>
              <b className={cx(addon.isActive && "settings-active", addon.isProblem && "settings-problem")}>
                {addon.status}
              </b>
            </li>
          ))}
        </ul>
      )}
      <div className="hud-label">{t("addons_limits")}</div>
      <ul className="settings-lines">
        {limitLines.map((line) => (
          <li key={line}>{line}</li>
        ))}
      </ul>
      {collisions.length > 0 && (
        <ul id="Collisions" className="settings-lines settings-problem">
          {collisions.map((line, index) => (
            <li key={index}>{line}</li>
          ))}
        </ul>
      )}
    </section>
  );
}
