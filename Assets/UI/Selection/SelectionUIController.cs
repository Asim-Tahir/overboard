using System;

using FluentValidation.Results;

using UnityEngine;
using UnityEngine.UIElements;

using Overboard.Localization;
using Overboard.Validation;
using Overboard.Validation.Player;
using Overboard.Skateboard;
using Overboard.UI.Common;
using Overboard.UI.Common.Animation;
using Overboard.UI.Settings;

namespace Overboard.UI.Selection
{
    [RequireComponent(typeof(PanelRenderer))]
    public class SelectionUIController : MonoBehaviour
    {
        public event Action<bool> OnCharacterPanelChanged;
        public event Action<bool> OnSkateboardPanelChanged;

        public VisualElement Root { get; private set; }

        public bool IsPlayerNameFocused
        {
            get
            {
                if (_playerNameField == null)
                {
                    return false;
                }

                var focused = _playerNameField.focusController?.focusedElement as VisualElement;

                while (focused != null)
                {
                    if (focused == _playerNameField)
                    {
                        return true;
                    }

                    focused = focused.parent;
                }

                return false;
            }
        }

        private PanelRenderer _panelRenderer;
        private VisualElement _characterPanel;
        private VisualElement _skateboardPanel;
        private bool _isCharacterPanelVisible = true;
        private bool _isSkateboardPanelVisible = false;

        private CharacterSelectionManager _characterManager;
        private SkateboardSelectionManager _skateboardManager;
        private readonly PlayerNameValidator _playerNameValidator = new();

        private Label _characterNameLabel;
        private Label _playerNameTitleLabel;
        private TextField _playerNameField;
        private Label _playerNameErrorLabel;
        private Label _characterSpeedLabel;
        private Label _characterHandlingLabel;
        private ProgressBar _characterSpeedBar;
        private ProgressBar _characterHandlingBar;
        private Button _characterPrevButton;
        private Button _characterNextButton;
        private Button _characterConfirmButton;

        private Label _skateboardNameLabel;
        private Label _skateboardCharacterLabel;
        private Label _skateboardSpeedLabel;
        private Label _skateboardHandlingLabel;
        private ProgressBar _skateboardSpeedBar;
        private ProgressBar _skateboardHandlingBar;
        private Button _skateboardPrevButton;
        private Button _skateboardNextButton;
        private Button _skateboardStartButton;
        private Button _skateboardBackButton;

        private Button _settingsButton;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _characterManager = FindAnyObjectByType<CharacterSelectionManager>();
            _skateboardManager = FindAnyObjectByType<SkateboardSelectionManager>();
        }

        private void OnEnable()
        {
            L10n.Initialize();
            L10n.LocaleChanged += ApplyLocalization;

            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }

            if (_characterManager != null)
            {
                _characterManager.OnDisplayChanged += RefreshCharacterUI;
            }

            if (_skateboardManager != null)
            {
                _skateboardManager.OnDisplayChanged += RefreshSkateboardUI;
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

            if (_characterManager != null)
            {
                _characterManager.OnDisplayChanged -= RefreshCharacterUI;
            }

            if (_skateboardManager != null)
            {
                _skateboardManager.OnDisplayChanged -= RefreshSkateboardUI;
            }
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            Root = root;
            _characterPanel = root.Q<VisualElement>("characterPanel");
            _skateboardPanel = root.Q<VisualElement>("skateboardPanel");
            ApplyPanelVisibility();
            Unwire();
            Wire(root);
        }

        public void ShowCharacterPanelOnly()
        {
            _isCharacterPanelVisible = true;
            _isSkateboardPanelVisible = false;
            ApplyPanelVisibility();
            OnCharacterPanelChanged?.Invoke(true);
            OnSkateboardPanelChanged?.Invoke(false);
        }

        public void ShowSkateboardPanelOnly()
        {
            _isCharacterPanelVisible = false;
            _isSkateboardPanelVisible = true;
            ApplyPanelVisibility();
            OnCharacterPanelChanged?.Invoke(false);
            OnSkateboardPanelChanged?.Invoke(true);
        }

        public void HideAllPanels()
        {
            _isCharacterPanelVisible = false;
            _isSkateboardPanelVisible = false;
            ApplyPanelVisibility();
            OnCharacterPanelChanged?.Invoke(false);
            OnSkateboardPanelChanged?.Invoke(false);
        }

        private void ApplyPanelVisibility()
        {
            SetPanelHidden(_characterPanel, !_isCharacterPanelVisible);
            SetPanelHidden(_skateboardPanel, !_isSkateboardPanelVisible);
        }

        private static void SetPanelHidden(VisualElement panel, bool hidden)
        {
            if (panel == null)
            {
                return;
            }

            if (hidden)
            {
                panel.AddToClassList("hidden");
            }
            else
            {
                UIShowAnimation.ShowWithPop(panel);
            }
        }

