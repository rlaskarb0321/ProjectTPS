using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    [CreateAssetMenu(
        fileName = "Hub World Catalog",
        menuName = "ProjectTPS/Data/Hub/Hub World Catalog")]
    public class HubWorldCatalog : AddressableData
    {
        [SerializeField] private HubWorldData[] worldDatas;

        // previousScene에서 Hub로 들어올 때 쓸 데이터를 찾는다. 없으면 false.
        public bool TryGetWorldData(EPreviousScene previousScene, out HubWorldData data)
        {
            foreach (HubWorldData worldData in worldDatas)
            {
                if (worldData.previousScene == previousScene)
                {
                    data = worldData;
                    return true;
                }
            }

            data = default;
            return false;
        }
    }

    [System.Serializable]
    public enum EPreviousScene
    {
        Boot,
    }

    [System.Serializable]
    public struct HubWorldData
    {
        [Header("이전 씬")]
        public EPreviousScene previousScene;
        
        [Header("캐릭터 Transform")]
        public Vector3 characterPosition;
        public Vector3 characterRotation;
        public Vector3 characterScale;
        
        [Header("호출 Timeline")]
        public string timelineAddress;
    }
}
