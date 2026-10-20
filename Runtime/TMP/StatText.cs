using TMPro;
using UnityEngine;

namespace leoschweiger.Core.Stats
{
    [RequireComponent(typeof(TMP_Text))]
    public class StatText : MonoBehaviour
    {
        private TMP_Text _text;

        private StatValues _statValues;

        [SerializeField]
        private bool showMax;

        [SerializeField]
        private string prefix,
            suffix;

        void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        public void Initialize(StatValues statValues)
        {
            _statValues = statValues;
            UpdateText();
        }

        public void OnStatChanged(StatChangedEvent e)
        {
            UpdateText();
        }

        public void UpdateText()
        {
            var maxText = "";
            if (showMax)
                maxText = $"/{_statValues.MaxValue}";
            _text.SetText($"{prefix}{_statValues.Value}{maxText}{suffix}");
        }
    }
}
