using UnityEngine;

namespace leoschweiger.Core.Stats
{
    [RequireComponent(typeof(StatHolder))]
    public class InitializeStatBar : MonoBehaviour
    {
        [SerializeField]
        private StatDefinition statDefinition;

        [SerializeField]
        private StatsBar statsBar;

        private StatHolder _statHolder;

        void OnEnable()
        {
            _statHolder = GetComponent<StatHolder>();
            _statHolder.OnStatChanged.AddListener(OnStatChanged);
            statsBar.Initialize(_statHolder.GetStat(statDefinition));
        }

        void OnDisable()
        {
            _statHolder.OnStatChanged.RemoveListener(OnStatChanged);
        }

        private void OnStatChanged(StatChangedEvent e)
        {
            if (e.StatDefinition == statDefinition)
                statsBar.OnStatChanged(e);
        }
    }
}
