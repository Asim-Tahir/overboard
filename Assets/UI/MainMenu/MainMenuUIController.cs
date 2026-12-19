using System.Collections.Generic;
using System.Linq;

using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Scripting.LifecycleManagement;

using Overboard.Audio;
using Overboard.Localization;
using Overboard.SceneManagement;
using Overboard.Settings;
using Overboard.UI.Common.Animation;

namespace Overboard.UI.MainMenu
{
    [RequireComponent(typeof(PanelRenderer))]
    [NoAutoStaticsCleanup]
    public class MainMenuUIController : MonoBehaviour
    {
        [SerializeField, Scene, Label("Next Scene")] private string _nextSceneName = "SelectionScene";

        private PanelRenderer _panelRenderer;
        private VisualElement _root;
        private VisualElement _howToPlayPanel;
        private VisualElement _howToPlayDialog;
        private Button _playButton;
        private Button _howToPlayButton;
        private Button _quitButton;
        private Button _closeHowToPlayButton;
        private Button _settingsButton;
        private Button _closeSettingsButton;
        private VisualElement _settingsPanel;
        private VisualElement _settingsDialog;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Label _musicValueLabel;
        private Label _sfxValueLabel;
        private Button _musicMuteButton;
        private Button _sfxMuteButton;
        private Label _footerLabel;
        private int _lastUIVersion = -1;

        private Label _taglineLabel;
        private Label _howToPlayTitle;
        private Label _howToPlayNoteLabel;
        private Label _pushDescLabel;
        private Label _brakeDescLabel;
        private Label _leanDescLabel;
        private Label _ollieDescLabel;
        private Label _respawnDescLabel;
        private Label _lookDescLabel;
        private Label _settingsTitle;
        private Label _musicLabel;
        private Label _sfxLabel;
        private Label _languageLabel;
        private DropdownField _languageDropdown;
        private bool _refreshingLanguage;
        private Label _creditsTitle;

        private Button _creditsButton;
        private Button _closeCreditsButton;
        private VisualElement _creditsPanel;
        private VisualElement _creditsDialog;
        private ScrollView _creditsScroll;

        private readonly SettingsPrefManager _settingsPrefManager = SettingsPrefManager.GetInstance();

        private readonly struct CreditEntry
        {
            public CreditEntry(string title, string author, string assetUrl = null, string authorUrl = null)
            {
                Title = title;
                Author = author;
                AssetUrl = assetUrl;
                AuthorUrl = authorUrl;
            }

            public string Title { get; }
            public string Author { get; }
            public string AssetUrl { get; }
            public string AuthorUrl { get; }
        }

