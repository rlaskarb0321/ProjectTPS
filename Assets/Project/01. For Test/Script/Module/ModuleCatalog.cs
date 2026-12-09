using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ProjectTPS.Test
{
    [Serializable]
    public class ModuleEntry
    {
        [SerializeField] private string displayName;
        [SerializeField] private AssetReference scene;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? "(No Name)" : displayName;
        public AssetReference Scene => scene;
        public string Guid => scene?.AssetGUID;

#if UNITY_EDITOR
        // 표시 이름을 비워 두면 씬 에셋 이름으로 채운다.
        internal void FillDisplayNameFromScene()
        {
            if (string.IsNullOrEmpty(displayName) && scene?.editorAsset != null)
                displayName = scene.editorAsset.name;
        }
#endif
    }

    // 조합할 수 있는 모듈 씬 목록. Maps와 Characters는 0번 항목이 기본 선택이다.
    [CreateAssetMenu(fileName = "Module Catalog", menuName = "ProjectTPS/Module Catalog")]
    public class ModuleCatalog : ScriptableObject
    {
        [Tooltip("0번 항목이 기본 선택")]
        [SerializeField] private ModuleEntry[] maps = Array.Empty<ModuleEntry>();

        [Tooltip("0번 항목이 기본 선택")]
        [SerializeField] private ModuleEntry[] characters = Array.Empty<ModuleEntry>();

        [Tooltip("기본 선택은 None")]
        [SerializeField] private ModuleEntry[] enemies = Array.Empty<ModuleEntry>();

        public IReadOnlyList<ModuleEntry> Maps => maps;
        public IReadOnlyList<ModuleEntry> Characters => characters;
        public IReadOnlyList<ModuleEntry> Enemies => enemies;

#if UNITY_EDITOR
        private void OnValidate()
        {
            foreach (ModuleEntry entry in maps) entry?.FillDisplayNameFromScene();
            foreach (ModuleEntry entry in characters) entry?.FillDisplayNameFromScene();
            foreach (ModuleEntry entry in enemies) entry?.FillDisplayNameFromScene();
        }
#endif
    }
}
