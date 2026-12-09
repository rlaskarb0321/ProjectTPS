namespace ProjectTPS.Test
{
    // Quick Test에서 마지막으로 고른 모듈을 EditorPrefs에 씬 GUID로 기억한다. 빌드에서는 아무것도 기억하지 않는다.
    public static class QuickTestSelectionMemory
    {
        private const string MapKey = "ProjectTPS.QuickTest.MapGuid";
        private const string CharacterKey = "ProjectTPS.QuickTest.CharacterGuid";
        private const string EnemyKey = "ProjectTPS.QuickTest.EnemyGuid";

        public static string MapGuid => Get(MapKey);
        public static string CharacterGuid => Get(CharacterKey);
        public static string EnemyGuid => Get(EnemyKey);

        public static void Save(ModuleSelection selection)
        {
            Set(MapKey, selection.Map?.Guid);
            Set(CharacterKey, selection.Character?.Guid);
            Set(EnemyKey, selection.Enemy?.Guid);
        }

        private static string Get(string key)
        {
#if UNITY_EDITOR
            return UnityEditor.EditorPrefs.GetString(key, string.Empty);
#else
            return string.Empty;
#endif
        }

        private static void Set(string key, string value)
        {
#if UNITY_EDITOR
            UnityEditor.EditorPrefs.SetString(key, value ?? string.Empty);
#endif
        }
    }
}
