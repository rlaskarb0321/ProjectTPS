using ProjectTPS.Core;
using UnityEditor;
using UnityEngine;

namespace ProjectTPS.EditorTools
{
    // Quick Test가 켜져 있으면 Scene 뷰 상단에 배너를 그린다.
    [InitializeOnLoad]
    internal static class QuickTestSceneViewBanner
    {
        private const float Width = 220f;
        private const float Height = 28f;

        private static GUIStyle style;

        static QuickTestSceneViewBanner()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private static void OnSceneGUI(SceneView sceneView)
        {
            if (!QuickTestSettings.IsTest)
                return;

            style ??= new GUIStyle(GUI.skin.box)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };

            Handles.BeginGUI();

            var rect = new Rect((sceneView.position.width - Width) * 0.5f, 8f, Width, Height);
            Color prevColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(1f, 0.55f, 0f);
            GUI.Box(rect, "QUICK TEST ON", style);
            GUI.backgroundColor = prevColor;

            Handles.EndGUI();
        }
    }
}
