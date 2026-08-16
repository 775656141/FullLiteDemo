using System.Collections.Generic;

namespace FullLite
{
    public static class AssetLocationMap
    {
        public const string LocationSharedTex = "tex/SharedColorTex";
        public const string LocationDemoPanel = "ui/DemoPanel";
        public const string LocationSecondPanel = "ui/SecondPanel";

        public const string BundleShared = "shared";
        public const string BundleUiDemo = "ui_demo";
        public const string BundleUiSecond = "ui_second";

        public static readonly AssetMapEntry[] Entries =
        {
            new AssetMapEntry
            {
                Location = LocationSharedTex,
                BundleName = BundleShared,
                AssetName = "SharedColorTex",
                AssetPath = "Assets/Textures/SharedColorTex.png"
            },
            new AssetMapEntry
            {
                Location = LocationDemoPanel,
                BundleName = BundleUiDemo,
                AssetName = "DemoPanel",
                AssetPath = "Assets/Prefabs/DemoPanel.prefab"
            },
            new AssetMapEntry
            {
                Location = LocationSecondPanel,
                BundleName = BundleUiSecond,
                AssetName = "SecondPanel",
                AssetPath = "Assets/Prefabs/SecondPanel.prefab"
            }
        };

        public static AssetMapEntry Get(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return null;
            }

            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i]?.Location == location)
                {
                    return Entries[i];
                }
            }

            return null;
        }

        public static string GetBundleFileName(string bundleName)
        {
            return $"{bundleName}.ab";
        }

        public static string[] GetBundleDeps(string bundleName)
        {
            if (string.IsNullOrEmpty(bundleName) || bundleName == BundleShared)
            {
                return new string[0];
            }

            return new[] { BundleShared };
        }

        public static List<string> CollectBundleNames()
        {
            var t_names = new List<string>();
            for (int i = 0; i < Entries.Length; i++)
            {
                var t_name = Entries[i]?.BundleName;
                if (string.IsNullOrEmpty(t_name) || t_names.Contains(t_name))
                {
                    continue;
                }

                t_names.Add(t_name);
            }

            return t_names;
        }

        public static List<string> CollectAssetPaths(string bundleName)
        {
            var t_paths = new List<string>();
            for (int i = 0; i < Entries.Length; i++)
            {
                var t_entry = Entries[i];
                if (t_entry == null || t_entry.BundleName != bundleName)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(t_entry.AssetPath) && !t_paths.Contains(t_entry.AssetPath))
                {
                    t_paths.Add(t_entry.AssetPath);
                }
            }

            return t_paths;
        }
    }
}
