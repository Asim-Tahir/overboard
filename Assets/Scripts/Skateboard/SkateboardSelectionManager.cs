using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using Overboard.Showroom;
using Overboard.Showroom.Spotlight;

namespace Overboard.Skateboard
{
    public class SkateboardSelectionManager : MonoBehaviour
    {
        [SerializeField] private List<SkateboardSO> _skateboards;
        [SerializeField] private List<LightingTrussDriver> _lightingTrussDrivers;
        [SerializeField] private Transform _previewSpawnPoint;
        [SerializeField] private float _rotationSpeed = 25f;
        [SerializeField] private float _rotationResetSmoothing = 2f;

        private Quaternion _verticalRotation;

        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _characterNameText;

        [SerializeField] private Slider _speedSlider;
        [SerializeField] private Slider _handlingSlider;

        [SerializeField] private Button _prevButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _backButton;

        [Header("UI")]
        [SerializeField] private ShowroomSelectionUIManager _uiManager;

        [SerializeField] private string _gameSceneName = "GameScene";
        [SerializeField] private InputActionReference _navigateAction;
        [SerializeField] private InputActionReference _submitAction;

        private Rigidbody _deckRigidbody;

        private int _currentIndex = 0;

        private GameObject _currentPreviewInstance;

        private GamePrefManager _gamePrefManager = GamePrefManager.GetInstance();

        private bool _skateboardPanelVisible = false;

        public static SkateboardSO SelectedSkateboard { get; private set; }

        private void Awake()
        {
            _gamePrefManager.Load();
        }

        private void OnEnable()
        {
            if (_prevButton != null)
            {
                _prevButton.onClick.AddListener(PrevSkateboard);
            }

            if (_nextButton != null)
            {
                _nextButton.onClick.AddListener(NextSkateboard);
            }

            if (_startButton != null)
            {
                _startButton.onClick.AddListener(StartGame);
            }

            if (_backButton != null)
            {
                _backButton.onClick.AddListener(BackToCharacterSelection);
            }

            if (_navigateAction != null)
            {
                _navigateAction.action.Enable();
                _navigateAction.action.performed += OnNavigatePerformed;
            }

            if (_submitAction != null)
            {
                _submitAction.action.Enable();
                _submitAction.action.performed += OnSubmitPerformed;
            }

            if (_uiManager != null)
            {
                _uiManager.OnSkateboardPanelChanged += OnSkateboardPanelChanged;
            }
        }

        private void OnDisable()
        {
            if (_prevButton != null)
            {
                _prevButton.onClick.RemoveListener(PrevSkateboard);
            }

            if (_nextButton != null)
            {
                _nextButton.onClick.RemoveListener(NextSkateboard);
            }

            if (_startButton != null)
            {
                _startButton.onClick.RemoveListener(StartGame);
            }

            if (_backButton != null)
            {
                _backButton.onClick.RemoveListener(BackToCharacterSelection);
            }

            if (_navigateAction != null)
            {
                _navigateAction.action.performed -= OnNavigatePerformed;
                _navigateAction.action.Disable();
            }

            if (_submitAction != null)
            {
                _submitAction.action.performed -= OnSubmitPerformed;
                _submitAction.action.Disable();
            }

            if (_uiManager != null)
            {
                _uiManager.OnSkateboardPanelChanged -= OnSkateboardPanelChanged;
            }
        }

        private void Start()
        {
            if (_skateboards == null || _skateboards.Count == 0)
            {
                Debug.LogError("Skateboard list is empty.");
                return;
            }

            _currentIndex = _gamePrefManager.SelectedSkateboardIndex;

            if (_currentIndex >= _skateboards.Count)
            {
                _currentIndex = 0;
            }

            _verticalRotation = _previewSpawnPoint.rotation * Quaternion.Euler(270f, 0f, 360f - 45f);
        }

        private void FixedUpdate()
        {
            RotateSkateboard();
        }

