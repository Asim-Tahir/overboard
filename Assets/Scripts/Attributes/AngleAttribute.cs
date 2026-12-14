using UnityEngine;

namespace Overboard.Attributes
{
    public class AngleAttribute : PropertyAttribute
    {
        public float Min { get; }
        public float Max { get; }
        public float Snap { get; } = 1f;
        public float Start { get; } = 0f;

        public AngleAttribute(float min, float max, float start = 0f, float snap = 1f)
        {
            Min = min;
            Max = max;
            Start = start;
            Snap = snap;
        }
    }
}