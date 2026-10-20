using DG.Tweening;
using UnityEngine;

namespace leoschweiger.Core.Tweening
{
    public class TweenRotate : MonoBehaviour
    {
        [SerializeField, Tooltip("Duration for a 360 degree rotation, negative value allowed")]
        private float duration = 1f;

        private Tween rotationTween;

        private void OnEnable()
        {
            rotationTween = transform
                .DORotate(
                    Vector3.forward * Mathf.Sign(duration) * 360f,
                    Mathf.Abs(duration),
                    RotateMode.FastBeyond360
                )
                .SetRelative()
                .SetEase(Ease.Linear)
                .SetLoops(-1);
        }

        private void OnDisable()
        {
            rotationTween?.Kill();
            rotationTween = null;
        }
    }
}
