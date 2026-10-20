using System;

namespace leoschweiger.Core.Stats
{
    [Serializable]
    public class StatValues
    {
        public float Value = 0f;
        public float MinValue = 0f;
        public float MaxValue = float.MaxValue;
    }
}
