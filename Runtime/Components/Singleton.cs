using UnityEngine;

namespace leoschweiger.Core.Components
{
    public class Singleton<T> : MonoBehaviour
        where T : Singleton<T>
    {
        public static T I => m_instance;
        private static T m_instance;

        protected virtual void Awake()
        {
            if (m_instance != null)
            {
                Debug.LogError("Already instanced! Disabling this script", gameObject);
                enabled = false;
                return;
            }

            m_instance = (T)this;
        }

        protected virtual void OnDestroy()
        {
            if (m_instance == (T)this)
                m_instance = null;
        }
    }
}
