using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Scripting.LifecycleManagement;

using Overboard.Audio;
using Overboard.Localization;
using Overboard.SceneManagement;
using Overboard.UI.Extensions;
using Overboard.UI.Common.Animation;
using Overboard.UI.Common.Audio;
using Overboard.UI.Settings;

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
        private Label _creditsTitle;

        private Button _creditsButton;
        private Button _closeCreditsButton;
        private VisualElement _creditsPanel;
        private VisualElement _creditsDialog;
        private ScrollView _creditsScroll;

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
            ),
            new(
                title: "biskit Settings Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/settings.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "biskit Pause Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/pause.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "biskit Volume High Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-high.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "biskit Volume Low Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-low.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "biskit Volume Mute Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-mute.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "biskit Volume Off Icon",
                author: "Nikita Alekseiev",
                assetUrl: "https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-off.svg",
                authorUrl: "https://github.com/alekseevnn"
            ),
            new(
                title: "coolicons External Link Icon",
                author: "Kryston Schwarze",
                assetUrl: "https://github.com/krystonschwarze/coolicons/blob/main/icons/svg/fill/round/external-link.svg",
                authorUrl: "https://github.com/krystonschwarze"
            ),
            new(
                title: "UI Close Sound Effect",
                author: "LitUpSubway",
                assetUrl: "https://pixabay.com/sound-effects/technology-ui-close-sfx-513359/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=513359",
                authorUrl: "https://pixabay.com/users/litupsubway-55283183/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=513359"
            ),
            new(
                title: "UI Pop Sound Effect",
                author: "Unknown",
                assetUrl: "https://pixabay.com/sound-effects/film-special-effects-ui-pop-sound-316482/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=316482"
            ),
            new(
                title: "UI Error Sound Effect",
                author: "SoundShelfStudio",
                assetUrl: "https://pixabay.com/sound-effects/film-special-effects-ui-error-pop-515668/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=515668",
                authorUrl: "https://pixabay.com/users/soundshelfstudio-46480698/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=515668"
            ),
            new(
                title: "UI Hover Sound Effect",
                author: "Unknown",
                assetUrl: "https://pixabay.com/sound-effects/film-special-effects-ui-sounds-pack-5-19-359747/"
            ),
            new(
                title: "UI Click Sound Effect",
                author: "Unknown",
                assetUrl: "https://pixabay.com/sound-effects/film-special-effects-ui-sounds-pack-4-2-359741/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=359741"
            )
        };

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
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
            UIHoverSound.Attach(_root);
            UIClickSound.Attach(_root);

            _howToPlayPanel = root.Q<VisualElement>("howToPlayPanel");
            _howToPlayDialog = root.Q<VisualElement>("howToPlayDialog");
            _playButton = root.Q<Button>("playButton");
            _howToPlayButton = root.Q<Button>("howToPlayButton");
            _quitButton = root.Q<Button>("quitButton");
            _closeHowToPlayButton = root.Q<Button>("closeHowToPlayButton");
            _footerLabel = root.Q<Label>("footerLabel");

            _settingsButton = root.Q<Button>("settingsButton");

            _taglineLabel = root.Q<Label>("taglineLabel");
            _howToPlayTitle = root.Q<Label>("howToPlayTitle");
            _howToPlayNoteLabel = root.Q<Label>("howToPlayNoteLabel");
            _pushDescLabel = root.Q<Label>("pushDescLabel");
            _brakeDescLabel = root.Q<Label>("brakeDescLabel");
            _leanDescLabel = root.Q<Label>("leanDescLabel");
            _ollieDescLabel = root.Q<Label>("ollieDescLabel");
            _respawnDescLabel = root.Q<Label>("respawnDescLabel");
            _lookDescLabel = root.Q<Label>("lookDescLabel");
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
                _settingsButton.clicked += OpenSettings;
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

            root.RegisterCallback<KeyDownEvent>(OnKeyDown);

            if (_footerLabel != null)
            {
                _footerLabel.text = $"OVERBOARD - v{Application.version}";
            }

            ApplyLocalization();
        }

        private void Unwire()
        {
            UIHoverSound.Detach(_root);
            UIClickSound.Detach(_root);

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
                _settingsButton.clicked -= OpenSettings;
            }

            if (_creditsButton != null)
            {
                _creditsButton.clicked -= ShowCredits;
            }

            if (_closeCreditsButton != null)
            {
                _closeCreditsButton.clicked -= HideCredits;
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

            if (IsCreditsVisible())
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

            _playButton.SetText(L10n.Get("menu.play"));
            _howToPlayButton.SetText(L10n.Get("menu.howToPlay"));
            _settingsButton.SetText(L10n.Get("menu.settings"));
            _creditsButton.SetText(L10n.Get("menu.credits"));
            _quitButton.SetText(L10n.Get("menu.quit"));
            _taglineLabel.SetText(L10n.Get("menu.tagline"));

            _howToPlayTitle.SetText(L10n.Get("menu.howToPlay"));
            _pushDescLabel.SetText(L10n.Get("howToPlay.push"));
            _brakeDescLabel.SetText(L10n.Get("howToPlay.brake"));
            _leanDescLabel.SetText(L10n.Get("howToPlay.lean"));
            _ollieDescLabel.SetText(L10n.Get("howToPlay.ollie"));
            _respawnDescLabel.SetText(L10n.Get("howToPlay.respawn"));
            _lookDescLabel.SetText(L10n.Get("howToPlay.look"));
            _howToPlayNoteLabel.SetText(L10n.Get("howToPlay.note"));
            _closeHowToPlayButton.SetText(L10n.Get("common.back"));

            _creditsTitle.SetText(L10n.Get("credits.title"));
            _closeCreditsButton.SetText(L10n.Get("common.back"));

            BuildCredits();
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

            SoundEffectManager.Instance?.PlayPop();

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

            SoundEffectManager.Instance?.PlayClose();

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

            SoundEffectManager.Instance?.PlayPop();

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

            SoundEffectManager.Instance?.PlayClose();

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

                var titleGroup = CreateLinkGroup(entry.Title, "credit-title", entry.AssetUrl);
                var authorGroup = CreateLinkGroup(entry.Author, "credit-author", entry.AuthorUrl);

                var by = new Label(L10n.Get("credits.by"));
                by.AddToClassList("credit-by");

                row.Add(titleGroup);
                row.Add(by);
                row.Add(authorGroup);
                _creditsScroll.Add(row);
            }
        }

        /// <summary>Builds a link label with its external-link icon, if the URL exists.</summary>
        private static VisualElement CreateLinkGroup(string text, string textClass, string url)
        {
            var label = new Label(text);
            label.AddToClassList(textClass);

            var group = new VisualElement();
            group.AddToClassList("credit-link-group");
            group.Add(label);
            AddExternalLink(group, url);
            MakeLink(group, url);

            return group;
        }

        private static void AddExternalLink(VisualElement group, string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            var icon = new VisualElement();
            icon.AddToClassList("credit-external-link");
            icon.pickingMode = PickingMode.Ignore;
            group.Add(icon);
        }

        /// <summary>Only elements with a URL become clickable links.</summary>
        private static void MakeLink(VisualElement element, string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            element.AddToClassList("credit-link");
            element.tooltip = url;
            element.RegisterCallback<ClickEvent>(_ => Application.OpenURL(url));
        }

        public void OpenSettings()
        {
            SettingsUIController.Open(_settingsButton);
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
