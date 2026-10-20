using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace leoschweiger.Core.Stats
{
    public class StatHolder : MonoBehaviour
    {
        [SerializeField]
        private Dictionary<StatDefinition, StatValues> _stats = new();

        public UnityEvent<StatChangedEvent> onStatChanged;

        public void ModifyStat(StatDefinition statDefinition, float value) =>
            SetStat(statDefinition, _stats[statDefinition].Value + value);

        public void SetStat(StatDefinition statDefinition, float value)
        {
            float oldValue = _stats[statDefinition].Value;

            var stat = _stats[statDefinition];
            stat.Value = Mathf.Clamp(value, stat.MinValue, stat.MaxValue);

            onStatChanged.Invoke(
                new StatChangedEvent(statDefinition, oldValue, _stats[statDefinition].Value)
            );
        }

        public float GetStat(StatDefinition statDefinition) => _stats[statDefinition].Value;
    }

    public struct StatChangedEvent
    {
        public readonly StatDefinition statDefinition;
        public readonly float oldValue;
        public readonly float newValue;

        public StatChangedEvent(StatDefinition statDefinition, float oldValue, float newValue)
        {
            this.statDefinition = statDefinition;
            this.oldValue = oldValue;
            this.newValue = newValue;
        }
    }
}
