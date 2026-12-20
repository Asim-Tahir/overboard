using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Scripting.LifecycleManagement;

using Overboard.Validation.Player;
using Overboard.UI.Selection;

[NoAutoStaticsCleanup]
public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CharacterSO> _characters;
    [SerializeField] private Transform _previewSpawnPoint;

    [SerializeField] private SelectionUIController _uiManager;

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

    private string _playerName;
    public string PlayerName => _playerName;
    private bool _playerNameEdited;

    public static CharacterSO SelectedCharacter { get; private set; }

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
            _uiManager.OnCharacterPanelChanged += OnCharacterPanelChanged;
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

        string sanitizedPlayerName = PlayerNameValidator.Sanitize(_gamePrefManager.PlayerName);
        _playerNameEdited = !string.IsNullOrEmpty(sanitizedPlayerName);
        _playerName = _playerNameEdited ? sanitizedPlayerName : _characters[_currentIndex].Name;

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
        if (!_characterPanelVisible || (_uiManager != null && _uiManager.IsPlayerNameFocused))
        {
            return;
        }

        var input = context.ReadValue<Vector2>();

        if (input.x > 0.5f) NextCharacter();
        else if (input.x < -0.5f) PrevCharacter();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context)
    {
        if (!_characterPanelVisible)
        {
            return;
        }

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

        if (!_playerNameEdited)
        {
            _playerName = currentCharacter.Name;
        }

        InitializePreview();
        OnDisplayChanged?.Invoke();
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

    public void SetPlayerName(string playerName)
    {
        _playerNameEdited = true;
        _playerName = PlayerNameValidator.Sanitize(playerName);
    }

    public void ConfirmCharacter()
    {
        _playerName = PlayerNameValidator.Sanitize(_playerName);

        if (string.IsNullOrEmpty(_playerName))
        {
            _playerName = SelectedCharacter != null ? SelectedCharacter.Name : string.Empty;
            _playerNameEdited = false;
        }

        _gamePrefManager.SetSelectedCharacterIndex(_currentIndex);
        _gamePrefManager.SetPlayerName(_playerName);

        OnDisplayChanged?.Invoke();

        _characterPanelVisible = false;

        if (_uiManager != null)
        {
            _uiManager.ShowSkateboardPanelOnly();
        }
        else
        {
            Debug.LogError($"{nameof(SelectionUIController)} is not assigned on {nameof(CharacterSelectionManager)}.", this);
        }
    }
}
