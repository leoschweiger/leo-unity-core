using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace leoschweiger.Core.Components
{
    public class QuitGame : MonoBehaviour
    {
        public void Quit()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#elif UNITY_WEBGL
            // No quit in WebGL
#else
            Application.Quit();
#endif
        }
    }
}
