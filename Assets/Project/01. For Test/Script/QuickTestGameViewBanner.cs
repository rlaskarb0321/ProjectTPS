#if UNITY_EDITOR
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Test
{
    // Quick Test가 켜진 채로 Play하면 Game 뷰 상단에 배너를 그린다. 에디터 전용이라 빌드에는 포함되지 않는다.
    public class QuickTestGameViewBanner : MonoBehaviour
    {
        private const float Width = 220f;
        private const float Height = 32f;

        private GUIStyle style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (!QuickTestSettings.IsTest)
                return;

            var go = new GameObject("[Quick Test Banner]");
            DontDestroyOnLoad(go);
            go.AddComponent<QuickTestGameViewBanner>();
        }

        private void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.box)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };

            GUI.depth = -1000;

            var rect = new Rect((Screen.width - Width) * 0.5f, 8f, Width, Height);
            Color prevColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(1f, 0.55f, 0f);
            GUI.Box(rect, "QUICK TEST ON", style);
            GUI.backgroundColor = prevColor;
        }
    }
}
#endif
