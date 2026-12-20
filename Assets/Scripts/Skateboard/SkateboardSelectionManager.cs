using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Scripting.LifecycleManagement;

using Overboard.SceneManagement;
using Overboard.Showroom.Spotlight;
using Overboard.UI.Selection;

namespace Overboard.Skateboard
{
    [NoAutoStaticsCleanup]
    public class SkateboardSelectionManager : MonoBehaviour
    {
        [SerializeField] private List<SkateboardSO> _skateboards;
        [SerializeField] private List<LightingTrussDriver> _lightingTrussDrivers;
        [SerializeField] private Transform _previewSpawnPoint;
        [SerializeField] private float _rotationSpeed = 25f;
        [SerializeField] private float _rotationResetSmoothing = 2f;

        private Quaternion _verticalRotation;

        [Header("UI")]
        [SerializeField] private SelectionUIController _uiManager;

        [SerializeField, Scene, Label("Next Scene")] private string _nextSceneName = "GameScene";
        [SerializeField] private InputActionReference _navigateAction;
        [SerializeField] private InputActionReference _submitAction;

        private int _currentIndex = 0;

        private GameObject _currentPreviewInstance;

        private GamePrefManager _gamePrefManager = GamePrefManager.GetInstance();

        private bool _skateboardPanelVisible = false;

        public static SkateboardSO SelectedSkateboard { get; private set; }

        public event Action OnDisplayChanged;

        private void Awake()
        {
            _gamePrefManager.Load();
        }

        private void OnEnable()
        {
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
            if (_currentPreviewInstance == null) return;

            var previewTransform = _currentPreviewInstance.transform;

            if (!_skateboardPanelVisible)
            {
                previewTransform.rotation = Quaternion.Slerp(
                    previewTransform.rotation,
                    _verticalRotation,
                    _rotationResetSmoothing * Time.fixedDeltaTime
                );
                return;
            }

            previewTransform.Rotate(Vector3.up, _rotationSpeed * Time.fixedDeltaTime, Space.World);
        }

        private void OnNavigatePerformed(InputAction.CallbackContext context)
        {
            if (!_skateboardPanelVisible || (_uiManager != null && _uiManager.IsPlayerNameFocused))
            {
                return;
            }

            Vector2 input = context.ReadValue<Vector2>();

            if (input.x > 0.5f) NextSkateboard();
            else if (input.x < -0.5f) PrevSkateboard();
        }

        private void OnSubmitPerformed(InputAction.CallbackContext context)
        {
            if (!_skateboardPanelVisible)
            {
                return;
            }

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
            OnDisplayChanged?.Invoke();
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
                Debug.LogError($"{nameof(SelectionUIController)} is not assigned on {nameof(SkateboardSelectionManager)}.", this);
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

            if (_currentPreviewInstance.TryGetComponent<SkateboardMaterialController>(out var previewSkateboardMaterialControl))
            {
                previewSkateboardMaterialControl.AssignMaterials(SelectedSkateboard);
            }
        }

        public void StartGame()
        {
            _gamePrefManager.SetSelectedSkateboardIndex(_currentIndex);
            SceneLoader.LoadScene(_nextSceneName);
        }
    }
}