using System.Collections;
using UnityEngine;

namespace FullLite
{
    public static class AssetLoadService
    {
        public static IAssetLoader Loader { get; private set; }
        public static IUpdateService Updater { get; private set; }

        public static string ResVersion => Loader?.ResVersion;

        public static void Setup()
        {
            IAssetLoader t_loader;
#if UNITY_EDITOR
            if (CdnConfig.UseEditorLoader)
            {
                t_loader = new EditorAssetLoader();
            }
            else
#endif
            {
                t_loader = new BundleAssetLoader();
            }

            Loader = t_loader;
            Updater = new UpdateService(t_loader);
        }

        public static IEnumerator Prepare()
        {
            if (Loader == null || Updater == null)
            {
                Setup();
            }

            yield return Updater.Check();
            if (Updater.Decision?.NeedForceAppUpdate == true)
            {
                yield break;
            }

            yield return Updater.UpdateCode();
            yield return Updater.UpdateAssets();
            yield return Updater.Apply();
            yield return Loader?.Initialize();
        }

        public static T Load<T>(string location) where T : Object
        {
            return Loader?.Load<T>(location);
        }

        public static void Unload(string location)
        {
            Loader?.Unload(location);
        }

        public static void Shutdown()
        {
            var t_bundleLoader = Loader as BundleAssetLoader;
            if (t_bundleLoader != null)
            {
                t_bundleLoader.UnloadAll();
            }

            AssetBundle.UnloadAllAssetBundles(true);
            Loader = null;
            Updater = null;
        }
    }
}
