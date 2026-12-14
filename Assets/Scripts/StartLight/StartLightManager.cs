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

        [Tooltip("When true the sequence starts automatically in Start(). Race scenes driven by RaceManager should turn this off and start the sequence explicitly.")]
        [SerializeField] private bool _autoStartSequence = true;

        [Header("Sequence")]
        [SerializeField, Required()] private StartlightSequencePresetSO _sequencePreset;

        private Material _material;
        private int _sequenceIndex;
        private float _time;
        private bool _isRunning;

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

            if (sequenceItem.Material == null)
            {
                Debug.LogWarning($"[{nameof(StartlightManager)}] sequence item {_sequenceIndex} has no material on {gameObject.name}.", this);
                _time = sequenceItem.Duration;
                return;
            }

            _time = sequenceItem.Duration;
            _material = sequenceItem.Material;

            OnSequenceItemChanged?.Invoke(sequenceItem);

            ApplyMaterialToAllRenderers();
        }

        private void ApplyMaterialToAllRenderers()
        {
            if (_material == null || _lightRenderers == null || _lightRenderers.Length == 0)
                return;

            foreach (var lightRenderer in _lightRenderers)
            {
                if (lightRenderer != null)
                {
                    lightRenderer.material = _material;
                }
            }
        }
    }
}