using UnityEngine;

namespace Overboard.Attributes
{
    public sealed class KelvinRangeAttribute : PropertyAttribute
    {
        public readonly float Min;
        public readonly float Max;
        public readonly float Snap;

        public KelvinRangeAttribute(
            float min = 1500f,
            float max = 20000f,
            float snap = 1f
        )
        {
            Min = min;
            Max = max;
            Snap = snap;
        }
    }
}