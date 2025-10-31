using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace YourGame.Localization
{
    [Serializable]
    public class LocalizationData
    {
        public string key;
        public string value;
    }

    [Serializable]
    public class LocalizationLanguage
    {
        public string languageCode;
        public string languageName;
        public List<LocalizationData> entries = new List<LocalizationData>();
    }

    /// <summary>
    /// Manages game localization. Provides fast access to localized strings and notifies other systems of language changes.
    /// This is a persistent Singleton that should be placed in your first scene.
    /// </summary>
    [DisallowMultipleComponent]
    public class LocalizationManager : MonoBehaviour
    {
        #region Singleton
        /// <summary>
        /// The static instance of the LocalizationManager.
        /// Ensures only one instance exists.
        /// </summary>
        public static LocalizationManager Instance { get; private set; }
        #endregion

        #region Events
        /// <summary>
        /// Fired when the language is changed. UI systems should subscribe to this event to refresh their text.
        /// </summary>
        public static event Action OnLanguageChanged;
        #endregion

        [Header("Localization Settings")]
        [Tooltip("List of all available languages. This data will be processed into a more efficient structure at runtime.")]
        [SerializeField] private List<LocalizationLanguage> _languages = new List<LocalizationLanguage>();
        [Tooltip("The language code (e.g., 'en', 'ru') to use by default or when the player's preference is not set.")]
        [SerializeField] private string _defaultLanguageCode = "en";

        public string CurrentLanguageCode { get; private set; }

        private readonly Dictionary<string, Dictionary<string, string>> _languageDatabase = new Dictionary<string, Dictionary<string, string>>();
        private readonly Dictionary<string, string> _languageNames = new Dictionary<string, string>();
        private Dictionary<string, string> _currentLanguageDictionary;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Initialize()
        {
            _languageDatabase.Clear();
            _languageNames.Clear();

            if (_languages == null || _languages.Count == 0)
            {
                Debug.LogError("No languages have been defined in the LocalizationManager.", this);
                return;
            }

            foreach (var language in _languages)
            {
                if (string.IsNullOrEmpty(language.languageCode))
                {
                    Debug.LogWarning("Found a language entry with a null or empty language code. Skipping.", this);
                    continue;
                }

                _languageNames[language.languageCode] = language.languageName;
                var languageDict = new Dictionary<string, string>();
                foreach (var entry in language.entries)
                {
                    if (string.IsNullOrEmpty(entry.key))
                    {
                        Debug.LogWarning($"Found a localization entry with a null or empty key in language '{language.languageCode}'. Skipping.", this);
                        continue;
                    }
                    if (languageDict.ContainsKey(entry.key))
                    {
                        Debug.LogWarning($"Duplicate localization key '{entry.key}' found in language '{language.languageCode}'. The previous value will be overwritten.", this);
                    }
                    languageDict[entry.key] = entry.value;
                }
                _languageDatabase[language.languageCode] = languageDict;
            }

            string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", _defaultLanguageCode);
            SetLanguage(savedLanguage);
        }

        public void SetLanguage(string languageCode)
        {
            if (_languageDatabase.TryGetValue(languageCode, out var languageDict))
            {
                UpdateCurrentLanguage(languageCode, languageDict);
                return;
            }

            Debug.LogWarning($"Language '{languageCode}' not found. Attempting to fall back.");

            if (_languageDatabase.TryGetValue(_defaultLanguageCode, out var defaultDict))
            {
                Debug.LogWarning($"Falling back to default language: '{_defaultLanguageCode}'.");
                UpdateCurrentLanguage(_defaultLanguageCode, defaultDict);
                return;
            }

            if (_languageDatabase.Count > 0)
            {
                string firstLangCode = _languageDatabase.Keys.First();
                Debug.LogWarning($"Default language '{_defaultLanguageCode}' also not found. Falling back to the first available language: '{firstLangCode}'.");
                UpdateCurrentLanguage(firstLangCode, _languageDatabase[firstLangCode]);
                return;
            }

            Debug.LogError("No valid languages available in the database. Localization will not function.");
        }

        private void UpdateCurrentLanguage(string code, Dictionary<string, string> dictionary)
        {
            CurrentLanguageCode = code;
            _currentLanguageDictionary = dictionary;
            PlayerPrefs.SetString("SelectedLanguage", code);
            PlayerPrefs.Save();
            Debug.Log($"Language changed to: {code}");
            OnLanguageChanged?.Invoke();
        }

        public string GetLocalizedText(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            if (_currentLanguageDictionary != null && _currentLanguageDictionary.TryGetValue(key, out var value))
            {
                return value;
            }

            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.LogWarning($"Localization key not found: '{key}' for language '{CurrentLanguageCode}'");
            #endif

            return key;
        }

        public string GetCurrentLanguageName()
        {
            if (CurrentLanguageCode != null && _languageNames.TryGetValue(CurrentLanguageCode, out var name))
            {
                return name;
            }
            return "Unknown";
        }

        #region Helper Methods
        private const string ItemPrefix = "item_";
        private const string QuestPrefix = "quest_";
        private const string AchievementPrefix = "achievement_";
        private const string LocationPrefix = "location_";
        private const string NpcPrefix = "npc_";
        private const string DialoguePrefix = "dialogue_";

        public string GetItemName(string key) => GetLocalizedText($"{ItemPrefix}{key}");
        public string GetQuestName(string key) => GetLocalizedText($"{QuestPrefix}{key}");
        public string GetAchievementName(string key) => GetLocalizedText($"{AchievementPrefix}{key}");
        public string GetLocationName(string key) => GetLocalizedText($"{LocationPrefix}{key}");
        public string GetNPCName(string key) => GetLocalizedText($"{NpcPrefix}{key}");
        public string GetDialogueText(string key) => GetLocalizedText($"{DialoguePrefix}{key}");
        #endregion
    }
}