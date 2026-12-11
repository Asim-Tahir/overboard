using NaughtyAttributes;
using UnityEngine;

public class StartLightManager : MonoBehaviour
{
    public static StartLightManager Instance { get; private set; }

    [SerializeField] private Renderer[] _lightRenderers = new Renderer[3];

    [Header("Durations")]
    [SerializeField] private int _neutralDuration = 7;
    [SerializeField] private int _redDuration = 5;
    [SerializeField] private int _yellowDuration = 4;
    [SerializeField] private int _greenDuration = 7;

    [Header("Materials")]
    [SerializeField, Required()] private Material _neutralMaterial;
    [SerializeField, Required()] private Material _redMaterial;
    [SerializeField, Required()] private Material _yellowMaterial;
    [SerializeField, Required()] private Material _greenMaterial;
    private Material _currentColorMaterial;

    private readonly StartLightStateMachine _stateMachine = new();
    private float _timer;
    private bool _isRunning;

    private void OnValidate()
    {
        if (_redMaterial == null)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] red material is missing on {gameObject.name}.", this);
        }

        if (_yellowMaterial == null)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] yellow material is missing on {gameObject.name}.", this);
        }

        if (_greenMaterial == null)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] green material is missing on {gameObject.name}.", this);
        }

        if (_lightRenderers == null || _lightRenderers.Length == 0)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] light renderers is empty on {gameObject.name}.", this);
        }

        if (_redDuration <= 0f)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] red duration should be greater than 0 on {gameObject.name}.", this);
        }

        if (_yellowDuration <= 0f)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] yellow duration should be greater than 0 on {gameObject.name}.", this);
        }

        if (_greenDuration <= 0f)
        {
            Debug.LogWarning($"[{nameof(StartLightManager)}] green duration should be greater than 0 on {gameObject.name}.", this);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (_stateMachine != null)
        {
            _stateMachine.OnColorChanged += OnColorChanged;
        }
    }

    void OnDestroy()
    {
        if (_stateMachine != null)
        {
            _stateMachine.OnColorChanged -= OnColorChanged;
        }
    }

    private void Start()
    {
        _neutralDuration = Random.Range(5, 7);
        _redDuration = Random.Range(4, 6);
        _yellowDuration = Random.Range(3, 5);
        _greenDuration = Random.Range(7, 10);

        StartSequence();
    }

    private void FixedUpdate()
    {
        if (!_isRunning) return;

        _timer -= Time.fixedDeltaTime;

        if (_timer <= 0f)
        {
            AdvanceColor();
        }
    }

    private void OnColorChanged(StartLightColor color)
    {
        switch (color)
        {
            case StartLightColor.Red:
                _timer = _redDuration;
                _currentColorMaterial = _redMaterial;
                break;

            case StartLightColor.Yellow:
                _timer = _yellowDuration;
                _currentColorMaterial = _yellowMaterial;
                break;

            case StartLightColor.Green:
                _timer = _greenDuration;
                _currentColorMaterial = _greenMaterial;
                break;

            case StartLightColor.Neutral:
                _timer = _neutralDuration;
                _currentColorMaterial = _neutralMaterial;
                break;
        }

        ApplyMaterial();
    }

    public void StartSequence()
    {
        _isRunning = true;
        _stateMachine.SetColor(StartLightColor.Neutral);

        ApplyMaterial();
    }

    public void StopSequence()
    {
        _isRunning = false;
    }

    private void AdvanceColor()
    {
        switch (_stateMachine.Color)
        {
            case StartLightColor.Neutral:
                _stateMachine.SetColor(StartLightColor.Red);
                break;

            case StartLightColor.Red:
                _stateMachine.SetColor(StartLightColor.Yellow);
                break;

            case StartLightColor.Yellow:
                _stateMachine.SetColor(StartLightColor.Green);
                break;

            case StartLightColor.Green:
                _stateMachine.SetColor(StartLightColor.Neutral);

                StopSequence();
                break;
        }
    }

    private void ApplyMaterial()
    {
        if (_currentColorMaterial == null)
        {
            return;
        }

        foreach (Renderer lightRenderer in _lightRenderers)
        {
            if (lightRenderer != null)
            {
                lightRenderer.material = _currentColorMaterial;
            }
        }
    }
}