        private void RotateSkateboard()
        {
            if (_deckRigidbody == null) return;

            if (!_skateboardPanelVisible)
            {
                _deckRigidbody.MoveRotation(
                    Quaternion.Slerp(
                        _deckRigidbody.rotation,
                        _verticalRotation,
                        _rotationResetSmoothing * Time.fixedDeltaTime
                    )
                );
                return;
            }

            var deltaRotation = Quaternion.Euler(_rotationSpeed * Time.fixedDeltaTime * Vector3.forward);
            _deckRigidbody.MoveRotation(_deckRigidbody.rotation * deltaRotation);
        }

        private Rigidbody FindRigidbodyChild(Transform parent, string childName)
        {
            foreach (var rb in parent.GetComponentsInChildren<Rigidbody>(false))
            {
                if (rb.gameObject.name == childName)
                    return rb;
            }

            return null;
        }

        private void OnNavigatePerformed(InputAction.CallbackContext context)
        {
            Vector2 input = context.ReadValue<Vector2>();

            if (input.x > 0.5f) NextSkateboard();
            else if (input.x < -0.5f) PrevSkateboard();
        }

        private void OnSubmitPerformed(InputAction.CallbackContext context)
        {
            StartGame();
        }

        private void OnSkateboardPanelChanged(bool isOpen)
        {
            _skateboardPanelVisible = isOpen;

            if (isOpen)
            {
                UpdateSkateboardDisplay();
            }
        }

        public void NextSkateboard()
        {
            _currentIndex = (_currentIndex + 1) % _skateboards.Count;

            UpdateSkateboardDisplay();
        }

        public void PrevSkateboard()
        {
            _currentIndex--;

            if (_currentIndex < 0)
            {
                _currentIndex = _skateboards.Count - 1;
            }

            UpdateSkateboardDisplay();
        }

        public void UpdateSkateboardDisplay()
        {
            var currentSkateboard = _skateboards[_currentIndex];
            SelectedSkateboard = currentSkateboard;

            _nameText.text = currentSkateboard.Name;
            _speedSlider.value = Mathf.Clamp01((currentSkateboard.Speed - 10f) / 8f);
            _handlingSlider.value = Mathf.Clamp01((currentSkateboard.Handling - 10f) / 15f);

            if (_lightingTrussDrivers != null)
            {
                foreach (var lightingTrussDriver in _lightingTrussDrivers)
                {
                    if (lightingTrussDriver != null && currentSkateboard.ColorPalette != null)
                    {
                        lightingTrussDriver.SetColorPalette(currentSkateboard.ColorPalette);
                        lightingTrussDriver.ApplyColorPalette();
                    }
                }
            }

            InitializePreview();
            UpdateCharacterNameDisplay();
        }

        private void UpdateCharacterNameDisplay()
        {
            if (_characterNameText != null)
            {
                var selectedCharacter = CharacterSelectionManager.SelectedCharacter;
                _characterNameText.text = selectedCharacter != null ? selectedCharacter.Name : "No Character";
            }
        }

        public void BackToCharacterSelection()
        {
            _skateboardPanelVisible = false;

            if (_uiManager != null)
            {
                _uiManager.ShowCharacterPanelOnly();
            }
            else
            {
                Debug.LogError($"{nameof(ShowroomSelectionUIManager)} is not assigned on {nameof(SkateboardSelectionManager)}.", this);
            }
        }

        private void InitializePreview()
        {
            if (SelectedSkateboard.PreviewPrefab == null) return;

            if (_currentPreviewInstance != null)
            {
                Destroy(_currentPreviewInstance);
            }

            _currentPreviewInstance = Instantiate(
                SelectedSkateboard.PreviewPrefab,
                _previewSpawnPoint.position,
                _verticalRotation
            );
            _currentPreviewInstance.name = "Preview Skateboard";
            _currentPreviewInstance.transform.localScale *= 1.5f;

            _deckRigidbody = FindRigidbodyChild(_currentPreviewInstance.transform, "Deck");
            _deckRigidbody.isKinematic = true;

            if (_currentPreviewInstance.TryGetComponent<SkateboardMaterialController>(out var previewSkateboardMaterialControl))
            {
                previewSkateboardMaterialControl.AssignMaterials(SelectedSkateboard);
            }
        }

        public void StartGame()
        {
            _gamePrefManager.SetSelectedSkateboardIndex(_currentIndex);

            SceneManager.LoadScene(_gameSceneName);
        }
    }
}