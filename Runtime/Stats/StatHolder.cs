using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace leoschweiger.Core.Stats
{
    public class StatHolder : MonoBehaviour
    {
        [SerializeField]
        private Dictionary<StatDefinition, StatValues> _stats = new();

        public UnityEvent<StatChangedEvent> OnStatChanged;

        public void ModifyStat(StatDefinition statDefinition, float value) =>
            SetStat(statDefinition, _stats[statDefinition].Value + value);

        public void SetStat(StatDefinition statDefinition, float value)
        {
            float oldValue = _stats[statDefinition].Value;

            var stat = _stats[statDefinition];
            stat.Value = Mathf.Clamp(value, stat.MinValue, stat.MaxValue);

            OnStatChanged.Invoke(
                new StatChangedEvent(statDefinition, oldValue, _stats[statDefinition].Value)
            );
        }

        public StatValues GetStat(StatDefinition statDefinition) => _stats[statDefinition];
    }

    public struct StatChangedEvent
    {
        public readonly StatDefinition StatDefinition;
        public readonly float OldValue;
        public readonly float NewValue;

        public StatChangedEvent(StatDefinition statDefinition, float oldValue, float newValue)
        {
            StatDefinition = statDefinition;
            OldValue = oldValue;
            NewValue = newValue;
        }
    }
}
