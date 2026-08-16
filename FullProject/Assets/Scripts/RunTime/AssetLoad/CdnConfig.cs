using System.IO;
using UnityEngine;

namespace FullLite
{
    public static class CdnConfig
    {
        public const string EditorLoaderPrefKey = "FullLite.UseEditorLoader";
        public const string RemoteHttpPrefKey = "FullLite.UseRemoteHttp";

        public static string Host = "http://127.0.0.1:8080";
        public static string VersionPath = "version.json";

        public static bool UseEditorLoader
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(EditorLoaderPrefKey, true);
#else
                return false;
#endif
            }
            set
            {
#if UNITY_EDITOR
                UnityEditor.EditorPrefs.SetBool(EditorLoaderPrefKey, value);
#endif
            }
        }

        public static bool UseRemoteHttp
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(RemoteHttpPrefKey, false);
#else
                return true;
#endif
            }
            set
            {
#if UNITY_EDITOR
                UnityEditor.EditorPrefs.SetBool(RemoteHttpPrefKey, value);
#endif
            }
        }

        public static string GetLocalCdnRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "CDN"));
        }

        public static string GetLocalPlatformDir()
        {
            return Path.Combine(GetLocalCdnRoot(), "ab", PlatformName.Current);
        }

        public static string BuildUrl(string relativePath)
        {
            var t_host = Host?.TrimEnd('/');
            var t_path = relativePath?.Replace("\\", "/").TrimStart('/');
            return $"{t_host}/{t_path}";
        }
    }
}
