using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Test
{
    // Quick Test에서 ModuleCatalog를 토대로 Game 뷰에 모듈 선택 패널을 띄우고, Start를 누르면 선택 결과를 돌려준다.
    public class QuickTestModuleSelector : MonoBehaviour
    {
        private const float PanelWidth = 560f;
        private const float PanelMargin = 5f;
        private const float LabelWidth = 90f;
        private const float ListMaxHeight = 180f;
        private const float ListItemHeight = 22f;
        private const int SearchThreshold = 8; // 선택지가 이보다 많으면 검색창을 보여준다

        private const int NoRow = -1;
        private const int MapRow = 0;
        private const int CharacterRow = 1;
        private const int EnemyRow = 2;

        private readonly UniTaskCompletionSource<ModuleSelection> completion = new();

        private ModuleCatalog catalog;
        private string[] mapNames;
        private string[] characterNames;
        private string[] enemyNames; // 0번은 None

        private int mapIndex;
        private int characterIndex;
        private int enemyIndex;

        // IMGUI는 Layout 이벤트와 이후 이벤트의 컨트롤 구성이 같아야 하므로, 레이아웃을 바꾸는 값은 다음 Layout 이벤트에 반영한다.
        private int openRow = NoRow;
        private int nextOpenRow = NoRow;
        private string searchText = string.Empty;
        private string appliedSearchText = string.Empty;
        private Vector2 listScroll;
        private readonly List<int> visibleIndices = new();

        private GUIStyle titleStyle;
        private GUIStyle comboStyle;
        private GUIStyle itemStyle;
        private GUIStyle selectedItemStyle;

        public static async UniTask<ModuleSelection> SelectAsync(ModuleCatalog catalog, CancellationToken ct)
        {
            var selector = new GameObject("[Quick Test Module Selector]").AddComponent<QuickTestModuleSelector>();
            selector.Initialize(catalog);

            using (ct.Register(() =>
                   {
                       if (selector != null)
                           Destroy(selector.gameObject);
                   }))
            {
                return await selector.completion.Task;
            }
        }

        private void Initialize(ModuleCatalog moduleCatalog)
        {
            catalog = moduleCatalog;

            mapNames = ToNames(catalog.Maps, includeNone: false);
            characterNames = ToNames(catalog.Characters, includeNone: false);
            enemyNames = ToNames(catalog.Enemies, includeNone: true);

            // 지난 선택을 복원하고, 없거나 카탈로그에서 빠졌으면 기본값을 쓴다.
            mapIndex = FindIndex(catalog.Maps, QuickTestSelectionMemory.MapGuid, fallback: 0);
            characterIndex = FindIndex(catalog.Characters, QuickTestSelectionMemory.CharacterGuid, fallback: 0);
            enemyIndex = FindIndex(catalog.Enemies, QuickTestSelectionMemory.EnemyGuid, fallback: -1) + 1;
        }

        private void OnGUI()
        {
            InitializeStyles();

            if (Event.current.type == EventType.Layout)
                ApplyPendingLayoutChanges();

            // 패널 높이는 펼쳐진 목록에 맞춰 자동으로 늘어난다.
            var area = new Rect(PanelMargin, PanelMargin, PanelWidth, Screen.height - PanelMargin * 2f);
            GUILayout.BeginArea(area);
            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label("QUICK TEST - Select Modules", titleStyle);
            GUILayout.Space(12f);

            DrawComboBox(MapRow, "Map *", ref mapIndex, mapNames);
            DrawComboBox(CharacterRow, "Character", ref characterIndex, characterNames);
            DrawComboBox(EnemyRow, "Enemy", ref enemyIndex, enemyNames);

            GUILayout.Space(12f);

            bool hasMap = mapNames.Length > 0;
            if (!hasMap)
                GUILayout.Label("Module Catalog has no Map. Add at least one Map.");

            GUI.enabled = hasMap;
            if (GUILayout.Button("Start", GUILayout.Height(36f)))
                Complete();
            GUI.enabled = true;

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void InitializeStyles()
        {
            titleStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            comboStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft };
            itemStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft };
            selectedItemStyle ??= new GUIStyle(itemStyle) { fontStyle = FontStyle.Bold };
        }

        private void OnDestroy()
        {
            completion.TrySetCanceled();
        }

        private void Complete()
        {
            var selection = new ModuleSelection(
                catalog.Maps[mapIndex],
                characterNames.Length > 0 ? catalog.Characters[characterIndex] : null,
                enemyIndex > 0 ? catalog.Enemies[enemyIndex - 1] : null);

            QuickTestSelectionMemory.Save(selection);
            completion.TrySetResult(selection);
            Destroy(gameObject);
        }

        // 현재 선택을 보여주는 버튼. 누르면 바로 아래에 선택지 목록이 펼쳐진다.
        private void DrawComboBox(int row, string label, ref int index, string[] names)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(LabelWidth));

            if (names.Length == 0)
            {
                GUILayout.Label("(Empty)");
            }
            else
            {
                bool isOpen = openRow == row;
                if (GUILayout.Button($"{names[index]}   {(isOpen ? "▲" : "▼")}", comboStyle))
                    ToggleRow(row);
            }

            GUILayout.EndHorizontal();

            if (openRow == row && names.Length > 0)
                DrawOptionList(ref index, names);

            GUILayout.Space(6f);
        }

        private void DrawOptionList(ref int index, string[] names)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(LabelWidth + 4f);
            GUILayout.BeginVertical(GUI.skin.box);

            if (names.Length > SearchThreshold)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("Search", GUILayout.Width(50f));
                searchText = GUILayout.TextField(searchText);
                GUILayout.EndHorizontal();
            }

            visibleIndices.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                if (string.IsNullOrEmpty(appliedSearchText) ||
                    names[i].IndexOf(appliedSearchText, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    visibleIndices.Add(i);
            }

            float listHeight = Mathf.Min(ListMaxHeight, Mathf.Max(1, visibleIndices.Count) * ListItemHeight + 4f);
            listScroll = GUILayout.BeginScrollView(listScroll, GUILayout.Height(listHeight));

            if (visibleIndices.Count == 0)
                GUILayout.Label("(No match)");

            foreach (int i in visibleIndices)
            {
                bool isSelected = i == index;
                string text = isSelected ? $"> {names[i]}" : names[i];

                if (GUILayout.Button(text, isSelected ? selectedItemStyle : itemStyle))
                {
                    index = i;
                    nextOpenRow = NoRow;
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        // 한 번에 하나의 목록만 펼친다.
        private void ToggleRow(int row)
        {
            nextOpenRow = openRow == row ? NoRow : row;
        }

        private void ApplyPendingLayoutChanges()
        {
            if (nextOpenRow != openRow)
            {
                openRow = nextOpenRow;
                searchText = string.Empty;
                listScroll = Vector2.zero;
            }

            appliedSearchText = searchText;
        }

        private static string[] ToNames(IReadOnlyList<ModuleEntry> entries, bool includeNone)
        {
            var names = new List<string>(entries.Count + 1);
            if (includeNone)
                names.Add("None");

            foreach (ModuleEntry entry in entries)
                names.Add(entry.DisplayName);

            return names.ToArray();
        }

        private static int FindIndex(IReadOnlyList<ModuleEntry> entries, string guid, int fallback)
        {
            if (string.IsNullOrEmpty(guid))
                return fallback;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Guid == guid)
                    return i;
            }

            return fallback;
        }
    }
}
