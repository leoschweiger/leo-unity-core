using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace leoschweiger.Core.Tweening
{
    [RequireComponent(typeof(Graphic))]
    public class TweenFadeIn : MonoBehaviour
    {
        [Min(0f)]
        public float delay = 0f;

        [Min(0f)]
        public float duration = 1f;

        private Graphic graphic;
        private Tween fadeTween;
        private float targetAlpha;

        private void Awake()
        {
            graphic = GetComponent<Graphic>();
            if (graphic != null)
                targetAlpha = graphic.color.a;
        }

        private void OnEnable()
        {
            if (graphic == null)
                return;

            fadeTween?.Kill();
            SetAlpha(0f);

            if (duration <= 0f)
            {
                SetAlpha(targetAlpha);
                return;
            }

            fadeTween = graphic
                .DOFade(targetAlpha, duration)
                .SetDelay(delay)
                .SetEase(Ease.Linear)
                .OnComplete(() => fadeTween = null);
        }

        private void OnDisable()
        {
            fadeTween?.Kill();
            fadeTween = null;
        }

        private void SetAlpha(float alpha)
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }
}
