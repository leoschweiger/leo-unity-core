using DG.Tweening;
using UnityEngine;

namespace leoschweiger.Core.Tweening
{
    public class TweenRotate : MonoBehaviour
    {
        [SerializeField, Tooltip("Duration for a 360 degree rotation, negative value allowed")]
        private float duration = 1f;

        [SerializeField, Tooltip("Axis to rotate around")]
        private Vector3 rotationAxis = Vector3.forward;

        [SerializeField, Tooltip("Update mode used by DOTween")]
        private UpdateType updateType = UpdateType.Normal;

        private Tween rotationTween;

        private void OnEnable()
        {
            rotationTween = transform
                .DORotate(
                    rotationAxis.normalized * Mathf.Sign(duration) * 360f,
                    Mathf.Abs(duration),
                    RotateMode.FastBeyond360
                )
                .SetRelative()
                .SetEase(Ease.Linear)
                .SetUpdate(updateType)
                .SetLoops(-1);
        }

        private void OnDisable()
        {
            rotationTween?.Kill();
            rotationTween = null;
        }
    }
}
