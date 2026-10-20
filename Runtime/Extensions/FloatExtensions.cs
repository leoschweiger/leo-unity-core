using System;
using UnityEngine;

namespace leoschweiger.Core.Extensions
{
    public static class FloatExtensions
    {
        public static bool IsEqual(
            this float value,
            float other,
            float precision = float.Epsilon
        ) => !float.IsNaN(value) && !float.IsInfinity(value) && Math.Abs(value - other) < precision;

        public static float Map(
            this float value,
            float fromSource,
            float toSource,
            float fromTarget,
            float toTarget
        )
        {
            return (value - fromSource) / (toSource - fromSource) * (toTarget - fromTarget)
                + fromTarget;
        }

        public static float ToPerceptual(this float t) =>
            (Mathf.Log10(Mathf.Lerp(0.01f, 1f, t)) + 2.0f) / 2.0f;
    }
}
