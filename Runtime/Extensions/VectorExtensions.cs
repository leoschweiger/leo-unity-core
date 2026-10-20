using UnityEngine;

namespace leoschweiger.Core.Extensions
{
    public static partial class VectorExtensions
    {
        public static Vector3 Clamp(this Vector3 value, Vector3 min, Vector3 max)
        {
            return new Vector3(
                Mathf.Clamp(value.x, min.x, max.x),
                Mathf.Clamp(value.y, min.y, max.y),
                Mathf.Clamp(value.z, min.z, max.z)
            );
        }

        public static float SqrDistanceFrom(this Vector3 a, Vector3 b)
        {
            var delta = a - b;
            return delta.sqrMagnitude;
        }
    }
}
