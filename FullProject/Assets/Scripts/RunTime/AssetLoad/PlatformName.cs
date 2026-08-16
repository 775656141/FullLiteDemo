namespace FullLite
{
    public static class PlatformName
    {
        public const string StandaloneWindows64 = "standalonewindows64";
        public const string Android = "android";
        public const string Ios = "ios";

        public static string Current
        {
            get
            {
#if UNITY_EDITOR
                return FromBuildTarget(UnityEditor.EditorUserBuildSettings.activeBuildTarget);
#elif UNITY_ANDROID
                return Android;
#elif UNITY_IOS
                return Ios;
#else
                return StandaloneWindows64;
#endif
            }
        }

#if UNITY_EDITOR
        public static string FromBuildTarget(UnityEditor.BuildTarget buildTarget)
        {
            switch (buildTarget)
            {
                case UnityEditor.BuildTarget.Android:
                    return Android;
                case UnityEditor.BuildTarget.iOS:
                    return Ios;
                default:
                    return StandaloneWindows64;
            }
        }
#endif
    }
}
