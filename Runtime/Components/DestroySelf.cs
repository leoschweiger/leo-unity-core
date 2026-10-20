using UnityEngine;

namespace leoschweiger.Core.Components
{
    public class DestroySelf : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float delay = 0f;

        [SerializeField]
        private bool destroyOnEnable;

        void OnEnable()
        {
            if (destroyOnEnable)
                Destroy();
        }

        public void Destroy() => Destroy(gameObject, delay);
    }
}
