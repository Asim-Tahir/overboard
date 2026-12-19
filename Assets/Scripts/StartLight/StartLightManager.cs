using System;
using NaughtyAttributes;
using UnityEngine;

namespace Overboard.Startlight
{
    public class StartlightManager : MonoBehaviour
    {
        public event Action OnSequenceStarted;
        public event Action<StartlightSequenceItem> OnSequenceItemChanged;
        public event Action OnSequenceStopped;
        public event Action OnSequenceEnded;

        [SerializeField] private Renderer[] _lightRenderers;

        [SerializeField, Min(0f), Tooltip("Multiplier applied to the sequence color for the emissive channel.")]
        private float _emissionIntensity = 32f;

        [Tooltip("When true the sequence starts automatically in Start(). Race scenes driven by RaceManager should turn this off and start the sequence explicitly.")]
        [SerializeField] private bool _autoStartSequence = true;

        [Header("Sequence")]
        [SerializeField, Required()] private StartlightSequencePresetSO _sequencePreset;

        private Material _material;
        private int _sequenceIndex;
        private float _time;
        private bool _isRunning;

        private const string BASE_COLOR_PROPERTY_NAME = "_BaseColor";
        private const string EMISSION_COLOR_PROPERTY_NAME = "_EmissionColor";

        private static readonly int BaseColorId = Shader.PropertyToID(BASE_COLOR_PROPERTY_NAME);
        private static readonly int EmissionColorId = Shader.PropertyToID(EMISSION_COLOR_PROPERTY_NAME);

        private void OnValidate()
        {
            if (_lightRenderers == null || _lightRenderers.Length == 0)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] light renderers is empty on {gameObject.name}.", this);
            }

            if (_sequencePreset == null)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence preset is missing on {gameObject.name}.", this);
                return;
            }
        }

        private void Start()
        {
            if (_autoStartSequence)
                StartSequence();
        }

        private void OnDestroy()
        {
            if (_material != null)
                Destroy(_material);
        }

        private void FixedUpdate()
        {
            if (!_isRunning) return;

            _time -= Time.fixedDeltaTime;

            if (_time <= 0f)
            {
                AdvanceColor();
            }
        }

        public void StartSequence()
        {
            if (_sequencePreset == null)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence preset is missing on {gameObject.name}. Cannot start.", this);
                return;
            }

            if (_sequencePreset.Sequence == null || _sequencePreset.Sequence.Length == 0)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence is empty on {gameObject.name}. Cannot start.", this);
                return;
            }

            ResetSequence();

            OnSequenceStarted?.Invoke();

            _isRunning = true;
        }

        public void StopSequence()
        {
            _isRunning = false;

            OnSequenceStopped?.Invoke();
        }

        public void ResetSequence()
        {
            if (_sequencePreset == null || _sequencePreset.Sequence == null || _sequencePreset.Sequence.Length == 0)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence is empty on {gameObject.name}. Cannot reset.", this);
                return;
            }

            _sequenceIndex = 0;

            ApplyCurrentSequenceItem();
        }

        private void AdvanceColor()
        {
            if (_sequencePreset == null || _sequencePreset.Sequence == null || _sequencePreset.Sequence.Length == 0)
            {
                return;
            }

            _sequenceIndex++;

            if (_sequenceIndex >= _sequencePreset.Sequence.Length)
            {
                OnSequenceEnded?.Invoke();

                if (_sequencePreset.LoopSequence)
                {
                    ResetSequence();
                }
                else
                {
                    _isRunning = false;
                    OnSequenceStopped?.Invoke();
                }

                return;
            }

            ApplyCurrentSequenceItem();
        }

        private void ApplyCurrentSequenceItem()
        {
            var sequence = _sequencePreset.Sequence;

            if (_sequenceIndex < 0 || _sequenceIndex >= sequence.Length)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence index {_sequenceIndex} out of range on {gameObject.name}.", this);
                return;
            }

            var sequenceItem = sequence[_sequenceIndex];

            _time = sequenceItem.Duration;

            OnSequenceItemChanged?.Invoke(sequenceItem);

            ApplyColorToAllRenderers(sequenceItem.Color);
        }

        private void ApplyColorToAllRenderers(Color color)
        {
            if (_lightRenderers == null || _lightRenderers.Length == 0)
                return;

            if (_material == null)
            {
                Material source = null;
                foreach (var lightRenderer in _lightRenderers)
                {
                    if (lightRenderer != null && lightRenderer.sharedMaterial != null)
                    {
                        source = lightRenderer.sharedMaterial;
                        break;
                    }
                }

                if (source == null)
                    return;

                _material = new Material(source);

                foreach (var lightRenderer in _lightRenderers)
                {
                    if (lightRenderer != null)
                        lightRenderer.sharedMaterial = _material;
                }
            }

            _material.SetColor(BaseColorId, color);
            _material.SetColor(
                EmissionColorId,
                new Color(
                    color.r * _emissionIntensity,
                    color.g * _emissionIntensity,
                    color.b * _emissionIntensity,
                    1f
                )
            );
        }
    }
}