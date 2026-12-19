using System;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Unity.Scripting.LifecycleManagement;

namespace Overboard.Localization
{
    /// <summary>
    /// Thin wrapper around the Unity Localization database so UI code can pull
    /// translated text by key and react when the player switches language.
    /// The supported languages come from the project's locale list, so adding a
    /// new language only requires a locale and a table column, not code changes.
    /// </summary>
    [AutoStaticsCleanup]
    public static partial class L10n
    {
        public const string DefaultTableName = "UI";

        private static bool _initialized;

        private static readonly Dictionary<string, StringTable> _tables = new();
        private static readonly HashSet<string> _requestedTables = new();
        private static readonly HashSet<string> _pendingTables = new();
        private static readonly HashSet<string> _failedTables = new();
        private static int _tableGeneration;

        /// <summary>Raised after the selected locale changes, or once the string table is loaded.</summary>
        public static event Action LocaleChanged;

        public static Locale CurrentLocale => LocalizationSettings.HasSettings ? LocalizationSettings.SelectedLocale : null;

        /// <summary>Every language configured in the Localization Settings, in list order.</summary>
        public static IReadOnlyList<Locale> AvailableLanguages
        {
            get
            {
                var provider = LocalizationSettings.HasSettings ? LocalizationSettings.AvailableLocales : null;
                return provider != null ? provider.Locales : Array.Empty<Locale>();
            }
        }

        public static string GetLanguageName(Locale locale)
        {
            if (locale == null)
            {
                return string.Empty;
            }

            var culture = locale.Identifier.CultureInfo;
            return culture != null ? culture.NativeName : locale.LocaleName;
        }

        /// <summary>Returns the display name for a locale code such as "tr-TR".</summary>
        public static string GetLanguageName(string localeCode)
        {
            var provider = LocalizationSettings.HasSettings ? LocalizationSettings.AvailableLocales : null;
            return provider != null ? GetLanguageName(provider.GetLocale(localeCode)) : localeCode;
        }

        /// <summary>
        /// Subscribes to locale changes, restores the player's saved language and
        /// preloads the UI table. Safe to call from every UI controller.
        /// </summary>
        public static void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            L10nPrefManager.GetInstance().Load();

            var initialization = LocalizationSettings.InitializationOperation;
            if (initialization.IsDone)
            {
                ApplyPreferredLocale();
            }
            else
            {
                initialization.Completed += _ => ApplyPreferredLocale();
            }

            RequestTable(DefaultTableName);
        }

        private static void RequestAllTables()
        {
            foreach (var tableName in _requestedTables)
            {
                RequestTable(tableName);
            }
        }

        private static void RequestTable(string tableName)
        {
            if (string.IsNullOrEmpty(tableName))
            {
                return;
            }

            _requestedTables.Add(tableName);

            if (_failedTables.Contains(tableName) || _pendingTables.Contains(tableName) || _tables.ContainsKey(tableName))
            {
                return;
            }

            _pendingTables.Add(tableName);

            int generation = _tableGeneration;
            var operation = LocalizationSettings.StringDatabase.GetTableAsync(tableName);
            operation.Completed += handle =>
            {
                if (generation != _tableGeneration)
                {
                    return;
                }

                _pendingTables.Remove(tableName);

                var table = handle.Result;
                if (table == null)
                {
                    _failedTables.Add(tableName);
                    return;
                }

                var current = LocalizationSettings.SelectedLocale;
                if (current != null && table.LocaleIdentifier.Code != current.Identifier.Code)
                {
                    return;
                }

                _tables[tableName] = table;
                LocaleChanged?.Invoke();
            };
        }

        private static void ApplyPreferredLocale()
        {
            var preferences = L10nPrefManager.GetInstance();
            string code = preferences.LocaleCode;
            if (string.IsNullOrEmpty(code))
            {
                code = preferences.DefaultLocaleCode;
            }

            if (string.IsNullOrEmpty(code))
            {
                return;
            }

            if (!LocalizationSettings.HasSettings)
            {
                return;
            }

            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (locale != null && LocalizationSettings.SelectedLocale != locale)
            {
                LocalizationSettings.SelectedLocale = locale;
            }
        }

        private static void OnSelectedLocaleChanged(Locale locale)
        {
            _tableGeneration++;
            _tables.Clear();
            _pendingTables.Clear();
            _failedTables.Clear();
            RequestAllTables();
        }

        /// <summary>Switches to <paramref name="locale"/> and remembers the choice.</summary>
        public static void SetLanguage(Locale locale)
        {
            if (locale == null || locale == LocalizationSettings.SelectedLocale)
            {
                return;
            }

            L10nPrefManager.GetInstance().SetLocaleCode(locale.Identifier.Code);
            LocalizationSettings.SelectedLocale = locale;
        }

        /// <summary>Switches to the locale with <paramref name="localeCode"/> (for example "tr-TR") and remembers the choice.</summary>
        public static void SetLanguage(string localeCode)
        {
            var provider = LocalizationSettings.HasSettings ? LocalizationSettings.AvailableLocales : null;
            if (provider != null)
            {
                SetLanguage(provider.GetLocale(localeCode));
            }
        }

        /// <summary>Returns the translated string for <paramref name="key"/> from the default UI table, formatted with <paramref name="args"/>.</summary>
        public static string Get(string key, params object[] args)
        {
            return GetFromTable(DefaultTableName, key, args);
        }

        /// <summary>Returns the translated string for <paramref name="key"/> from <paramref name="tableName"/>, formatted with <paramref name="args"/>.</summary>
        public static string GetFromTable(string tableName, string key, params object[] args)
        {
            Initialize();

            if (string.IsNullOrEmpty(tableName))
            {
                return string.Empty;
            }

            if (!_tables.TryGetValue(tableName, out var table) || table == null)
            {
                RequestTable(tableName);
                return string.Empty;
            }

            var entry = table.GetEntry(key);
            if (entry == null)
            {
                return key;
            }

            try
            {
                return entry.GetLocalizedString(null, args, null);
            }
            catch (FormatException)
            {
                return entry.Value;
            }
        }
    }
}
