using UnityEngine;

namespace leoschweiger.Core.Components
{
    public class CaptureCursor : MonoBehaviour
    {
        public bool captureOnEnable;

        void Awake()
        {
            if (captureOnEnable)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
