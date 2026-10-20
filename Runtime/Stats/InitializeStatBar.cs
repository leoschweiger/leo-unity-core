using System.Collections;
using UnityEngine;

namespace leoschweiger.Core.Stats
{
    [RequireComponent(typeof(StatHolder))]
    public class InitializeStatBar : MonoBehaviour
    {
        [SerializeField]
        private StatDefinition statDefinition;

        [SerializeField]
        private StatBar statsBar;

        private StatHolder _statHolder;

        void OnEnable() => StartCoroutine(OnEnableCoroutine());

        public IEnumerator OnEnableCoroutine()
        {
            _statHolder = GetComponent<StatHolder>();
            _statHolder.OnStatChanged.AddListener(OnStatChanged);
            yield return null;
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
