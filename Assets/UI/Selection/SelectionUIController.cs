using System;
using UnityEngine;
using UnityEngine.UIElements;

using Overboard.Skateboard;
using Overboard.UI.Common.Animation;

namespace Overboard.UI.Selection
{
    [RequireComponent(typeof(PanelRenderer))]
    public class SelectionUIController : MonoBehaviour
    {
        public event Action<bool> OnCharacterPanelChanged;
        public event Action<bool> OnSkateboardPanelChanged;

        public VisualElement Root { get; private set; }

        private PanelRenderer _panelRenderer;
        private VisualElement _characterPanel;
        private VisualElement _skateboardPanel;
        private bool _isCharacterPanelVisible = true;
        private bool _isSkateboardPanelVisible = false;

        private CharacterSelectionManager _characterManager;
        private SkateboardSelectionManager _skateboardManager;

        private Label _characterNameLabel;
        private ProgressBar _characterSpeedBar;
        private ProgressBar _characterHandlingBar;
        private Button _characterPrevButton;
        private Button _characterNextButton;
        private Button _characterConfirmButton;

        private Label _skateboardNameLabel;
        private Label _skateboardCharacterLabel;
        private ProgressBar _skateboardSpeedBar;
        private ProgressBar _skateboardHandlingBar;
        private Button _skateboardPrevButton;
        private Button _skateboardNextButton;
        private Button _skateboardStartButton;
        private Button _skateboardBackButton;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _characterManager = FindAnyObjectByType<CharacterSelectionManager>();
            _skateboardManager = FindAnyObjectByType<SkateboardSelectionManager>();
        }

        private void OnEnable()
        {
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
            _characterSpeedBar = root.Q<ProgressBar>("characterSpeedBar");
            _characterHandlingBar = root.Q<ProgressBar>("characterHandlingBar");
            _characterPrevButton = root.Q<Button>("characterPrevButton");
            _characterNextButton = root.Q<Button>("characterNextButton");
            _characterConfirmButton = root.Q<Button>("characterConfirmButton");

            _skateboardNameLabel = root.Q<Label>("skateboardNameLabel");
            _skateboardCharacterLabel = root.Q<Label>("skateboardCharacterLabel");
            _skateboardSpeedBar = root.Q<ProgressBar>("skateboardSpeedBar");
            _skateboardHandlingBar = root.Q<ProgressBar>("skateboardHandlingBar");
            _skateboardPrevButton = root.Q<Button>("skateboardPrevButton");
            _skateboardNextButton = root.Q<Button>("skateboardNextButton");
            _skateboardStartButton = root.Q<Button>("skateboardStartButton");
            _skateboardBackButton = root.Q<Button>("skateboardBackButton");

            if (_characterPrevButton != null && _characterManager != null) _characterPrevButton.clicked += _characterManager.PrevCharacter;
            if (_characterNextButton != null && _characterManager != null) _characterNextButton.clicked += _characterManager.NextCharacter;
            if (_characterConfirmButton != null && _characterManager != null) _characterConfirmButton.clicked += _characterManager.ConfirmCharacter;

            if (_skateboardPrevButton != null && _skateboardManager != null) _skateboardPrevButton.clicked += _skateboardManager.PrevSkateboard;
            if (_skateboardNextButton != null && _skateboardManager != null) _skateboardNextButton.clicked += _skateboardManager.NextSkateboard;
            if (_skateboardStartButton != null && _skateboardManager != null) _skateboardStartButton.clicked += _skateboardManager.StartGame;
            if (_skateboardBackButton != null && _skateboardManager != null) _skateboardBackButton.clicked += _skateboardManager.BackToCharacterSelection;

            RefreshCharacterUI();
            RefreshSkateboardUI();
        }

        private void Unwire()
        {
            if (_characterPrevButton != null && _characterManager != null) _characterPrevButton.clicked -= _characterManager.PrevCharacter;
            if (_characterNextButton != null && _characterManager != null) _characterNextButton.clicked -= _characterManager.NextCharacter;
            if (_characterConfirmButton != null && _characterManager != null) _characterConfirmButton.clicked -= _characterManager.ConfirmCharacter;

            if (_skateboardPrevButton != null && _skateboardManager != null) _skateboardPrevButton.clicked -= _skateboardManager.PrevSkateboard;
            if (_skateboardNextButton != null && _skateboardManager != null) _skateboardNextButton.clicked -= _skateboardManager.NextSkateboard;
            if (_skateboardStartButton != null && _skateboardManager != null) _skateboardStartButton.clicked -= _skateboardManager.StartGame;
            if (_skateboardBackButton != null && _skateboardManager != null) _skateboardBackButton.clicked -= _skateboardManager.BackToCharacterSelection;

            _characterNameLabel = null;
            _characterSpeedBar = null;
            _characterHandlingBar = null;
            _characterPrevButton = null;
            _characterNextButton = null;
            _characterConfirmButton = null;

            _skateboardNameLabel = null;
            _skateboardCharacterLabel = null;
            _skateboardSpeedBar = null;
            _skateboardHandlingBar = null;
            _skateboardPrevButton = null;
            _skateboardNextButton = null;
            _skateboardStartButton = null;
            _skateboardBackButton = null;
        }

        private void RefreshCharacterUI()
        {
            var selected = CharacterSelectionManager.SelectedCharacter;
            if (selected == null) return;

            if (_characterNameLabel != null) _characterNameLabel.text = selected.Name;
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
                _skateboardCharacterLabel.text = selectedCharacter != null ? selectedCharacter.Name : "No Character";
            }
            if (_skateboardSpeedBar != null) _skateboardSpeedBar.value = Mathf.Clamp01((selected.Speed - 10f) / 8f) * 100f;
            if (_skateboardHandlingBar != null) _skateboardHandlingBar.value = Mathf.Clamp01((selected.Handling - 10f) / 15f) * 100f;
        }

        private void Start()
        {
            ShowCharacterPanelOnly();
        }
    }
}