        // Mirrors the Credit section of README.md.
        private static readonly CreditEntry[] CreditEntries =
        {
            new(
                title: "Lostar Font",
                author: "Riyadh Rahman",
                assetUrl: "https://www.dafont.com/lostar.font",
                authorUrl: "https://www.dafont.com/riyadh-rahman.d7688"
            ),
            new(
                title: "Realistic Skateboard",
                author: "MatiDe",
                assetUrl: "https://www.cgtrader.com/free-3d-models/sports/equipment/realistic-skateboard-high-poly-3d-model-with-4k-textures",
                authorUrl: "https://www.cgtrader.com/designers/matide"
            ),
            new(
                title: "Bryce Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Bryce&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Remy Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Remy&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Megan Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Megan&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "James Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=James&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Adam Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Adam&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Sophie Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Sophie&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Jody Character Mesh",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Jody&type=Character",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Skateboarding Kick Push Animation",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Skateboarding+Kick+Push&type=Motion%2CMotionPack",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Skateboarding Idle Animation",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=Skateboarding+Idle&type=Motion%2CMotionPack",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Jumping Animation",
                author: "Mixamo",
                assetUrl: "https://www.mixamo.com/#/?page=1&query=%22Jumping+from+Action+Idle%22&type=Motion%2CMotionPack",
                authorUrl: "https://www.mixamo.com"
            ),
            new(
                title: "Spotlight and Structure",
                author: "SpaceZeta",
                assetUrl: "https://assetstore.unity.com/packages/3d/props/interior/spotlight-and-structure-141453",
                authorUrl: "https://assetstore.unity.com/publishers/41600"
            ),
            new(
                title: "Aston Martin Showroom Car",
                author: "tasnimfth72",
                assetUrl: "https://www.cgtrader.com/free-3d-models/car/luxury-car/aston-martin-car-in-a-show-room",
                authorUrl: "https://www.cgtrader.com/designers/tasnimfth72"
            ),
            new(
                title: "Naughty Attributes",
                author: "dbrizov",
                assetUrl: "https://github.com/dbrizov/NaughtyAttributes",
                authorUrl: "https://github.com/dbrizov"
            ),
            new(
                title: "LT Glockenspiel Font",
                author: "Daniel Lyons",
                assetUrl: "https://www.dafont.com/lt-glockenspiel.font",
                authorUrl: "https://www.dafont.com/profile.php?user=785516"
            ),
            new(
                title: "Cartoon Race Track - Oval",
                author: "RCC Design",
                assetUrl: "https://assetstore.unity.com/packages/3d/environments/roadways/cartoon-race-track-oval-175061",
                authorUrl: "https://assetstore.unity.com/publishers/22495"
            ),
            new(
                title: "Mouse Cursor",
                author: "Lordalpha1",
                assetUrl: "https://commons.wikimedia.org/wiki/File:Mouse-cursor-hand-pointer.svg",
                authorUrl: "https://commons.wikimedia.org/wiki/User:Lordalpha1"
            ),
            new(
                    title: "Controller & Keyboard Prompts",
                author: "Nicolae (XELU) Berbece & Paul Paun",
                assetUrl: "https://thoseawesomeguys.com/prompts/"
            ),
            new(
                title: "Chosen One Music",
                author: "OctoSound",
                assetUrl: "https://pixabay.com/music/funk-chosen-one-178816/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=178816",
                authorUrl: "https://pixabay.com/users/octosound-39205072/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=178816"
            ),
            new(
                title: "Extreme Racing Music",
                author: "StudioKolomna",
                assetUrl: "https://pixabay.com/music/rock-extreme-racing-636589/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=636589",
                authorUrl: "https://pixabay.com/users/studiokolomna-2073170/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=636589"
            ),
            new(
                title: "Race Start Beeps SFX",
                author: "transcendedlifting",
                assetUrl: "https://pixabay.com/sound-effects/film-special-effects-race-start-beeps-125125/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=125125",
                authorUrl: "https://pixabay.com/users/transcendedlifting-30596364/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=125125"
            ),
            new(
                title: "321 GO SFX",
                author: "Neo Theone",
                assetUrl: "https://pixabay.com/sound-effects/people-321-go-sfx-mrstokes302-588516/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=588516",
                authorUrl: "https://pixabay.com/users/mrstokes302-48032194/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=588516"
            )
        };

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _settingsPrefManager.Load();
        }

        private void OnEnable()
        {
            L10n.Initialize();
            L10n.LocaleChanged += ApplyLocalization;

            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            L10n.LocaleChanged -= ApplyLocalization;

            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            Unwire();
            _lastUIVersion = -1;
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

            if (_playButton != null)
            {
                _playButton.Focus();
            }
        }

