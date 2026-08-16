using System;

namespace FullLite
{
    [Serializable]
    public class VersionInfo
    {
        public string AppMinVersion = "0.1.0";
        public string HotfixVersion = "0";
        public string ResVersion = "1";
        public PlatformManifestRef[] Platforms = new PlatformManifestRef[0];
        public HotfixFileInfo[] HotfixFiles = new HotfixFileInfo[0];
    }

    [Serializable]
    public class PlatformManifestRef
    {
        public string Name;
        public string Manifest;
    }

    [Serializable]
    public class HotfixFileInfo
    {
        public string File;
        public string Hash;
    }

    [Serializable]
    public class BundleManifest
    {
        public string AppMinVersion = "0.1.0";
        public string ResVersion = "1";
        public string Platform;
        public BundleEntry[] Bundles = new BundleEntry[0];
    }

    [Serializable]
    public class BundleEntry
    {
        public string Name;
        public string File;
        public string Hash;
        public long Size;
        public string[] Deps = new string[0];
    }
}
