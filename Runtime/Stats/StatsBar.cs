using UnityEngine;
using UnityEngine.Assertions;

namespace leoschweiger.Core.Stats
{
    public class StatsBar : MonoBehaviour
    {
        [SerializeField]
        private RectTransform fill,
            fillImpact;

        [SerializeField]
        private float fillSpeed,
            fillImpactSpeed;

        private float _fillVelocity,
            _fillImpactVelocity;

        private float _normalizedValue;
        private float _maxValue = 1f;

        public void Initialize(StatValues statValues)
        {
            Assert.IsTrue(
                statValues.MinValue == 0,
                "StatsBar can currently only handle minValue = 0"
            );
            _maxValue = statValues.MaxValue;
            SetValueAbsolute(statValues.Value, true);
        }

        public void OnStatChanged(StatChangedEvent statChangedEvent)
        {
            SetValueAbsolute(statChangedEvent.NewValue);
        }

        public void SetValueAbsolute(float value, bool instant = false)
        {
            SetValueRelative(Mathf.Clamp01(value / _maxValue), instant);
        }

        public void SetValueRelative(float normalizedValue, bool instant = false)
        {
            _normalizedValue = normalizedValue;
            if (instant)
            {
                SetFillWidth(fill, _normalizedValue);
                if (fillImpact)
                    SetFillWidth(fillImpact, _normalizedValue);
            }
        }

        private void Update()
        {
            float fillValue = Mathf.SmoothDamp(
                fill.anchorMax.x,
                _normalizedValue,
                ref _fillVelocity,
                fillSpeed
            );
            SetFillWidth(fill, fillValue);

            if (fillImpact)
            {
                float fillImpactValue = Mathf.SmoothDamp(
                    fillImpact.anchorMax.x,
                    fillValue,
                    ref _fillImpactVelocity,
                    fillImpactSpeed
                );
                SetFillWidth(fillImpact, fillImpactValue);
            }
        }

        private void SetFillWidth(RectTransform rect, float amount)
        {
            rect.anchorMax = new Vector2(amount, 1);
        }
    }
}
