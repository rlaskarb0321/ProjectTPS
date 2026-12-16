using System;
using UnityEngine;

namespace ProjectTPS.Core
{
    [CreateAssetMenu(
        fileName = "Scene Catalog",
        menuName = "ProjectTPS/Data/Scene Catalog")]
    public class SceneCatalog : AddressableData
    {
        [Header("상주 씬")]
        [SerializeField] private string loadingSceneAddress;

        [Header("World")]
        [SerializeField] private WorldEntry[] worlds;

        public string GetLoadingSceneAddress()
        {
            return loadingSceneAddress;
        }

        public bool TryGetWorld(EWorldType worldType, out WorldEntry entry)
        {
            foreach (WorldEntry world in worlds)
            {
                if (world.worldType == worldType)
                {
                    entry = world;
                    return true;
                }
            }

            entry = default;
            return false;
        }
    }

    [Serializable]
    public struct WorldEntry
    {
        public EWorldType worldType;
        public string worldCatalogAddress;          // World별 캡슐화된 Catalog의 Address
        public string worldModeAddress;             // World별 Manager Prefab 오브젝트
        public string worldSceneAddress;            // World별 씬 에셋
    }

    public enum EWorldType
    {
        Hub,
    }
}
