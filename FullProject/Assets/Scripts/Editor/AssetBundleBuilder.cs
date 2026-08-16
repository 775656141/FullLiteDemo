using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FullLite
{
    public static class AssetBundleBuilder
    {
        public static bool BuildActiveTarget(out BundleManifest manifest)
        {
            return Build(EditorUserBuildSettings.activeBuildTarget, out manifest);
        }

        public static bool Build(BuildTarget buildTarget, out BundleManifest manifest)
        {
            manifest = null;
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("FullLite 打包", "请先退出 Play Mode 再打包。", "确定");
                return false;
            }

            if (!ValidateAssets())
            {
                return false;
            }

            var t_platform = PlatformName.FromBuildTarget(buildTarget);
            var t_output = Path.Combine(CdnConfig.GetLocalCdnRoot(), "ab", t_platform);
            var t_temp = Path.Combine(t_output, "_build");
            Directory.CreateDirectory(t_temp);

            var t_builds = CollectBuilds();
            if (t_builds.Length == 0)
            {
                Debug.LogError("[FullLite] 没有可打包的资源");
                return false;
            }

            var t_unityManifest = BuildPipeline.BuildAssetBundles(
                t_temp,
                t_builds,
                BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.StrictMode,
                buildTarget);
            if (t_unityManifest == null)
            {
                Debug.LogError("[FullLite] BuildAssetBundles 失败");
                return false;
            }

            Directory.CreateDirectory(t_output);
            var t_entries = new List<BundleEntry>();
            var t_bundleNames = AssetLocationMap.CollectBundleNames();
            for (int i = 0; i < t_bundleNames.Count; i++)
            {
                var t_name = t_bundleNames[i];
                var t_source = Path.Combine(t_temp, t_name);
                if (!File.Exists(t_source))
                {
                    Debug.LogError($"[FullLite] 未生成 AB: {t_name}");
                    return false;
                }

                var t_fileName = AssetLocationMap.GetBundleFileName(t_name);
                var t_dest = Path.Combine(t_output, t_fileName);
                File.Copy(t_source, t_dest, true);
                var t_info = new FileInfo(t_dest);
                t_entries.Add(new BundleEntry
                {
                    Name = t_name,
                    File = t_fileName,
                    Hash = HashUtility.ComputeFileMd5(t_dest),
                    Size = t_info.Length,
                    Deps = AssetLocationMap.GetBundleDeps(t_name)
                });
            }

            if (Directory.Exists(t_temp))
            {
                Directory.Delete(t_temp, true);
            }

            manifest = new BundleManifest
            {
                AppMinVersion = "0.1.0",
                ResVersion = "1",
                Platform = t_platform,
                Bundles = t_entries.ToArray()
            };

            var t_manifestPath = Path.Combine(t_output, "manifest.json");
            File.WriteAllText(t_manifestPath, JsonUtility.ToJson(manifest, true));
            AssetDatabase.Refresh();
            Debug.Log($"[FullLite] AB 已输出到 {t_output}");
            return true;
        }

        private static AssetBundleBuild[] CollectBuilds()
        {
            var t_builds = new List<AssetBundleBuild>();
            var t_bundleNames = AssetLocationMap.CollectBundleNames();
            for (int i = 0; i < t_bundleNames.Count; i++)
            {
                var t_name = t_bundleNames[i];
                var t_paths = AssetLocationMap.CollectAssetPaths(t_name);
                if (t_paths.Count == 0)
                {
                    continue;
                }

                t_builds.Add(new AssetBundleBuild
                {
                    assetBundleName = t_name,
                    assetNames = t_paths.ToArray()
                });
            }

            return t_builds.ToArray();
        }

        private static bool ValidateAssets()
        {
            var t_missing = new List<string>();
            for (int i = 0; i < AssetLocationMap.Entries.Length; i++)
            {
                var t_entry = AssetLocationMap.Entries[i];
                if (t_entry == null || string.IsNullOrEmpty(t_entry.AssetPath))
                {
                    continue;
                }

                if (AssetDatabase.LoadMainAssetAtPath(t_entry.AssetPath) == null)
                {
                    t_missing.Add($"{t_entry.Location} -> {t_entry.AssetPath}");
                }
            }

            if (t_missing.Count == 0)
            {
                return true;
            }

            var t_message = "以下资源还不存在，无法打包：\n" + string.Join("\n", t_missing.ToArray());
            Debug.LogError("[FullLite] " + t_message);
            EditorUtility.DisplayDialog("FullLite 打包", t_message, "确定");
            return false;
        }
    }
}