        private void Wire(VisualElement root)
        {
            _root = root;

            _howToPlayPanel = root.Q<VisualElement>("howToPlayPanel");
            _howToPlayDialog = root.Q<VisualElement>("howToPlayDialog");
            _playButton = root.Q<Button>("playButton");
            _howToPlayButton = root.Q<Button>("howToPlayButton");
            _quitButton = root.Q<Button>("quitButton");
            _closeHowToPlayButton = root.Q<Button>("closeHowToPlayButton");
            _footerLabel = root.Q<Label>("footerLabel");

            _settingsButton = root.Q<Button>("settingsButton");
            _closeSettingsButton = root.Q<Button>("closeSettingsButton");
            _settingsPanel = root.Q<VisualElement>("settingsPanel");
            _settingsDialog = root.Q<VisualElement>("settingsDialog");
            _musicSlider = root.Q<Slider>("musicSlider");
            _sfxSlider = root.Q<Slider>("sfxSlider");
            _musicValueLabel = root.Q<Label>("musicValueLabel");
            _sfxValueLabel = root.Q<Label>("sfxValueLabel");
            _musicMuteButton = root.Q<Button>("musicMuteButton");
            _sfxMuteButton = root.Q<Button>("sfxMuteButton");

            _taglineLabel = root.Q<Label>("taglineLabel");
            _howToPlayTitle = root.Q<Label>("howToPlayTitle");
            _howToPlayNoteLabel = root.Q<Label>("howToPlayNoteLabel");
            _pushDescLabel = root.Q<Label>("pushDescLabel");
            _brakeDescLabel = root.Q<Label>("brakeDescLabel");
            _leanDescLabel = root.Q<Label>("leanDescLabel");
            _ollieDescLabel = root.Q<Label>("ollieDescLabel");
            _respawnDescLabel = root.Q<Label>("respawnDescLabel");
            _lookDescLabel = root.Q<Label>("lookDescLabel");
            _settingsTitle = root.Q<Label>("settingsTitle");
            _musicLabel = root.Q<Label>("musicLabel");
            _sfxLabel = root.Q<Label>("sfxLabel");
            _languageLabel = root.Q<Label>("languageLabel");
            _languageDropdown = root.Q<DropdownField>("languageDropdown");
            _creditsTitle = root.Q<Label>("creditsTitle");

            _creditsButton = root.Q<Button>("creditsButton");
            _closeCreditsButton = root.Q<Button>("closeCreditsButton");
            _creditsPanel = root.Q<VisualElement>("creditsPanel");
            _creditsDialog = root.Q<VisualElement>("creditsDialog");
            _creditsScroll = root.Q<ScrollView>("creditsScroll");

            if (_playButton != null)
            {
                _playButton.clicked += Play;
            }

            if (_howToPlayButton != null)
            {
                _howToPlayButton.clicked += ShowHowToPlay;
            }

            if (_quitButton != null)
            {
                _quitButton.clicked += Quit;
            }

            if (_closeHowToPlayButton != null)
            {
                _closeHowToPlayButton.clicked += HideHowToPlay;
            }

            if (_settingsButton != null)
            {
                _settingsButton.clicked += ShowSettings;
            }

            if (_closeSettingsButton != null)
            {
                _closeSettingsButton.clicked += HideSettings;
            }

            if (_creditsButton != null)
            {
                _creditsButton.clicked += ShowCredits;
            }

            if (_closeCreditsButton != null)
            {
                _closeCreditsButton.clicked += HideCredits;
            }

            BuildCredits();

            if (_musicSlider != null)
            {
                _musicSlider.RegisterValueChangedCallback(OnMusicVolumeChanged);
                _musicSlider.SetValueWithoutNotify(_settingsPrefManager.MusicVolume * 100f);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.RegisterValueChangedCallback(OnSFXVolumeChanged);
                _sfxSlider.SetValueWithoutNotify(_settingsPrefManager.SFXVolume * 100f);
            }

            if (_musicMuteButton != null)
            {
                _musicMuteButton.clicked += ToggleMusicMute;
            }

            if (_sfxMuteButton != null)
            {
                _sfxMuteButton.clicked += ToggleSFXMute;
            }

            UpdateVolumeControls();

            if (_languageDropdown != null)
            {
                _languageDropdown.RegisterValueChangedCallback(OnLanguageChanged);
                _languageDropdown.RegisterCallback<PointerDownEvent>(OnLanguageDropdownPointerDown);
            }

            root.RegisterCallback<KeyDownEvent>(OnKeyDown);

            if (_footerLabel != null)
            {
                _footerLabel.text = $"OVERBOARD - v{Application.version}";
            }

            ApplyLocalization();
        }

