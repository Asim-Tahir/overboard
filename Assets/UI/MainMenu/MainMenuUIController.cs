using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

using Overboard.Audio;
using Overboard.Settings;
using Overboard.UI.Common.Animation;

namespace Overboard.UI.MainMenu
{
    [RequireComponent(typeof(PanelRenderer))]
    public class MainMenuUIController : MonoBehaviour
    {
        [SerializeField] private string _nextSceneName = "SelectionScene";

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
        private Label _footerLabel;
        private int _lastUIVersion = -1;

        private readonly SettingsPrefManager _settingsPrefManager = SettingsPrefManager.GetInstance();

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _settingsPrefManager.Load();
        }

        private void OnEnable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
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

            UpdateVolumeLabels();

            root.RegisterCallback<KeyDownEvent>(OnKeyDown);

            if (_footerLabel != null)
            {
                _footerLabel.text = $"OVERBOARD - v{Application.version}";
            }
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

            if (_musicSlider != null)
            {
                _musicSlider.UnregisterValueChangedCallback(OnMusicVolumeChanged);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.UnregisterValueChangedCallback(OnSFXVolumeChanged);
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
            _footerLabel = null;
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
            else if (IsHowToPlayVisible())
            {
                HideHowToPlay();
            }
        }

        private bool IsHowToPlayVisible()
        {
            return _howToPlayPanel != null && !_howToPlayPanel.ClassListContains("hidden");
        }

        public void Play()
        {
            SceneManager.LoadScene(_nextSceneName);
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

            UpdateVolumeLabels();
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

            UpdateVolumeLabels();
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

            UpdateVolumeLabels();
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
