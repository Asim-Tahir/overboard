using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Unity.Scripting.LifecycleManagement;

using Overboard.Audio;
using Overboard.Localization;
using Overboard.Settings;
using Overboard.UI.Extensions;
using Overboard.UI.Common.Animation;
using Overboard.UI.Common.Audio;

namespace Overboard.UI.Settings
{
    /// <summary>
    /// Shared settings overlay. Builds its own panel from Resources the first time
    /// it is opened, survives scene changes, and can pause gameplay while visible.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    [NoAutoStaticsCleanup]
    public class SettingsUIController : MonoBehaviour
    {
        private const string PANEL_SETTINGS_PATH = "UI/Common/PanelSettings";
        private const string VISUAL_TREE_PATH = "UI/Settings/Settings";

        private const int SORTING_ORDER = 900;

        private const string HIDDEN_CLASS = "hidden";

        public static SettingsUIController Instance { get; private set; }

        public VisualElement Root { get; private set; }

        public bool IsOpen
        {
            get
            {
                return _openRequested && _panel != null && !_panel.ClassListContains(HIDDEN_CLASS);
            }
        }

        private PanelRenderer _panelRenderer;
        private VisualElement _root;
        private VisualElement _panel;
        private VisualElement _dialog;
        private Label _title;
        private Label _musicLabel;
        private Label _sfxLabel;
        private Label _languageLabel;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Label _musicValueLabel;
        private Label _sfxValueLabel;
        private Button _musicMuteButton;
        private Button _sfxMuteButton;
        private Button _closeButton;
        private TabView _tabView;
        private Tab _audioTab;
        private Tab _languageTab;
        private DropdownField _languageDropdown;
        private SettingsTab _selectedTab = SettingsTab.Audio;
        private int _lastUIVersion = -1;
        private bool _refreshingLanguage;

        private bool _openRequested;
        private Focusable _opener;

        private readonly SettingsPrefManager _settingsPrefManager = SettingsPrefManager.GetInstance();

        /// <summary>
        /// Opens the shared settings overlay, creating its panel on first use.
        /// Pass <paramref name="pauseGame"/> to freeze gameplay while it is visible.
        /// </summary>
        public static SettingsUIController Open(Focusable opener = null, bool pauseGame = false)
        {
            if (Instance == null)
            {
                Create();
            }

            Instance?.OpenPanel(opener, pauseGame);
            return Instance;
        }

        /// <summary>Closes the overlay and resumes gameplay if it was paused.</summary>
        public static void Close()
        {
            Instance?.ClosePanel();
        }

        private static void Create()
        {
            var panelSettings = Resources.Load<PanelSettings>(PANEL_SETTINGS_PATH);
            var visualTree = Resources.Load<VisualTreeAsset>(VISUAL_TREE_PATH);

            if (panelSettings == null || visualTree == null)
            {
                Debug.LogError(
                    $"[{nameof(SettingsUIController)}] missing settings UI assets. Expected Resources/\"{PANEL_SETTINGS_PATH}\" and Resources/\"{VISUAL_TREE_PATH}\".",
                    null
                );
                return;
            }

            var root = new GameObject(nameof(SettingsUIController));
            root.SetActive(false);
            DontDestroyOnLoad(root);

            var panelRenderer = root.AddComponent<PanelRenderer>();
            panelRenderer.panelSettings = panelSettings;
            panelRenderer.visualTreeAsset = visualTree;
            panelRenderer.sortingOrder = SORTING_ORDER;

            root.AddComponent<SettingsUIController>();

            root.SetActive(true);
        }

        private void Awake()
        {
            Instance = this;
            _panelRenderer = GetComponent<PanelRenderer>();
            _settingsPrefManager.Load();
        }

        private void OnEnable()
        {
            L10n.Initialize();
            L10n.LocaleChanged += ApplyLocalization;
            SceneManager.sceneLoaded += OnSceneLoaded;

            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            L10n.LocaleChanged -= ApplyLocalization;
            SceneManager.sceneLoaded -= OnSceneLoaded;

            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            Unwire();
            _lastUIVersion = -1;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            GameState.Resume();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ClosePanel();
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == _lastUIVersion && _root != null)
            {
                return;
            }

            _lastUIVersion = version;

            Unwire();
            Wire(root);

            ApplyLocalization();
            RefreshSettingsControls();

