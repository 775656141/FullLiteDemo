using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace FullLite
{
    public class DownloadService
    {
        public IEnumerator EnsureFile(string relativePath, string destPath, string expectedHash)
        {
            if (File.Exists(destPath) && HashUtility.ComputeFileMd5(destPath) == expectedHash)
            {
                yield break;
            }

            var t_dir = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrEmpty(t_dir))
            {
                Directory.CreateDirectory(t_dir);
            }

            if (CdnConfig.UseRemoteHttp)
            {
                yield return DownloadToFile(CdnConfig.BuildUrl(relativePath), destPath);
            }
            else
            {
                var t_source = Path.Combine(CdnConfig.GetLocalCdnRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(t_source))
                {
                    Debug.LogError($"[FullLite] 本地 CDN 缺少文件: {t_source}");
                    yield break;
                }

                File.Copy(t_source, destPath, true);
            }

            if (!string.IsNullOrEmpty(expectedHash))
            {
                var t_hash = HashUtility.ComputeFileMd5(destPath);
                if (t_hash != expectedHash)
                {
                    Debug.LogError($"[FullLite] hash 不匹配 {destPath} 期望 {expectedHash} 实际 {t_hash}");
                    File.Delete(destPath);
                }
            }
        }

        private IEnumerator DownloadToFile(string url, string destPath)
        {
            using (var t_request = UnityWebRequest.Get(url))
            {
                yield return t_request.SendWebRequest();
                if (t_request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"[FullLite] 下载失败 {url}: {t_request.error}");
                    yield break;
                }

                var t_data = t_request.downloadHandler?.data;
                if (t_data == null)
                {
                    Debug.LogError($"[FullLite] 下载内容为空: {url}");
                    yield break;
                }

                File.WriteAllBytes(destPath, t_data);
            }
        }
    }
}
