using System;
using UnityEngine;

[Serializable]
public struct StartLightSequenceItem
{
    public int Duration;

    public Material Material;
}

[CreateAssetMenu(fileName = "StartLightSequencePreset", menuName = "Start Light/Sequence Preset")]
public class StartLightSequencePresetSO : ScriptableObject
{
    [SerializeField] private bool _loopSequence = true;
    [SerializeField] private StartLightSequenceItem[] _sequence = Array.Empty<StartLightSequenceItem>();

    public bool LoopSequence => _loopSequence;
    public StartLightSequenceItem[] Sequence => _sequence;

    public void OnValidate()
    {
        if (_sequence == null || _sequence.Length == 0)
        {
            Debug.LogWarning($"[{nameof(StartLightSequencePresetSO)}] sequence is empty on {name}.", this);
            return;
        }

        for (int i = 0; i < _sequence.Length; i++)
        {
            if (_sequence[i].Material == null)
            {
                Debug.LogWarning($"[{nameof(StartLightSequencePresetSO)}] sequence item {i} has no material assigned on {name}.", this);
            }

            if (_sequence[i].Duration <= 0)
            {
                Debug.LogWarning($"[{nameof(StartLightSequencePresetSO)}] sequence item {i} duration should be greater than 0 on {name}.", this);
            }
        }
    }
}
