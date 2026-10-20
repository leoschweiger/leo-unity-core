#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace leoschweiger.Core.Editor
{
    public class AssetReserializer : MonoBehaviour
    {
        // Unity only updates asset serialization if a file is set to dirty
        // This can be manually triggered to force reserialization
        [MenuItem("Assets/Force Reserialize Assets")]
        private static void ForceReserialize() => AssetDatabase.ForceReserializeAssets();
    }
}

#endif
