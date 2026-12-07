using UnityEngine;

public class AngleAttribute : PropertyAttribute
{
    public float Min { get; }
    public float Max { get; }
    public float Snap { get; } = 1f;

    public AngleAttribute(float min, float max, float snap = 1f)
    {
        Min = min;
        Max = max;
        Snap = snap;
    }
}