        private void Wire(VisualElement root)
        {
            _characterNameLabel = root.Q<Label>("characterNameLabel");
            _playerNameTitleLabel = root.Q<Label>("playerNameTitleLabel");
            _playerNameField = root.Q<TextField>("playerNameField");
            _playerNameErrorLabel = root.Q<Label>("playerNameErrorLabel");
            _characterSpeedLabel = root.Q<Label>("characterSpeedLabel");
            _characterHandlingLabel = root.Q<Label>("characterHandlingLabel");
            _characterSpeedBar = root.Q<ProgressBar>("characterSpeedBar");
            _characterHandlingBar = root.Q<ProgressBar>("characterHandlingBar");
            _characterPrevButton = root.Q<Button>("characterPrevButton");
            _characterNextButton = root.Q<Button>("characterNextButton");
            _characterConfirmButton = root.Q<Button>("characterConfirmButton");

            _skateboardNameLabel = root.Q<Label>("skateboardNameLabel");
            _skateboardCharacterLabel = root.Q<Label>("skateboardCharacterLabel");
            _skateboardSpeedLabel = root.Q<Label>("skateboardSpeedLabel");
            _skateboardHandlingLabel = root.Q<Label>("skateboardHandlingLabel");
            _skateboardSpeedBar = root.Q<ProgressBar>("skateboardSpeedBar");
            _skateboardHandlingBar = root.Q<ProgressBar>("skateboardHandlingBar");
            _skateboardPrevButton = root.Q<Button>("skateboardPrevButton");
            _skateboardNextButton = root.Q<Button>("skateboardNextButton");
            _skateboardStartButton = root.Q<Button>("skateboardStartButton");
            _skateboardBackButton = root.Q<Button>("skateboardBackButton");
            _settingsButton = root.Q<Button>("settingsButton");

            if (_settingsButton != null) _settingsButton.clicked += OpenSettings;

            if (_characterPrevButton != null && _characterManager != null) _characterPrevButton.clicked += _characterManager.PrevCharacter;
            if (_characterNextButton != null && _characterManager != null) _characterNextButton.clicked += _characterManager.NextCharacter;
            if (_characterConfirmButton != null) _characterConfirmButton.clicked += OnCharacterConfirmClicked;

            if (_skateboardPrevButton != null && _skateboardManager != null) _skateboardPrevButton.clicked += _skateboardManager.PrevSkateboard;
            if (_skateboardNextButton != null && _skateboardManager != null) _skateboardNextButton.clicked += _skateboardManager.NextSkateboard;
            if (_skateboardStartButton != null && _skateboardManager != null) _skateboardStartButton.clicked += _skateboardManager.StartGame;
            if (_skateboardBackButton != null && _skateboardManager != null) _skateboardBackButton.clicked += _skateboardManager.BackToCharacterSelection;

            if (_playerNameField != null) _playerNameField.RegisterValueChangedCallback(OnPlayerNameChanged);

            RefreshCharacterUI();
            RefreshSkateboardUI();
            ApplyLocalization();
        }

        private void Unwire()
        {
            if (_settingsButton != null) _settingsButton.clicked -= OpenSettings;

            if (_characterPrevButton != null && _characterManager != null) _characterPrevButton.clicked -= _characterManager.PrevCharacter;
            if (_characterNextButton != null && _characterManager != null) _characterNextButton.clicked -= _characterManager.NextCharacter;
            if (_characterConfirmButton != null) _characterConfirmButton.clicked -= OnCharacterConfirmClicked;

            if (_skateboardPrevButton != null && _skateboardManager != null) _skateboardPrevButton.clicked -= _skateboardManager.PrevSkateboard;
            if (_skateboardNextButton != null && _skateboardManager != null) _skateboardNextButton.clicked -= _skateboardManager.NextSkateboard;
            if (_skateboardStartButton != null && _skateboardManager != null) _skateboardStartButton.clicked -= _skateboardManager.StartGame;
            if (_skateboardBackButton != null && _skateboardManager != null) _skateboardBackButton.clicked -= _skateboardManager.BackToCharacterSelection;

            if (_playerNameField != null) _playerNameField.UnregisterValueChangedCallback(OnPlayerNameChanged);

            _characterNameLabel = null;
            _playerNameTitleLabel = null;
            _playerNameField = null;
            _playerNameErrorLabel = null;
            _characterSpeedLabel = null;
            _characterHandlingLabel = null;
            _characterSpeedBar = null;
            _characterHandlingBar = null;
            _characterPrevButton = null;
            _characterNextButton = null;
            _characterConfirmButton = null;

            _skateboardNameLabel = null;
            _skateboardCharacterLabel = null;
            _skateboardSpeedLabel = null;
            _skateboardHandlingLabel = null;
            _skateboardSpeedBar = null;
            _skateboardHandlingBar = null;
            _skateboardPrevButton = null;
            _skateboardNextButton = null;
            _skateboardStartButton = null;
            _skateboardBackButton = null;
            _settingsButton = null;
        }

