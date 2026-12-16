using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using Overboard.Showroom;

public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CharacterSO> _characters;
    [SerializeField] private Transform _previewSpawnPoint;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _nameText;

    [SerializeField] private Slider _speedSlider;
    [SerializeField] private Slider _handlingSlider;

    [SerializeField] private Button _prevButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _confirmButton;

    [SerializeField] private ShowroomSelectionUIManager _uiManager;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference _navigateAction;
    [SerializeField] private InputActionReference _submitAction;

    [Header("Rotation")]
    [SerializeField] private float _rotationSpeed = 25f;
    [SerializeField] private float _rotationResetSmoothing = 2f;
    private Quaternion _verticalRotation;

    private int _currentIndex = 0;

    private GameObject _currentPreviewInstance;

    private GamePrefManager _gamePrefManager = GamePrefManager.GetInstance();

    private bool _characterPanelVisible = true;

    public static CharacterSO SelectedCharacter { get; private set; }

    private void Awake()
    {
        _gamePrefManager.Load();
    }

    private void OnEnable()
    {
        if (_prevButton != null)
        {
            _prevButton.onClick.AddListener(PrevCharacter);
        }

        if (_nextButton != null)
        {
            _nextButton.onClick.AddListener(NextCharacter);
        }

        if (_confirmButton != null)
        {
            _confirmButton.onClick.AddListener(ConfirmCharacter);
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
            _uiManager.OnCharacterPanelChanged += OnCharacterPanelChanged;
        }
    }

    private void OnDisable()
    {
        if (_prevButton != null)
        {
            _prevButton.onClick.RemoveListener(PrevCharacter);
        }

        if (_nextButton != null)
        {
            _nextButton.onClick.RemoveListener(NextCharacter);
        }

        if (_confirmButton != null)
        {
            _confirmButton.onClick.RemoveListener(ConfirmCharacter);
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
            _uiManager.OnCharacterPanelChanged -= OnCharacterPanelChanged;
        }
    }

    private void Start()
    {
        if (_characters == null || _characters.Count == 0)
        {
            Debug.LogError("Character list is empty.");
            return;
        }

        _currentIndex = _gamePrefManager.SelectedCharacterIndex;

        if (_currentIndex >= _characters.Count)
        {
            _currentIndex = 0;
        }

        _verticalRotation = _previewSpawnPoint.rotation;

        UpdateCharacterDisplay();
    }

    private void FixedUpdate()
    {
        RotateCharacter();
    }

    private void RotateCharacter()
    {
        if (_currentPreviewInstance == null) return;

        if (!_characterPanelVisible)
        {
            // Reset character rotation
            _currentPreviewInstance.transform.rotation = Quaternion.Slerp(
                _currentPreviewInstance.transform.rotation,
                _verticalRotation,
                _rotationResetSmoothing * Time.fixedDeltaTime
            );
            return;
        }

        _currentPreviewInstance.transform.Rotate(_rotationSpeed * Time.fixedDeltaTime * Vector3.up);
    }

    private void OnNavigatePerformed(InputAction.CallbackContext context)
    {
        var input = context.ReadValue<Vector2>();

        if (input.x > 0.5f) NextCharacter();
        else if (input.x < -0.5f) PrevCharacter();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context)
    {
        ConfirmCharacter();
    }

    private void OnCharacterPanelChanged(bool isOpen)
    {
        _characterPanelVisible = isOpen;

        if (isOpen)
        {
            UpdateCharacterDisplay();
        }
    }

    public void NextCharacter()
    {
        _currentIndex = (_currentIndex + 1) % _characters.Count;

        UpdateCharacterDisplay();
    }

    public void PrevCharacter()
    {
        _currentIndex--;

        if (_currentIndex < 0)
        {
            _currentIndex = _characters.Count - 1;
        }

        UpdateCharacterDisplay();
    }

    private void UpdateCharacterDisplay()
    {
        var currentCharacter = _characters[_currentIndex];
        SelectedCharacter = currentCharacter;

        _nameText.text = currentCharacter.Name;
        _speedSlider.value = Mathf.Clamp01((currentCharacter.Speed - 10f) / 8f);
        _handlingSlider.value = Mathf.Clamp01((currentCharacter.Handling - 10f) / 15f);

        InitializePreview();
    }

    private void InitializePreview()
    {
        if (SelectedCharacter.PreviewPrefab == null) return;

        if (_currentPreviewInstance != null)
        {
            Destroy(_currentPreviewInstance);
        }

        _currentPreviewInstance = Instantiate(
            SelectedCharacter.PreviewPrefab,
            _previewSpawnPoint.position,
            _verticalRotation
        );
        _currentPreviewInstance.name = "Preview Character";
        _currentPreviewInstance.transform.localScale *= 1.5f;
    }

    public void ConfirmCharacter()
    {
        _gamePrefManager.SetSelectedCharacterIndex(_currentIndex);

        _characterPanelVisible = false;

        if (_uiManager != null)
        {
            _uiManager.ShowSkateboardPanelOnly();
        }
        else
        {
            Debug.LogError($"{nameof(ShowroomSelectionUIManager)} is not assigned on {nameof(CharacterSelectionManager)}.", this);
        }
    }
}
