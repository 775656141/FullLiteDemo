using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FullLite
{
    public static class CdnPublishMenu
    {
        [MenuItem("FullLite/Build AssetBundles", false, 10)]
        public static void BuildAssetBundles()
        {
            if (!AssetBundleBuilder.BuildActiveTarget(out _))
            {
                return;
            }

            Debug.Log("[FullLite] 仅完成打包。正式验证请用 FullLite/Publish To Local CDN，否则 resVersion 不会提升。");
        }

        [MenuItem("FullLite/Publish To Local CDN", false, 11)]
        public static void PublishToLocalCdn()
        {
            if (!AssetBundleBuilder.BuildActiveTarget(out var t_manifest))
            {
                return;
            }

            var t_cdnRoot = CdnConfig.GetLocalCdnRoot();
            Directory.CreateDirectory(t_cdnRoot);
            Directory.CreateDirectory(Path.Combine(t_cdnRoot, "hotfix"));

            var t_versionPath = Path.Combine(t_cdnRoot, CdnConfig.VersionPath);
            var t_existed = File.Exists(t_versionPath);
            var t_version = ReadOrCreateVersion(t_versionPath);
            t_version.ResVersion = t_existed ? IncreaseVersion(t_version.ResVersion) : "1";
            t_manifest.ResVersion = t_version.ResVersion;
            t_manifest.AppMinVersion = t_version.AppMinVersion;

            var t_platform = PlatformName.Current;
            var t_manifestRelative = $"ab/{t_platform}/manifest.json";
            File.WriteAllText(
                Path.Combine(t_cdnRoot, t_manifestRelative.Replace('/', Path.DirectorySeparatorChar)),
                JsonUtility.ToJson(t_manifest, true));

            t_version.Platforms = UpsertPlatform(t_version.Platforms, t_platform, t_manifestRelative);
            if (t_version.HotfixFiles == null)
            {
                t_version.HotfixFiles = new HotfixFileInfo[0];
            }

            File.WriteAllText(t_versionPath, JsonUtility.ToJson(t_version, true));
            AssetDatabase.Refresh();

            var t_url = CdnConfig.BuildUrl(CdnConfig.VersionPath);
            Debug.Log($"[FullLite] 已发布 resVersion={t_version.ResVersion}\nCDN: {t_cdnRoot}\n本地 HTTP 示例: {t_url}");
            EditorUtility.DisplayDialog(
                "FullLite 发布完成",
                $"resVersion = {t_version.ResVersion}\n输出目录:\n{t_cdnRoot}\n\n可用静态服务把 CDN 挂到:\n{CdnConfig.Host}",
                "确定");
        }

        [MenuItem("FullLite/Open Local CDN Folder", false, 12)]
        public static void OpenLocalCdnFolder()
        {
            var t_root = CdnConfig.GetLocalCdnRoot();
            Directory.CreateDirectory(t_root);
            EditorUtility.RevealInFinder(t_root);
        }

        [MenuItem("FullLite/Loader/Use Editor Loader", false, 20)]
        public static void ToggleEditorLoader()
        {
            CdnConfig.UseEditorLoader = !CdnConfig.UseEditorLoader;
        }

        [MenuItem("FullLite/Loader/Use Editor Loader", true)]
        public static bool ToggleEditorLoaderValidate()
        {
            Menu.SetChecked("FullLite/Loader/Use Editor Loader", CdnConfig.UseEditorLoader);
            return true;
        }

        [MenuItem("FullLite/Loader/Use Remote HTTP", false, 21)]
        public static void ToggleRemoteHttp()
        {
            CdnConfig.UseRemoteHttp = !CdnConfig.UseRemoteHttp;
        }

        [MenuItem("FullLite/Loader/Use Remote HTTP", true)]
        public static bool ToggleRemoteHttpValidate()
        {
            Menu.SetChecked("FullLite/Loader/Use Remote HTTP", CdnConfig.UseRemoteHttp);
            return true;
        }

        [MenuItem("FullLite/Loader/Unload All Bundles", false, 22)]
        public static void UnloadAllBundles()
        {
            AssetLoadService.Shutdown();
            Debug.Log("[FullLite] 已卸载全部 AB，可以删除或覆盖 CDN/ab 目录了。");
        }

        private static VersionInfo ReadOrCreateVersion(string path)
        {
            if (!File.Exists(path))
            {
                return new VersionInfo();
            }

            var t_json = File.ReadAllText(path);
            var t_version = JsonUtility.FromJson<VersionInfo>(t_json);
            return t_version ?? new VersionInfo();
        }

        private static string IncreaseVersion(string current)
        {
            if (int.TryParse(current, out var t_value))
            {
                return (t_value + 1).ToString();
            }

            return "1";
        }

        private static PlatformManifestRef[] UpsertPlatform(PlatformManifestRef[] platforms, string name, string manifest)
        {
            var t_list = new List<PlatformManifestRef>();
            if (platforms != null)
            {
                t_list.AddRange(platforms);
            }

            var t_found = false;
            for (int i = 0; i < t_list.Count; i++)
            {
                if (t_list[i]?.Name != name)
                {
                    continue;
                }

                t_list[i].Manifest = manifest;
                t_found = true;
                break;
            }

            if (!t_found)
            {
                t_list.Add(new PlatformManifestRef
                {
                    Name = name,
                    Manifest = manifest
                });
            }

            return t_list.ToArray();
        }
    }
}
