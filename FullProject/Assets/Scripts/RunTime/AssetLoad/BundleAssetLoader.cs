using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FullLite
{
    public class BundleAssetLoader : IAssetLoader
    {
        public string ResVersion { get; private set; } = "0";

        private string RootPath;
        private BundleManifest Manifest;
        private readonly Dictionary<string, AssetBundle> LoadedBundles = new Dictionary<string, AssetBundle>();

        public void SetRoot(string rootPath)
        {
            RootPath = rootPath;
        }

        public void SetManifest(BundleManifest manifest)
        {
            Manifest = manifest;
            ResVersion = manifest?.ResVersion ?? "0";
        }

        public IEnumerator Initialize()
        {
            if (Manifest == null)
            {
                var t_manifestPath = Path.Combine(RootPath ?? string.Empty, "manifest.json");
                if (!File.Exists(t_manifestPath))
                {
                    Debug.LogError($"[FullLite] 未找到清单: {t_manifestPath}");
                    yield break;
                }

                Manifest = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(t_manifestPath));
                ResVersion = Manifest?.ResVersion ?? "0";
            }

            yield break;
        }

        public T Load<T>(string location) where T : Object
        {
            var t_entry = AssetLocationMap.Get(location);
            if (t_entry == null)
            {
                Debug.LogError($"[FullLite] 未配置地址: {location}");
                return null;
            }

            if (!EnsureBundle(t_entry.BundleName))
            {
                return null;
            }

            if (!LoadedBundles.TryGetValue(t_entry.BundleName, out var t_bundle) || t_bundle == null)
            {
                Debug.LogError($"[FullLite] AB 未加载: {t_entry.BundleName}");
                return null;
            }

            var t_asset = t_bundle.LoadAsset<T>(t_entry.AssetName);
            if (t_asset == null)
            {
                Debug.LogError($"[FullLite] 资源不在包内: {location} ({t_entry.AssetName})");
            }

            return t_asset;
        }

        public void Unload(string location)
        {
            var t_entry = AssetLocationMap.Get(location);
            if (t_entry == null)
            {
                return;
            }

            if (t_entry.BundleName == AssetLocationMap.BundleShared)
            {
                return;
            }

            UnloadBundle(t_entry.BundleName);
        }

        public void UnloadAll()
        {
            var t_names = new List<string>(LoadedBundles.Keys);
            for (int i = 0; i < t_names.Count; i++)
            {
                UnloadBundle(t_names[i]);
            }
        }

        private bool EnsureBundle(string bundleName)
        {
            if (string.IsNullOrEmpty(bundleName))
            {
                return false;
            }

            if (LoadedBundles.ContainsKey(bundleName) && LoadedBundles[bundleName] != null)
            {
                return true;
            }

            var t_deps = GetDeps(bundleName);
            for (int i = 0; i < t_deps.Length; i++)
            {
                if (!EnsureBundle(t_deps[i]))
                {
                    return false;
                }
            }

            var t_fileName = FindBundleFileName(bundleName);
            var t_path = Path.Combine(RootPath ?? string.Empty, t_fileName);
            if (!File.Exists(t_path))
            {
                Debug.LogError($"[FullLite] 找不到 AB: {t_path}");
                return false;
            }

            var t_bundle = AssetBundle.LoadFromFile(t_path);
            if (t_bundle == null)
            {
                Debug.LogError($"[FullLite] LoadFromFile 失败: {t_path}");
                return false;
            }

            LoadedBundles[bundleName] = t_bundle;
            return true;
        }

        private void UnloadBundle(string bundleName)
        {
            if (!LoadedBundles.TryGetValue(bundleName, out var t_bundle))
            {
                return;
            }

            t_bundle?.Unload(true);
            LoadedBundles.Remove(bundleName);
        }

        private string[] GetDeps(string bundleName)
        {
            var t_bundles = Manifest?.Bundles;
            if (t_bundles != null)
            {
                for (int i = 0; i < t_bundles.Length; i++)
                {
                    if (t_bundles[i]?.Name == bundleName)
                    {
                        return t_bundles[i].Deps ?? new string[0];
                    }
                }
            }

            return AssetLocationMap.GetBundleDeps(bundleName);
        }

        private string FindBundleFileName(string bundleName)
        {
            var t_bundles = Manifest?.Bundles;
            if (t_bundles != null)
            {
                for (int i = 0; i < t_bundles.Length; i++)
                {
                    if (t_bundles[i]?.Name == bundleName && !string.IsNullOrEmpty(t_bundles[i].File))
                    {
                        return t_bundles[i].File;
                    }
                }
            }

            return AssetLocationMap.GetBundleFileName(bundleName);
        }
    }
}
