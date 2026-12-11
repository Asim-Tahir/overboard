using System;
using UnityEngine;

[Serializable]
public struct StartLightSequenceItem
{
    public int Duration;

    public Material Material;
}

[CreateAssetMenu(fileName = "StartLightSequencePreset", menuName = "Start Light/Sequence Preset")]
public class StartLightSequencePreset : ScriptableObject
{
    [SerializeField] private bool _loopSequence = true;
    [SerializeField] private StartLightSequenceItem[] _sequence = Array.Empty<StartLightSequenceItem>();

    public bool LoopSequence => _loopSequence;
    public StartLightSequenceItem[] Sequence => _sequence;

    public void OnValidate()
    {
        if (_sequence == null || _sequence.Length == 0)
        {
            Debug.LogWarning($"[{nameof(StartLightSequencePreset)}] sequence is empty on {name}.", this);
            return;
        }

        for (int i = 0; i < _sequence.Length; i++)
        {
            if (_sequence[i].Material == null)
            {
                Debug.LogWarning($"[{nameof(StartLightSequencePreset)}] sequence item {i} has no material assigned on {name}.", this);
            }

            if (_sequence[i].Duration <= 0)
            {
                Debug.LogWarning($"[{nameof(StartLightSequencePreset)}] sequence item {i} duration should be greater than 0 on {name}.", this);
            }
        }
    }
}
