using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace leoschweiger.Core.Tweening
{
    public class DelayedCall : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float delay;

        [SerializeField]
        private UnityEvent action;

        private Tween tween;

        public void StartDelay()
        {
            tween?.Kill();
            tween = DOVirtual.DelayedCall(delay, () => action.Invoke());
        }

        void OnEnable() => StartDelay();

        void OnDisable() => tween.Kill();
    }
}