            if (_openRequested)
            {
                ShowImmediate();
            }
            else
            {
                _panel?.AddToClassList(HIDDEN_CLASS);
            }
        }

        private void Wire(VisualElement root)
        {
            _root = root;
            Root = root;
            UIHoverSound.Attach(_root);
            UIClickSound.Attach(_root);

            _panel = root.Q<VisualElement>("settingsPanel");
            _dialog = root.Q<VisualElement>("settingsDialog");
            _title = root.Q<Label>("settingsTitle");
            _musicLabel = root.Q<Label>("musicLabel");
            _sfxLabel = root.Q<Label>("sfxLabel");
            _languageLabel = root.Q<Label>("languageLabel");
            _musicSlider = root.Q<Slider>("musicSlider");
            _sfxSlider = root.Q<Slider>("sfxSlider");
            _musicValueLabel = root.Q<Label>("musicValueLabel");
            _sfxValueLabel = root.Q<Label>("sfxValueLabel");
            _musicMuteButton = root.Q<Button>("musicMuteButton");
            _sfxMuteButton = root.Q<Button>("sfxMuteButton");
            _closeButton = root.Q<Button>("closeSettingsButton");
            _tabView = root.Q<TabView>("settingsTabView");
            _audioTab = root.Q<Tab>("audioTab");
            _languageTab = root.Q<Tab>("languageTab");
            _languageDropdown = root.Q<DropdownField>("languageDropdown");

            if (_closeButton != null)
            {
                _closeButton.clicked += ClosePanel;
            }

            if (_tabView != null)
            {
                _tabView.activeTabChanged += OnActiveTabChanged;
            }

            if (_musicSlider != null)
            {
                _musicSlider.RegisterValueChangedCallback(OnMusicVolumeChanged);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.RegisterValueChangedCallback(OnSFXVolumeChanged);
            }

            if (_musicMuteButton != null)
            {
                _musicMuteButton.clicked += ToggleMusicMute;
            }

            if (_sfxMuteButton != null)
            {
                _sfxMuteButton.clicked += ToggleSFXMute;
            }

            if (_languageDropdown != null)
            {
                _languageDropdown.RegisterValueChangedCallback(OnLanguageChanged);
                _languageDropdown.RegisterCallback<PointerDownEvent>(OnLanguageDropdownPointerDown);
            }

            root.RegisterCallback<KeyDownEvent>(OnKeyDown);

            if (_tabView != null)
            {
                _tabView.selectedTabIndex = _selectedTab == SettingsTab.Language && _languageTab != null
                    ? (int)SettingsTab.Language
                    : (int)SettingsTab.Audio;
            }
        }

        private void Unwire()
        {
            UIHoverSound.Detach(_root);
            UIClickSound.Detach(_root);

            if (_closeButton != null)
            {
                _closeButton.clicked -= ClosePanel;
            }

            if (_tabView != null)
            {
                _tabView.activeTabChanged -= OnActiveTabChanged;
            }

            if (_musicSlider != null)
            {
                _musicSlider.UnregisterValueChangedCallback(OnMusicVolumeChanged);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.UnregisterValueChangedCallback(OnSFXVolumeChanged);
            }

            if (_musicMuteButton != null)
            {
                _musicMuteButton.clicked -= ToggleMusicMute;
            }

            if (_sfxMuteButton != null)
            {
                _sfxMuteButton.clicked -= ToggleSFXMute;
            }

            if (_languageDropdown != null)
            {
                _languageDropdown.UnregisterValueChangedCallback(OnLanguageChanged);
                _languageDropdown.UnregisterCallback<PointerDownEvent>(OnLanguageDropdownPointerDown);
                _languageDropdown.RemoveFromClassList("unity-base-popup-field--open");
            }

            if (_root != null)
            {
                _root.UnregisterCallback<KeyDownEvent>(OnKeyDown);
            }

            _root = null;
            Root = null;
            _panel = null;
            _dialog = null;
            _title = null;
            _musicLabel = null;
            _sfxLabel = null;
            _languageLabel = null;
            _musicSlider = null;
            _sfxSlider = null;
            _musicValueLabel = null;
            _sfxValueLabel = null;
            _musicMuteButton = null;
            _sfxMuteButton = null;
            _closeButton = null;
            _tabView = null;
            _audioTab = null;
            _languageTab = null;
            _languageDropdown = null;
        }