        public void OpenSettings()
        {
            SettingsUIController.Open(_settingsButton);
        }

        private void RefreshCharacterUI()
        {
            var selected = CharacterSelectionManager.SelectedCharacter;
            if (selected == null) return;

            if (_characterNameLabel != null) _characterNameLabel.text = selected.Name;
            if (_playerNameField != null && _characterManager != null) _playerNameField.SetValueWithoutNotify(_characterManager.PlayerName);
            if (_characterSpeedBar != null) _characterSpeedBar.value = Mathf.Clamp01((selected.Speed - 10f) / 8f) * 100f;
            if (_characterHandlingBar != null) _characterHandlingBar.value = Mathf.Clamp01((selected.Handling - 10f) / 15f) * 100f;
        }

        private void RefreshSkateboardUI()
        {
            var selected = SkateboardSelectionManager.SelectedSkateboard;
            if (selected == null) return;

            if (_skateboardNameLabel != null) _skateboardNameLabel.text = selected.Name;
            if (_skateboardCharacterLabel != null)
            {
                var selectedCharacter = CharacterSelectionManager.SelectedCharacter;
                string playerName = _characterManager != null ? _characterManager.PlayerName : null;

                if (!string.IsNullOrEmpty(playerName))
                {
                    _skateboardCharacterLabel.text = playerName;
                }
                else
                {
                    _skateboardCharacterLabel.text = selectedCharacter != null ? selectedCharacter.Name : L10n.Get("selection.noCharacter");
                }
            }
            if (_skateboardSpeedBar != null) _skateboardSpeedBar.value = Mathf.Clamp01((selected.Speed - 10f) / 8f) * 100f;
            if (_skateboardHandlingBar != null) _skateboardHandlingBar.value = Mathf.Clamp01((selected.Handling - 10f) / 15f) * 100f;
        }

        private void OnCharacterConfirmClicked()
        {
            string name = PlayerNameValidator.Sanitize(_playerNameField != null ? _playerNameField.value : null);

            var result = _playerNameValidator.Validate(name);
            if (!result.IsValid)
            {
                ShowPlayerNameError(result);
                _playerNameField?.Focus();
                return;
            }

            HidePlayerNameError();
            _playerNameField?.SetValueWithoutNotify(name);
            _characterManager?.SetPlayerName(name);
            _characterManager?.ConfirmCharacter();
        }

        private void OnPlayerNameChanged(ChangeEvent<string> evt)
        {
            string sanitized = PlayerNameValidator.Sanitize(evt.newValue);

            if (sanitized != evt.newValue)
            {
                _playerNameField.SetValueWithoutNotify(sanitized);
            }

            HidePlayerNameError();
            _characterManager?.SetPlayerName(sanitized);
        }

        private void ShowPlayerNameError(ValidationResult result)
        {
            if (_playerNameErrorLabel == null)
            {
                return;
            }

            string fieldLabel = L10n.Get("selection.name");
            UITextUtility.SetText(
                _playerNameErrorLabel,
                ValidationMessage.Get(fieldLabel, result, PlayerNameValidator.MinLength, PlayerNameValidator.MaxLength)
            );
            _playerNameErrorLabel.RemoveFromClassList("hidden");
        }

        private void HidePlayerNameError()
        {
            _playerNameErrorLabel?.AddToClassList("hidden");
        }

        private void ApplyLocalization()
        {
            UITextUtility.SetText(_playerNameTitleLabel, L10n.Get("selection.name"));
            UITextUtility.SetText(_characterSpeedLabel, L10n.Get("selection.speed"));
            UITextUtility.SetText(_characterHandlingLabel, L10n.Get("selection.handling"));
            UITextUtility.SetText(_characterPrevButton, L10n.Get("selection.prev"));
            UITextUtility.SetText(_characterConfirmButton, L10n.Get("selection.select"));
            UITextUtility.SetText(_characterNextButton, L10n.Get("selection.next"));

            UITextUtility.SetText(_skateboardSpeedLabel, L10n.Get("selection.speed"));
            UITextUtility.SetText(_skateboardHandlingLabel, L10n.Get("selection.handling"));
            UITextUtility.SetText(_skateboardBackButton, L10n.Get("common.back"));
            UITextUtility.SetText(_skateboardPrevButton, L10n.Get("selection.prev"));
            UITextUtility.SetText(_skateboardStartButton, L10n.Get("selection.start"));
            UITextUtility.SetText(_skateboardNextButton, L10n.Get("selection.next"));
            if (_settingsButton != null)
            {
                _settingsButton.tooltip = L10n.Get("menu.settings");
            }

            RefreshSkateboardUI();
        }

        private void Start()
        {
            ShowCharacterPanelOnly();
        }
    }
}
