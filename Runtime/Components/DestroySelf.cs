using UnityEngine;
using UnityEngine.Assertions;

namespace leoschweiger.Core.Components
{
    public class DestroySelf : MonoBehaviour
    {
        [SerializeField]
        private float delay = 0f;

        [SerializeField]
        private bool destroyOnEnable;

        void Awake()
        {
            Assert.IsTrue(delay >= 0f);
        }

        void OnEnable()
        {
            if (destroyOnEnable)
                Destroy();
        }

        public void Destroy() => Destroy(gameObject, delay);
    }
}