        private void OpenPanel(Focusable opener, bool pauseGame)
        {
            if (opener != null)
            {
                _opener = opener;
            }

            _openRequested = true;

            if (pauseGame)
            {
                GameState.Pause();
            }

            if (_panel != null)
            {
                Show();
            }
        }

        private void ClosePanel()
        {
            bool wasOpen = _openRequested;
            _openRequested = false;

            GameState.Resume();

            if (_panel != null && !_panel.ClassListContains(HIDDEN_CLASS))
            {
                Hide();
            }

            if (wasOpen && _opener != null && (_opener is not VisualElement openerElement || openerElement.panel != null))
            {
                _opener.Focus();
            }

            _opener = null;
        }

        private void Show()
        {
            RefreshSettingsControls();
            SoundEffectManager.Instance?.PlayPop();
            _panel.RemoveFromClassList(HIDDEN_CLASS);
            UIShowAnimation.ShowWithPop(_dialog);
            _closeButton?.Focus();
        }

        private void ShowImmediate()
        {
            if (_panel.ClassListContains(HIDDEN_CLASS))
            {
                SoundEffectManager.Instance?.PlayPop();
            }

            _panel.RemoveFromClassList(HIDDEN_CLASS);
            _closeButton?.Focus();
        }

        private void Hide()
        {
            SoundEffectManager.Instance?.PlayClose();

            var panel = _panel;
            UIShowAnimation.HideWithPop(_dialog, () => panel.AddToClassList(HIDDEN_CLASS));
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Escape || !IsOpen)
            {
                return;
            }

