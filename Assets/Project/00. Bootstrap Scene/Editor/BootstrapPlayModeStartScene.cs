using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ProjectTPS.EditorTools
{
    // 에디터에서 어떤 씬을 열어 두고 Play해도 Build Profile 0번 씬(Bootstrap Scene)부터 시작하게 한다.
    [InitializeOnLoad]
    internal static class BootstrapPlayModeStartScene
    {
        static BootstrapPlayModeStartScene()
        {
            Apply();
            EditorBuildSettings.sceneListChanged += Apply;
        }

        private static void Apply()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            SceneAsset bootstrapScene = scenes.Length > 0
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(scenes[0].path)
                : null;

            if (bootstrapScene == null)
                Debug.LogWarning("[BootstrapPlayModeStartScene] Build Profile 0번 씬을 찾을 수 없어 Play가 현재 열린 씬에서 시작됩니다.");

            EditorSceneManager.playModeStartScene = bootstrapScene;
        }
    }
}
