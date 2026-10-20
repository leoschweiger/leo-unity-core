using DG.Tweening;
using UnityEngine;

namespace leoschweiger.Core.Tweening
{
    public class TweenScaleInOut : MonoBehaviour
    {
        [SerializeField]
        private bool animateOnEnable;

        [SerializeField, Min(0f)]
        private float delay = 0,
            scale = 1.05f,
            duration = 0.08f,
            scaleDownScale = 0.9f;

        private CanvasGroup _canvasGroup;

        void Awake()
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (animateOnEnable)
                AnimateIn();
        }

        public void AnimateIn()
        {
            _canvasGroup.alpha = 0;
            _canvasGroup.DOKill();
            _canvasGroup.DOFade(1f, 0f).SetDelay(delay).SetUpdate(true).SetLink(gameObject);
            transform
                .DOScale(Vector3.one * scale, 0f)
                .SetUpdate(true)
                .SetDelay(delay)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    transform.DOScale(Vector3.one, duration).SetEase(Ease.OutSine).SetUpdate(true);
                });
        }

        public void AnimateOut(AnimationCompleteBehaviour completeBehaviour)
        {
            _canvasGroup.DOKill();
            transform.DOKill();

            _canvasGroup.DOFade(0f, 0f).SetDelay(duration).SetUpdate(true).SetLink(gameObject);

            transform
                .DOScale(Vector3.one * scaleDownScale, duration)
                .SetEase(Ease.InCirc)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() => Complete(completeBehaviour));
        }

        public void FadeOut(AnimationCompleteBehaviour completeBehaviour)
        {
            _canvasGroup.DOKill();
            transform.DOKill();

            _canvasGroup
                .DOFade(0, duration)
                .SetEase(Ease.InSine)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() => Complete(completeBehaviour));
        }

        private void Complete(AnimationCompleteBehaviour completeBehaviour)
        {
            switch (completeBehaviour)
            {
                case AnimationCompleteBehaviour.None:
                    break;
                case AnimationCompleteBehaviour.Disable:
                    gameObject.SetActive(false);
                    break;
                case AnimationCompleteBehaviour.Destroy:
                    Destroy(gameObject);
                    break;
            }
        }

        void OnDisable()
        {
            _canvasGroup.DOKill();
            transform.DOKill();
        }

        public enum AnimationCompleteBehaviour
        {
            None,
            Disable,
            Destroy,
        }
    }
}
