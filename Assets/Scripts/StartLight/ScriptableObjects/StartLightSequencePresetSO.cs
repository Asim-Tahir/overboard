using System;
using UnityEngine;

namespace Overboard.Startlight
{
    [Serializable]
    public struct StartlightSequenceItem
    {
        public int Duration;

        [ColorUsage(false)]
        public Color Color;
    }

    [CreateAssetMenu(fileName = "StartlightSequencePreset", menuName = "Startlight/Sequence Preset")]
    public class StartlightSequencePresetSO : ScriptableObject
    {
        [SerializeField] private bool _loopSequence = true;
        [SerializeField] private StartlightSequenceItem[] _sequence = Array.Empty<StartlightSequenceItem>();

        public bool LoopSequence => _loopSequence;
        public StartlightSequenceItem[] Sequence => _sequence;

        public void OnValidate()
        {
            if (_sequence == null || _sequence.Length == 0)
            {
                Debug.LogWarning($"[{nameof(StartlightSequencePresetSO)}] sequence is empty on {name}.", this);
                return;
            }

            for (int i = 0; i < _sequence.Length; i++)
            {
                if (_sequence[i].Color == null)
                {
                    Debug.LogWarning($"[{nameof(StartlightSequencePresetSO)}] sequence item {i} has no color assigned on {name}.", this);
                }

                if (_sequence[i].Duration <= 0)
                {
                    Debug.LogWarning($"[{nameof(StartlightSequencePresetSO)}] sequence item {i} duration should be greater than 0 on {name}.", this);
                }
            }
        }
    }
}