        private void Unwire()
        {
            if (_playButton != null)
            {
                _playButton.clicked -= Play;
            }

            if (_howToPlayButton != null)
            {
                _howToPlayButton.clicked -= ShowHowToPlay;
            }

            if (_quitButton != null)
            {
                _quitButton.clicked -= Quit;
            }

            if (_closeHowToPlayButton != null)
            {
                _closeHowToPlayButton.clicked -= HideHowToPlay;
            }

            if (_settingsButton != null)
            {
                _settingsButton.clicked -= ShowSettings;
            }

            if (_closeSettingsButton != null)
            {
                _closeSettingsButton.clicked -= HideSettings;
            }

            if (_creditsButton != null)
            {
                _creditsButton.clicked -= ShowCredits;
            }

            if (_closeCreditsButton != null)
            {
                _closeCreditsButton.clicked -= HideCredits;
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
            _howToPlayPanel = null;
            _howToPlayDialog = null;
            _playButton = null;
            _howToPlayButton = null;
            _quitButton = null;
            _closeHowToPlayButton = null;
            _settingsButton = null;
            _closeSettingsButton = null;
            _settingsPanel = null;
            _settingsDialog = null;
            _musicSlider = null;
            _sfxSlider = null;
            _musicValueLabel = null;
            _sfxValueLabel = null;
            _musicMuteButton = null;
            _sfxMuteButton = null;
            _footerLabel = null;
            _taglineLabel = null;
            _howToPlayTitle = null;
            _howToPlayNoteLabel = null;
            _pushDescLabel = null;
            _brakeDescLabel = null;
            _leanDescLabel = null;
            _ollieDescLabel = null;
            _respawnDescLabel = null;
            _lookDescLabel = null;
            _settingsTitle = null;
            _musicLabel = null;
            _sfxLabel = null;
            _languageLabel = null;
            _languageDropdown = null;
            _creditsTitle = null;
            _creditsButton = null;
            _closeCreditsButton = null;
            _creditsPanel = null;
            _creditsDialog = null;
            _creditsScroll = null;
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Escape)
            {
                return;
            }

            if (IsSettingsVisible())
            {
                HideSettings();
            }
            else if (IsCreditsVisible())
            {
                HideCredits();
            }
            else if (IsHowToPlayVisible())
            {
                HideHowToPlay();
            }
        }

        private bool IsHowToPlayVisible()
        {
            return _howToPlayPanel != null && !_howToPlayPanel.ClassListContains("hidden");
        }

