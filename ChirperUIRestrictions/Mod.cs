// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace ChirperUIRestrictions
{
    public class Mod : IMod
    {
        public const string ModName = "Chirper & UI Restrictions";

        public const string GitHubUrl = "https://github.com/CityGecko/CS2-ChirperUIRestrictions";

        /// <summary>Number of the mod's page on Paradox Mods (also ModId in PublishConfiguration.xml). Empty until the first release.</summary>
        public static readonly string ParadoxModsId = string.Empty;

        /// <summary>Like 1.0.0, set in the project file. Keep in step with ModVersion in PublishConfiguration.xml.</summary>
        public static string Version => typeof(Mod).Assembly.GetName().Version.ToString(3);

        public static ILog log = LogManager.GetLogger(nameof(ChirperUIRestrictions)).SetShowsErrorsInUI(false);

        public static Setting Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info($"{ModName} {Version} loading");

            Settings = new Setting(this);
            Settings.RegisterInOptionsUI();

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
            {
                log.Info($"Mod asset at {asset.path}");
                Localization.Register(System.IO.Path.GetDirectoryName(asset.path), Settings);
            }

            AssetDatabase.global.LoadSettings(nameof(ChirperUIRestrictions), Settings, new Setting(this));
            log.Info($"Show Chirper: {OnOff(Settings.ShowChirper)}, new chirps: {OnOff(Settings.NewChirps)}, show event journal: {OnOff(Settings.ShowEventJournal)}, show followed citizens: {OnOff(Settings.ShowFollowedCitizens)}, show advisor: {OnOff(Settings.ShowAdvisor)}, show radio: {OnOff(Settings.ShowRadio)}");

            // Right before the game turns the queued triggers into chirps (TriggerSystem and LifePathEventSystem fill the queue just before).
            updateSystem.UpdateBefore<Systems.ChirpSuppressionSystem, Game.Triggers.CreateChirpSystem>(SystemUpdatePhase.ModificationEnd);
            // Bindings for the UI module and "Delete all chirps". UIUpdate also runs while the game is paused.
            updateSystem.UpdateAt<Systems.ChirperUIRestrictionsUISystem>(SystemUpdatePhase.UIUpdate);
        }

        public static string OnOff(bool value) => value ? "on" : "off";

        public void OnDispose()
        {
            Localization.Unregister();
            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }
    }
}
