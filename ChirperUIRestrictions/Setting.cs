// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using System;
using System.Diagnostics;
using System.IO;
using Colossal.IO.AssetDatabase;
using Colossal.Json;
using Colossal.PSI.Environment;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Game.Settings;

namespace ChirperUIRestrictions
{
    /// <summary>Options page, the only place to change something. Applies to all cities.</summary>
    [FileLocation(nameof(ChirperUIRestrictions))]
    [SettingsUITabOrder(kGeneralTab, kHelpTab, kSupportTab)]
    [SettingsUIGroupOrder(kVersionGroup, kChirperGroup, kButtonsGroup, kHelpGroup, kLogGroup)]
    [SettingsUIShowGroupName(kChirperGroup, kButtonsGroup)]
    public class Setting : ModSetting
    {
        public const string kGeneralTab = "Main";
        public const string kHelpTab = "HelpTab";
        public const string kSupportTab = "SupportTab";
        public const string kVersionGroup = "Version";
        public const string kChirperGroup = "Chirper";
        public const string kButtonsGroup = "Buttons";
        public const string kLogGroup = "Log";
        public const string kHelpGroup = "Help";
        private const string kLogButtons = "LogButtons";
        private const string kLinkButtons = "LinkButtons";

        public Setting(IMod mod)
            : base(mod)
        {
            SetDefaults();
        }

        [SettingsUISection(kGeneralTab, kVersionGroup)]
        public string ModVersion => Mod.Version;

        [SettingsUIButton]
        [SettingsUIButtonGroup(kLinkButtons)]
        [SettingsUISection(kGeneralTab, kVersionGroup)]
        public bool OpenGitHub
        {
            set { UnityEngine.Application.OpenURL(Mod.GitHubUrl); }
        }

        [SettingsUIButton]
        [SettingsUIButtonGroup(kLinkButtons)]
        [SettingsUIHideByCondition(typeof(Setting), nameof(HasNoParadoxModsPage))]
        [SettingsUISection(kGeneralTab, kVersionGroup)]
        public bool OpenParadoxMods
        {
            set { UnityEngine.Application.OpenURL($"https://mods.paradoxplaza.com/mods/{Mod.ParadoxModsId}/Windows"); }
        }

        /// <summary>No button before the mod has a page.</summary>
        public bool HasNoParadoxModsPage() => Mod.ParadoxModsId.Length == 0;

        // ------------------------------------------------------------------ Chirper

        /// <summary>Ticked: as in the game. Not ticked: Chirper button and popups hidden, chirps keep coming (read by the UI module).</summary>
        [SettingsUISection(kGeneralTab, kChirperGroup)]
        public bool ShowChirper { get; set; }

        /// <summary>
        /// The game's own option "Chirper popups" (Interface), shown here as well. Not stored by the mod ([Exclude]): reads and
        /// writes the game's setting, so both pages always show the same.
        /// </summary>
        [Exclude]
        [SettingsUISection(kGeneralTab, kChirperGroup)]
        public bool ChirperPopups
        {
            get => SharedSettings.instance?.userInterface?.chirperPopupsEnabled ?? true;
            set
            {
                InterfaceSettings ui = SharedSettings.instance?.userInterface;
                if (ui == null || ui.chirperPopupsEnabled == value)
                {
                    return;
                }

                ui.chirperPopupsEnabled = value;
                ui.ApplyAndSave();
                Mod.log.Info($"Game option Chirper popups: {Mod.OnOff(value)}");
            }
        }

        /// <summary>Ticked: as in the game. Not ticked: no new chirps at all (ChirpSuppressionSystem).</summary>
        [SettingsUISection(kGeneralTab, kChirperGroup)]
        public bool NewChirps { get; set; }

        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(NoCityLoaded))]
        [SettingsUISection(kGeneralTab, kChirperGroup)]
        public bool DeleteAllChirps
        {
            set { Systems.ChirperUIRestrictionsUISystem.DeleteRequested = true; }
        }

        /// <summary>The button works only with a city loaded.</summary>
        public bool NoCityLoaded() => GameManager.instance == null || !GameManager.instance.gameMode.IsGame();

        // ------------------------------------------------------------------ other buttons

        // Ticked: as in the game. Not ticked: the button is hidden, nothing else changes (read by the UI module).

        /// <summary>Event journal (right menu). The game keeps writing the journal.</summary>
        [SettingsUISection(kGeneralTab, kButtonsGroup)]
        public bool ShowEventJournal { get; set; }

        /// <summary>Deletes the completed journal entries of the loaded city, the running ones stay (ChirperUIRestrictionsUISystem).</summary>
        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(NoCityLoaded))]
        [SettingsUISection(kGeneralTab, kButtonsGroup)]
        public bool ClearEventJournal
        {
            set { Systems.ChirperUIRestrictionsUISystem.ClearJournalRequested = true; }
        }

        /// <summary>Followed citizens (right menu). The citizens stay followed, their life path keeps being written.</summary>
        [SettingsUISection(kGeneralTab, kButtonsGroup)]
        public bool ShowFollowedCitizens { get; set; }

        /// <summary>Advisor (top right, next to the pause menu). Tutorials the game shows on its own are not affected.</summary>
        [SettingsUISection(kGeneralTab, kButtonsGroup)]
        public bool ShowAdvisor { get; set; }

        /// <summary>Radio (right menu, with its player and station list). The music keeps playing.</summary>
        [SettingsUISection(kGeneralTab, kButtonsGroup)]
        public bool ShowRadio { get; set; }

        // ------------------------------------------------------------------ log

        [SettingsUIButton]
        [SettingsUIButtonGroup(kLogButtons)]
        [SettingsUISection(kSupportTab, kLogGroup)]
        public bool OpenModLog
        {
            set { Open(Path.Combine(EnvPath.kUserDataPath, "Logs", nameof(ChirperUIRestrictions) + ".log")); }
        }

        [SettingsUIButton]
        [SettingsUIButtonGroup(kLogButtons)]
        [SettingsUISection(kSupportTab, kLogGroup)]
        public bool OpenGameLog
        {
            set { Open(UnityEngine.Application.consoleLogPath); }
        }

        private static void Open(string file)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = Path.GetFullPath(file), UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Mod.log.Warn(ex, $"Cannot open {file}");
            }
        }

        // ------------------------------------------------------------------ help

        // One paragraph each. The text is the label, see Localization.

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help1 => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help2 => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help3 => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help4 => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help5 => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUISection(kHelpTab, kHelpGroup)]
        public string Help6 => string.Empty;

        public override void SetDefaults()
        {
            ShowChirper = true;
            NewChirps = true;
            ShowEventJournal = true;
            ShowFollowedCitizens = true;
            ShowAdvisor = true;
            ShowRadio = true;
        }
    }
}
