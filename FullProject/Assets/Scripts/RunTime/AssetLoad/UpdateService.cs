using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace FullLite
{
    public class UpdateService : IUpdateService
    {
        public UpdateDecision Decision { get; private set; } = new UpdateDecision();

        private readonly IAssetLoader Loader;
        private readonly VersionService Version = new VersionService();
        private readonly DownloadService Download = new DownloadService();
        private string AppliedRoot;

        public UpdateService(IAssetLoader loader)
        {
            Loader = loader;
        }

        public IEnumerator Check()
        {
            Decision = new UpdateDecision();
            if (Loader is EditorAssetLoader)
            {
                yield break;
            }

            yield return Version.FetchVersion();
            var t_version = Version.RemoteVersion;
            if (t_version == null)
            {
                yield break;
            }

            Decision.NeedForceAppUpdate = IsAppBelowMin(Application.version, t_version.AppMinVersion);
            if (Decision.NeedForceAppUpdate)
            {
                Debug.LogWarning($"[FullLite] 壳版本过低，本地 {Application.version} 要求 {t_version.AppMinVersion}（Demo 仅打日志）");
            }

            var t_localHotfix = PlayerPrefs.GetString("FullLite.HotfixVersion", "0");
            var t_localRes = PlayerPrefs.GetString("FullLite.ResVersion", string.Empty);
            Decision.NeedCodeUpdate = t_version.HotfixVersion != t_localHotfix && t_version.HotfixVersion != "0";
            Decision.NeedAssetUpdate = t_version.ResVersion != t_localRes;

            yield return Version.FetchManifest();
        }

        public IEnumerator UpdateCode()
        {
            yield break;
        }

        public IEnumerator UpdateAssets()
        {
            if (Loader is EditorAssetLoader)
            {
                yield break;
            }

            if (Decision.NeedForceAppUpdate)
            {
                yield break;
            }

            var t_manifest = Version.RemoteManifest;
            if (t_manifest == null)
            {
                yield break;
            }

            if (!CdnConfig.UseRemoteHttp)
            {
                AppliedRoot = CdnConfig.GetLocalPlatformDir();
                yield break;
            }

            var t_resVersion = Version.RemoteVersion?.ResVersion ?? "0";
            AppliedRoot = Path.Combine(Application.persistentDataPath, "ab", t_resVersion);
            Directory.CreateDirectory(AppliedRoot);

            var t_bundles = t_manifest.Bundles;
            if (t_bundles == null)
            {
                yield break;
            }

            var t_platform = PlatformName.Current;
            for (int i = 0; i < t_bundles.Length; i++)
            {
                var t_bundle = t_bundles[i];
                if (t_bundle == null || string.IsNullOrEmpty(t_bundle.File))
                {
                    continue;
                }

                var t_relative = $"ab/{t_platform}/{t_bundle.File}";
                var t_dest = Path.Combine(AppliedRoot, t_bundle.File);
                yield return Download.EnsureFile(t_relative, t_dest, t_bundle.Hash);
            }

            File.WriteAllText(Path.Combine(AppliedRoot, "manifest.json"), JsonUtility.ToJson(t_manifest, true));
        }

        public IEnumerator Apply()
        {
            if (Loader is EditorAssetLoader)
            {
                yield break;
            }

            if (Decision.NeedForceAppUpdate)
            {
                yield break;
            }

            var t_bundleLoader = Loader as BundleAssetLoader;
            if (t_bundleLoader == null)
            {
                yield break;
            }

            if (string.IsNullOrEmpty(AppliedRoot))
            {
                AppliedRoot = CdnConfig.GetLocalPlatformDir();
            }

            t_bundleLoader.SetRoot(AppliedRoot);
            t_bundleLoader.SetManifest(Version.RemoteManifest);

            var t_version = Version.RemoteVersion;
            if (t_version != null)
            {
                PlayerPrefs.SetString("FullLite.ResVersion", t_version.ResVersion ?? string.Empty);
                PlayerPrefs.SetString("FullLite.HotfixVersion", t_version.HotfixVersion ?? "0");
                PlayerPrefs.Save();
            }

            yield break;
        }

        private static bool IsAppBelowMin(string localVersion, string minVersion)
        {
            if (string.IsNullOrEmpty(minVersion) || string.IsNullOrEmpty(localVersion))
            {
                return false;
            }

            var t_local = localVersion.Split('.');
            var t_min = minVersion.Split('.');
            var t_count = Math.Max(t_local.Length, t_min.Length);
            for (int i = 0; i < t_count; i++)
            {
                var t_a = i < t_local.Length && int.TryParse(t_local[i], out var t_localPart) ? t_localPart : 0;
                var t_b = i < t_min.Length && int.TryParse(t_min[i], out var t_minPart) ? t_minPart : 0;
                if (t_a != t_b)
                {
                    return t_a < t_b;
                }
            }

            return false;
        }
    }
}
