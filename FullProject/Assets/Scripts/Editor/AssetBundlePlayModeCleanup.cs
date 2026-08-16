using UnityEditor;

namespace FullLite
{
    [InitializeOnLoad]
    public static class AssetBundlePlayModeCleanup
    {
        static AssetBundlePlayModeCleanup()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode || change == PlayModeStateChange.EnteredEditMode)
            {
                AssetLoadService.Shutdown();
            }
        }
    }
}