        private void ApplyLocalization()
        {
            if (_root == null)
            {
                return;
            }

            SetText(_playButton, L10n.Get("menu.play"));
            SetText(_howToPlayButton, L10n.Get("menu.howToPlay"));
            SetText(_settingsButton, L10n.Get("menu.settings"));
            SetText(_creditsButton, L10n.Get("menu.credits"));
            SetText(_quitButton, L10n.Get("menu.quit"));
            SetText(_taglineLabel, L10n.Get("menu.tagline"));

            SetText(_howToPlayTitle, L10n.Get("menu.howToPlay"));
            SetText(_pushDescLabel, L10n.Get("howToPlay.push"));
            SetText(_brakeDescLabel, L10n.Get("howToPlay.brake"));
            SetText(_leanDescLabel, L10n.Get("howToPlay.lean"));
            SetText(_ollieDescLabel, L10n.Get("howToPlay.ollie"));
            SetText(_respawnDescLabel, L10n.Get("howToPlay.respawn"));
            SetText(_lookDescLabel, L10n.Get("howToPlay.look"));
            SetText(_howToPlayNoteLabel, L10n.Get("howToPlay.note"));
            SetText(_closeHowToPlayButton, L10n.Get("common.back"));

            SetText(_settingsTitle, L10n.Get("settings.title"));
            SetText(_musicLabel, L10n.Get("settings.music"));
            SetText(_sfxLabel, L10n.Get("settings.soundEffects"));
            SetText(_languageLabel, L10n.Get("settings.language"));
            RefreshLanguageDropdown();
            SetText(_closeSettingsButton, L10n.Get("common.back"));

            SetText(_creditsTitle, L10n.Get("credits.title"));
            SetText(_closeCreditsButton, L10n.Get("common.back"));

            BuildCredits();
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

        private static void SetText(TextElement element, string text)
        {
            if (element != null && !string.IsNullOrEmpty(text))
            {
                element.text = text;
            }
        }

        public void Play()
        {
            SceneLoader.LoadScene(_nextSceneName);
        }

        public void ShowHowToPlay()
        {
            if (_howToPlayPanel == null)
            {
                return;
            }

            _howToPlayPanel.RemoveFromClassList("hidden");
            UIShowAnimation.ShowWithPop(_howToPlayDialog);
            _closeHowToPlayButton?.Focus();
        }

        public void HideHowToPlay()
        {
            if (_howToPlayPanel == null)
            {
                return;
            }

            var overlay = _howToPlayPanel;
            UIShowAnimation.HideWithPop(_howToPlayDialog, () => overlay.AddToClassList("hidden"));
            _howToPlayButton?.Focus();
        }

        private bool IsCreditsVisible()
        {
            return _creditsPanel != null && !_creditsPanel.ClassListContains("hidden");
        }

        public void ShowCredits()
        {
            if (_creditsPanel == null)
            {
                return;
            }

            _creditsPanel.RemoveFromClassList("hidden");
            UIShowAnimation.ShowWithPop(_creditsDialog);
            _closeCreditsButton?.Focus();
        }

        public void HideCredits()
        {
            if (_creditsPanel == null)
            {
                return;
            }

            var overlay = _creditsPanel;
            UIShowAnimation.HideWithPop(_creditsDialog, () => overlay.AddToClassList("hidden"));
            _creditsButton?.Focus();
        }

        private void BuildCredits()
        {
            if (_creditsScroll == null)
            {
                return;
            }

            _creditsScroll.Clear();

            foreach (var entry in CreditEntries)
            {
                var row = new VisualElement();
                row.AddToClassList("credit-row");

                var title = new Label(entry.Title);
                title.AddToClassList("credit-title");
                MakeLink(title, entry.AssetUrl);

                var author = new Label(entry.Author);
                author.AddToClassList("credit-author");
                MakeLink(author, entry.AuthorUrl);

                var by = new Label(L10n.Get("credits.by"));
                by.AddToClassList("credit-by");

                row.Add(title);
                row.Add(by);
                row.Add(author);
                _creditsScroll.Add(row);
            }
        }

        /// <summary>Only labels with a URL become clickable links.</summary>
        private static void MakeLink(Label label, string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            label.AddToClassList("credit-link");
            label.tooltip = url;
            label.RegisterCallback<ClickEvent>(_ => Application.OpenURL(url));
        }

        private bool IsSettingsVisible()
        {
            return _settingsPanel != null && !_settingsPanel.ClassListContains("hidden");
        }

        public void ShowSettings()
        {
            if (_settingsPanel == null)
            {
                return;
            }

            RefreshSettingsControls();
            _settingsPanel.RemoveFromClassList("hidden");
            UIShowAnimation.ShowWithPop(_settingsDialog);
            _closeSettingsButton?.Focus();
        }

        public void HideSettings()
        {
            if (_settingsPanel == null)
            {
                return;
            }

            var overlay = _settingsPanel;
            UIShowAnimation.HideWithPop(_settingsDialog, () => overlay.AddToClassList("hidden"));
            _settingsButton?.Focus();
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

            button.EnableInClassList("muted", stateClass == "muted");
            button.EnableInClassList("volume-low", stateClass == "volume-low");
            button.EnableInClassList("volume-medium", stateClass == "volume-medium");
            button.EnableInClassList("volume-high", stateClass == "volume-high");
        }

        private static string GetVolumeStateClass(bool muted, float value)
        {
            if (muted || value <= 0f) return "muted";
            if (value < 34f) return "volume-low";
            if (value < 67f) return "volume-medium";

            return "volume-high";
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
