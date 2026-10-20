using TMPro;
using UnityEngine.EventSystems;

namespace leoschweiger.Core.TMP
{
    public class TmpExtensions
    {
        public static bool IsTypingInInputField()
        {
            var selected = EventSystem.current?.currentSelectedGameObject;
            if (selected == null)
                return false;

            // TMP
            var tmp = selected.GetComponent<TMP_InputField>();
            if (tmp != null)
                return tmp.isFocused;

            return false;
        }
    }
}
