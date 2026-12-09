using ProjectTPS.Core;
using UnityEditor;
using UnityEngine;

namespace ProjectTPS.EditorTools
{
    public class QuickTestWindow : EditorWindow
    {
        [MenuItem("ProjectTPS/Quick Test")]
        private static void Open()
        {
            GetWindow<QuickTestWindow>("Quick Test");
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();

            bool isTest = EditorPrefs.GetBool(QuickTestSettings.IsTestKey, false);
            bool newIsTest = EditorGUILayout.Toggle("Is Test", isTest);

            if (newIsTest != isTest)
            {
                EditorPrefs.SetBool(QuickTestSettings.IsTestKey, newIsTest);
                SceneView.RepaintAll();
            }

            EditorGUILayout.Space();

            if (newIsTest)
                EditorGUILayout.HelpBox("Quick Test ON: Play 시 테스트 스텝으로 바로 진입합니다.", MessageType.Warning);
            else
                EditorGUILayout.HelpBox("Quick Test OFF: Play 시 정상 스텝을 따릅니다.", MessageType.Info);

            if (EditorApplication.isPlaying)
                EditorGUILayout.HelpBox("플레이 중 변경한 값은 다음 Play부터 적용됩니다.", MessageType.None);
        }
    }
}
