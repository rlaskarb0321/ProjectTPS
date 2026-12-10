namespace ProjectTPS.Core
{
    public static class QuickTestSettings
    {
        public const string IsTestKey = "ProjectTPS.QuickTest.IsTest";

        public static bool IsTest
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(IsTestKey, false);
#else
                return false;
#endif
            }
        }
    }
}
