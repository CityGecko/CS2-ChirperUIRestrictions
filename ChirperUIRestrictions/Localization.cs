// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Colossal;
using Colossal.Localization;
using Game.SceneFlow;

namespace ChirperUIRestrictions
{
    /// <summary>
    /// Texts of the options page come from Translations\*.csv next to the mod DLL: "KEY","text"[,"context"] per line.
    /// en-EN.csv is the English source, the other files are named by
    /// Crowdin locale (de-DE.csv, zh-CN.csv). Missing texts fall back to English (en-US).
    /// </summary>
    public static class Localization
    {
        private const string SourceFile = "en-EN.csv";
        private const string GameFallback = "en-US";

        private static readonly List<(string locale, IDictionarySource source)> s_Registered = new List<(string, IDictionarySource)>();
        private static string s_Folder;
        private static string s_ModNameId;

        /// <summary>CSV key -> locale ID of the options page.</summary>
        private static Dictionary<string, string> s_OptionIds;

        public static void Register(string modFolder, Setting s)
        {
            s_OptionIds = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["OPTIONS_TAB"] = s.GetOptionTabLocaleID(Setting.kGeneralTab),
                ["OPTIONS_VERSION"] = s.GetOptionLabelLocaleID(nameof(Setting.ModVersion)),
                ["OPTIONS_VERSION_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ModVersion)),
                ["OPTIONS_GITHUB"] = s.GetOptionLabelLocaleID(nameof(Setting.OpenGitHub)),
                ["OPTIONS_GITHUB_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.OpenGitHub)),
                ["OPTIONS_PARADOX_MODS"] = s.GetOptionLabelLocaleID(nameof(Setting.OpenParadoxMods)),
                ["OPTIONS_PARADOX_MODS_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.OpenParadoxMods)),
                ["CHIRPER"] = s.GetOptionGroupLocaleID(Setting.kChirperGroup),
                ["SHOW_CHIRPER"] = s.GetOptionLabelLocaleID(nameof(Setting.ShowChirper)),
                ["SHOW_CHIRPER_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ShowChirper)),
                ["CHIRPER_POPUPS"] = s.GetOptionLabelLocaleID(nameof(Setting.ChirperPopups)),
                ["CHIRPER_POPUPS_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ChirperPopups)),
                ["NEW_CHIRPS"] = s.GetOptionLabelLocaleID(nameof(Setting.NewChirps)),
                ["NEW_CHIRPS_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.NewChirps)),
                ["DELETE_CHIRPS"] = s.GetOptionLabelLocaleID(nameof(Setting.DeleteAllChirps)),
                ["DELETE_CHIRPS_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.DeleteAllChirps)),
                ["DELETE_CHIRPS_CONFIRM"] = s.GetOptionWarningLocaleID(nameof(Setting.DeleteAllChirps)),
                ["BUTTONS"] = s.GetOptionGroupLocaleID(Setting.kButtonsGroup),
                ["SHOW_JOURNAL"] = s.GetOptionLabelLocaleID(nameof(Setting.ShowEventJournal)),
                ["SHOW_JOURNAL_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ShowEventJournal)),
                ["CLEAR_JOURNAL"] = s.GetOptionLabelLocaleID(nameof(Setting.ClearEventJournal)),
                ["CLEAR_JOURNAL_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ClearEventJournal)),
                ["CLEAR_JOURNAL_CONFIRM"] = s.GetOptionWarningLocaleID(nameof(Setting.ClearEventJournal)),
                ["SHOW_LIFEPATH"] = s.GetOptionLabelLocaleID(nameof(Setting.ShowFollowedCitizens)),
                ["SHOW_LIFEPATH_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ShowFollowedCitizens)),
                ["SHOW_ADVISOR"] = s.GetOptionLabelLocaleID(nameof(Setting.ShowAdvisor)),
                ["SHOW_ADVISOR_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ShowAdvisor)),
                ["SHOW_RADIO"] = s.GetOptionLabelLocaleID(nameof(Setting.ShowRadio)),
                ["SHOW_RADIO_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.ShowRadio)),
                ["OPTIONS_SUPPORT"] = s.GetOptionTabLocaleID(Setting.kSupportTab),
                ["OPTIONS_OPEN_LOG"] = s.GetOptionLabelLocaleID(nameof(Setting.OpenModLog)),
                ["OPTIONS_OPEN_LOG_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.OpenModLog)),
                ["OPTIONS_OPEN_GAME_LOG"] = s.GetOptionLabelLocaleID(nameof(Setting.OpenGameLog)),
                ["OPTIONS_OPEN_GAME_LOG_DESC"] = s.GetOptionDescLocaleID(nameof(Setting.OpenGameLog)),
                ["HELP"] = s.GetOptionTabLocaleID(Setting.kHelpTab),
                ["HELP_1"] = s.GetOptionLabelLocaleID(nameof(Setting.Help1)),
                ["HELP_2"] = s.GetOptionLabelLocaleID(nameof(Setting.Help2)),
                ["HELP_3"] = s.GetOptionLabelLocaleID(nameof(Setting.Help3)),
                ["HELP_4"] = s.GetOptionLabelLocaleID(nameof(Setting.Help4)),
                ["HELP_5"] = s.GetOptionLabelLocaleID(nameof(Setting.Help5)),
                ["HELP_6"] = s.GetOptionLabelLocaleID(nameof(Setting.Help6)),
            };
            s_ModNameId = s.GetSettingsLocaleID();
            s_Folder = Path.Combine(modFolder, "Translations");

            LocalizationManager manager = GameManager.instance.localizationManager;
            RegisterAll(manager);
            manager.onSupportedLocalesChanged += OnLocalesChanged;
        }

        public static void Unregister()
        {
            LocalizationManager manager = GameManager.instance?.localizationManager;
            if (manager == null)
            {
                return;
            }

            manager.onSupportedLocalesChanged -= OnLocalesChanged;
            foreach (var (locale, source) in s_Registered)
            {
                manager.RemoveSource(locale, source);
            }

            s_Registered.Clear();
        }

        private static void OnLocalesChanged() => RegisterAll(GameManager.instance.localizationManager);

        private static void RegisterAll(LocalizationManager manager)
        {
            try
            {
                Dictionary<string, string> files = Directory.Exists(s_Folder)
                    ? Directory.GetFiles(s_Folder, "*.csv").ToDictionary(f => Path.GetFileNameWithoutExtension(f), f => f, StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                if (!files.TryGetValue(Path.GetFileNameWithoutExtension(SourceFile), out string english))
                {
                    Mod.log.Warn($"Translations: {SourceFile} not found in {s_Folder} - texts missing");
                    return;
                }

                var used = new List<string>();
                foreach (string locale in manager.GetSupportedLocales())
                {
                    if (s_Registered.Any(r => r.locale == locale))
                    {
                        continue;
                    }

                    string file = locale == GameFallback ? english : FindFile(locale, files);
                    if (file == null)
                    {
                        continue;
                    }

                    var source = new CsvSource(file);
                    manager.AddSource(locale, source);
                    s_Registered.Add((locale, source));
                    used.Add($"{locale}<-{Path.GetFileName(file)}");
                }

                if (used.Count > 0)
                {
                    Mod.log.Info("Translations: " + string.Join(", ", used));
                }
            }
            catch (Exception ex)
            {
                Mod.log.Error(ex, "Translations could not be registered");
            }
        }

        /// <summary>Game locale (en-US, de-DE, zh-HANS ...) -> Crowdin file (en-EN, de-DE, zh-CN ...).</summary>
        private static string FindFile(string gameLocale, Dictionary<string, string> files)
        {
            if (files.TryGetValue(gameLocale, out string exact))
            {
                return exact;
            }

            string lower = gameLocale.ToLowerInvariant();
            if (lower.StartsWith("zh-hans", StringComparison.Ordinal) && files.TryGetValue("zh-CN", out string hans)) return hans;
            if (lower.StartsWith("zh-hant", StringComparison.Ordinal) && files.TryGetValue("zh-TW", out string hant)) return hant;

            // Same language, other country (pt-BR <- pt-PT). English variants use the source via fallback.
            string language = lower.Split('-')[0];
            if (language == "en" || language == "zh")
            {
                return null;
            }

            return files.Where(f => f.Key.ToLowerInvariant().Split('-')[0] == language).Select(f => f.Value).FirstOrDefault();
        }

        private sealed class CsvSource : IDictionarySource
        {
            private readonly string m_File;

            public CsvSource(string file)
            {
                m_File = file;
            }

            public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
            {
                var entries = new Dictionary<string, string>(StringComparer.Ordinal) { [s_ModNameId] = Mod.ModName };
                try
                {
                    foreach (List<string> row in ReadCsv(File.ReadAllText(m_File, Encoding.UTF8)))
                    {
                        if (row.Count >= 2 && !string.IsNullOrEmpty(row[1]) && s_OptionIds.TryGetValue(row[0], out string id))
                        {
                            entries[id] = row[1];
                        }
                    }
                }
                catch (Exception ex)
                {
                    Mod.log.Error(ex, $"Translations: cannot read {m_File}");
                }

                return entries;
            }

            public void Unload()
            {
            }

            public override string ToString() => $"ChirperUIRestrictions {Path.GetFileName(m_File)}";
        }

        /// <summary>Minimal CSV reader: quoted fields, "" inside quotes, commas and line breaks in quotes ('\r' dropped).</summary>
        private static IEnumerable<List<string>> ReadCsv(string text)
        {
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            int i = text.Length > 0 && text[0] == '﻿' ? 1 : 0;
            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            quoted = false;
                        }
                    }
                    else if (c != '\r')
                    {
                        // A line break inside quotes stays "\n": a Git checkout with CRLF would otherwise leave '\r' in the text.
                        field.Append(c);
                    }
                }
                else if (c == '"')
                {
                    quoted = true;
                }
                else if (c == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    {
                        i++;
                    }

                    row.Add(field.ToString());
                    field.Clear();
                    if (row.Count > 1 || row[0].Length > 0)
                    {
                        yield return row;
                    }

                    row = new List<string>();
                }
                else
                {
                    field.Append(c);
                }
            }

            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                yield return row;
            }
        }
    }
}