            ClosePanel();
            evt.StopPropagation();
        }

        private void OnActiveTabChanged(Tab previousTab, Tab activeTab)
        {
            if (_tabView != null)
            {
                _selectedTab = _tabView.selectedTabIndex == (int)SettingsTab.Language
                    ? SettingsTab.Language
                    : SettingsTab.Audio;
            }
        }

        private void ApplyLocalization()
        {
            if (_root == null)
            {
                return;
            }

            _title.SetText(L10n.Get("settings.title"));
            _musicLabel.SetText(L10n.Get("settings.music"));
            _sfxLabel.SetText(L10n.Get("settings.soundEffects"));
            _languageLabel.SetText(L10n.Get("settings.language"));
            string audioTabLabel = L10n.Get("settings.audio");
            if (_audioTab != null && !string.IsNullOrEmpty(audioTabLabel))
            {
                _audioTab.label = audioTabLabel;
            }

            string languageTabLabel = L10n.Get("settings.language");
            if (_languageTab != null && !string.IsNullOrEmpty(languageTabLabel))
            {
                _languageTab.label = languageTabLabel;
            }
            _closeButton.SetText(L10n.Get("common.back"));
            RefreshLanguageDropdown();
        }

        private void OnLanguageChanged(ChangeEvent<string> evt)
        {
            if (_refreshingLanguage || _languageDropdown == null)
            {
                return;
            }

            L10n.SetLanguage(evt.newValue);
        }

        private void OnLanguageDropdownPointerDown(PointerDownEvent evt)
        {
            _languageDropdown.schedule.Execute(ConfigureLanguagePopup).ExecuteLater(0);
        }

        private void ConfigureLanguagePopup()
        {
            var popup = _languageDropdown?.panel?.visualTree?.Q<ScrollView>(className: "unity-base-dropdown__container-inner");
            if (popup == null)
            {
                return;
            }

            popup.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            popup.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            popup.RegisterCallback<GeometryChangedEvent>(OnLanguagePopupGeometryChanged);
            popup.RegisterCallback<DetachFromPanelEvent>(OnLanguagePopupClosed);

            int selected = _languageDropdown.index;
            var items = popup.contentContainer.Children().ToList();
            for (int i = 0; i < items.Count; i++)
            {
                items[i].EnableInClassList("selected", i == selected);
            }

            _languageDropdown.AddToClassList("unity-base-popup-field--open");
        }

        private void OnLanguagePopupClosed(DetachFromPanelEvent evt)
        {
            _languageDropdown?.RemoveFromClassList("unity-base-popup-field--open");
        }

        private static void OnLanguagePopupGeometryChanged(GeometryChangedEvent evt)
        {
            if (evt.currentTarget is not ScrollView popup)
            {
                return;
            }

            float contentWidth = popup.contentContainer.layout.width;
            if (contentWidth <= popup.layout.width + 0.5f)
            {
                return;
            }

            float panelWidth = popup.panel != null ? popup.panel.visualTree.layout.width : contentWidth;
            float maxWidth = panelWidth - popup.worldBound.x - 24f;
            popup.style.width = Mathf.Max(popup.layout.width, Mathf.Min(contentWidth, maxWidth));
        }

        private void RefreshLanguageDropdown()
        {
            if (_languageDropdown == null)
            {
                return;
            }

            _refreshingLanguage = true;

            var languages = L10n.AvailableLanguages;
            var codes = new List<string>(languages.Count);
            foreach (var language in languages)
            {
                codes.Add(language.Identifier.Code);
            }

            _languageDropdown.choices = codes;
            _languageDropdown.formatSelectedValueCallback = L10n.GetLanguageName;
            _languageDropdown.formatListItemCallback = L10n.GetLanguageName;

            var current = L10n.CurrentLocale;
            _languageDropdown.SetValueWithoutNotify(current != null ? current.Identifier.Code : null);

            _refreshingLanguage = false;
        }

        private void RefreshSettingsControls()
        {
            if (_musicSlider != null)
            {
                _musicSlider.SetValueWithoutNotify(_settingsPrefManager.MusicVolume * 100f);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.SetValueWithoutNotify(_settingsPrefManager.SFXVolume * 100f);
            }

            UpdateVolumeControls();
        }

        private void OnMusicVolumeChanged(ChangeEvent<float> evt)
        {
            float volume = evt.newValue / 100f;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicVolume(volume);
            }
            else
            {
                _settingsPrefManager.SetMusicVolume(volume);
            }

            UpdateVolumeControls();
        }

        private void OnSFXVolumeChanged(ChangeEvent<float> evt)
        {
            float volume = evt.newValue / 100f;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSFXVolume(volume);
            }
            else
            {
                _settingsPrefManager.SetSFXVolume(volume);
            }

            UpdateVolumeControls();
        }

        private void UpdateVolumeLabels()
        {
            if (_musicValueLabel != null && _musicSlider != null)
            {
                _musicValueLabel.text = $"{Mathf.RoundToInt(_musicSlider.value)}%";
            }

            if (_sfxValueLabel != null && _sfxSlider != null)
            {
                _sfxValueLabel.text = $"{Mathf.RoundToInt(_sfxSlider.value)}%";
            }
        }

        private void ToggleMusicMute()
        {
            bool muted = !_settingsPrefManager.MusicMuted;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicMuted(muted);
            }
            else
            {
                _settingsPrefManager.SetMusicMuted(muted);
            }

            UpdateVolumeControls();
        }

        private void ToggleSFXMute()
        {
            bool muted = !_settingsPrefManager.SFXMuted;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSFXMuted(muted);
            }
            else
            {
                _settingsPrefManager.SetSFXMuted(muted);
            }

            UpdateVolumeControls();
        }

        private void UpdateVolumeControls()
        {
            UpdateVolumeLabels();
            UpdateVolumeIcons();
        }

        private void UpdateVolumeIcons()
        {
            UpdateVolumeIcon(_musicMuteButton, _settingsPrefManager.MusicMuted, _musicSlider);
            UpdateVolumeIcon(_sfxMuteButton, _settingsPrefManager.SFXMuted, _sfxSlider);
        }

        private static void UpdateVolumeIcon(Button button, bool muted, Slider slider)
        {
            if (button == null)
            {
                return;
            }

            float value = slider != null ? slider.value : 0f;
            string stateClass = GetVolumeStateClass(muted, value);

            button.EnableInClassList("volume-mute", stateClass == "volume-mute");
            button.EnableInClassList("volume-zero", stateClass == "volume-zero");
            button.EnableInClassList("volume-low", stateClass == "volume-low");
            button.EnableInClassList("volume-medium", stateClass == "volume-medium");
            button.EnableInClassList("volume-high", stateClass == "volume-high");
        }

        private static string GetVolumeStateClass(bool muted, float value)
        {
            if (muted) return "volume-mute";
            if (value <= 0f) return "volume-zero";
            if (value < 34f) return "volume-low";
            if (value < 67f) return "volume-medium";

            return "volume-high";
        }
    }
}
