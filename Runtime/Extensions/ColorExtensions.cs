using UnityEngine;

namespace leoschweiger.Core.Extensions
{
    public static class ColorExtensions
    {
        public static Color WithAlpha(this Color c, float a) => new Color(c.r, c.g, c.b, a);
    }
}
