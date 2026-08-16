using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace FullLite
{
    public class VersionService
    {
        public VersionInfo RemoteVersion { get; private set; }
        public BundleManifest RemoteManifest { get; private set; }

        public IEnumerator FetchVersion()
        {
            var t_json = string.Empty;
            if (CdnConfig.UseRemoteHttp)
            {
                yield return GetText(CdnConfig.BuildUrl(CdnConfig.VersionPath), t_value => t_json = t_value);
            }
            else
            {
                var t_path = Path.Combine(CdnConfig.GetLocalCdnRoot(), CdnConfig.VersionPath);
                if (!File.Exists(t_path))
                {
                    Debug.LogError($"[FullLite] 未找到 {t_path}，请先执行 FullLite/Publish To Local CDN");
                    yield break;
                }

                t_json = File.ReadAllText(t_path);
            }

            if (string.IsNullOrEmpty(t_json))
            {
                yield break;
            }

            RemoteVersion = JsonUtility.FromJson<VersionInfo>(t_json);
        }

        public IEnumerator FetchManifest()
        {
            var t_relative = FindManifestRelativePath(PlatformName.Current);
            if (string.IsNullOrEmpty(t_relative))
            {
                Debug.LogError($"[FullLite] version.json 中没有平台 {PlatformName.Current}");
                yield break;
            }

            var t_json = string.Empty;
            if (CdnConfig.UseRemoteHttp)
            {
                yield return GetText(CdnConfig.BuildUrl(t_relative), t_value => t_json = t_value);
            }
            else
            {
                var t_path = Path.Combine(CdnConfig.GetLocalCdnRoot(), t_relative.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(t_path))
                {
                    Debug.LogError($"[FullLite] 未找到平台清单: {t_path}");
                    yield break;
                }

                t_json = File.ReadAllText(t_path);
            }

            if (string.IsNullOrEmpty(t_json))
            {
                yield break;
            }

            RemoteManifest = JsonUtility.FromJson<BundleManifest>(t_json);
        }

        public string FindManifestRelativePath(string platform)
        {
            var t_list = RemoteVersion?.Platforms;
            if (t_list == null)
            {
                return null;
            }

            for (int i = 0; i < t_list.Length; i++)
            {
                if (t_list[i]?.Name == platform)
                {
                    return t_list[i].Manifest;
                }
            }

            return null;
        }

        private IEnumerator GetText(string url, System.Action<string> onDone)
        {
            using (var t_request = UnityWebRequest.Get(url))
            {
                yield return t_request.SendWebRequest();
                if (t_request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"[FullLite] 请求失败 {url}: {t_request.error}");
                    yield break;
                }

                onDone?.Invoke(t_request.downloadHandler?.text);
            }
        }
    }
}
