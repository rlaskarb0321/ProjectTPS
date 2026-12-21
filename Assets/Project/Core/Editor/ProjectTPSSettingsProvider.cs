using ProjectTPS.Core;
using UnityEditor;
using UnityEngine;

namespace ProjectTPS.EditorTools
{
    // Edit > Project Settings > ProjectTPS 화면. ProjectTPSSettings 에셋의 Inspector를 그대로 그린다.
    internal static class ProjectTPSSettingsProvider
    {
        private const string FolderPath = "Assets/Project/Core/Resources";
        private const string AssetPath = FolderPath + "/" + ProjectTPSSettings.ResourcesPath + ".asset";

        [SettingsProvider]
        private static SettingsProvider Create()
        {
            Editor editor = null;

            return new SettingsProvider("Project/ProjectTPS", SettingsScope.Project)
            {
                label = "ProjectTPS",
                guiHandler = _ =>
                {
                    ProjectTPSSettings settings = GetOrCreateSettings();
                    if (settings == null)
                        return;

                    // 필드를 추가해도 이 코드는 고칠 필요가 없다. (Header, Tooltip 포함)
                    Editor.CreateCachedEditor(settings, null, ref editor);
                    editor.OnInspectorGUI();
                },
                keywords = new[] { "ProjectTPS", "Network", "Client" }
            };
        }

        // 에셋이 없으면 만든다. (새로 만든 에셋의 값은 비어 있으니 화면에서 채워야 한다)
        private static ProjectTPSSettings GetOrCreateSettings()
        {
            ProjectTPSSettings settings = AssetDatabase.LoadAssetAtPath<ProjectTPSSettings>(AssetPath);
            if (settings != null)
                return settings;

            if (AssetDatabase.IsValidFolder(FolderPath) == false)
            {
                Debug.LogError($"[ProjectTPSSettingsProvider] {FolderPath} 폴더가 없습니다.");
                return null;
            }

            settings = ScriptableObject.CreateInstance<ProjectTPSSettings>();
            AssetDatabase.CreateAsset(settings, AssetPath);
            AssetDatabase.SaveAssets();
            Debug.LogWarning($"[ProjectTPSSettingsProvider] {AssetPath}를 새로 만들었습니다. 설정 값을 채워 주세요.", settings);
            return settings;
        }
    }
}
