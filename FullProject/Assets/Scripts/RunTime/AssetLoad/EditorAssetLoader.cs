using System.Collections;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FullLite
{
    public class EditorAssetLoader : IAssetLoader
    {
        public string ResVersion { get; private set; } = "editor";

        public IEnumerator Initialize()
        {
            ResVersion = "editor";
            yield break;
        }

        public T Load<T>(string location) where T : Object
        {
#if UNITY_EDITOR
            var t_entry = AssetLocationMap.Get(location);
            if (t_entry == null)
            {
                Debug.LogError($"[FullLite] 未配置地址: {location}");
                return null;
            }

            var t_asset = AssetDatabase.LoadAssetAtPath<T>(t_entry.AssetPath);
            if (t_asset == null)
            {
                Debug.LogError($"[FullLite] 编辑器加载失败: {location} -> {t_entry.AssetPath}");
            }

            return t_asset;
#else
            Debug.LogError("[FullLite] EditorAssetLoader 只能在编辑器使用");
            return null;
#endif
        }

        public void Unload(string location)
        {
        }
    }
}
