using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    [CreateAssetMenu(
        fileName = "Hub World Catalog",
        menuName = "ProjectTPS/Data/Hub/Hub World Catalog")]
    public class HubWorldCatalog : AddressableData
    {
        [SerializeField] private HubEntryData[] hubEntryDatas;

        // Hub로 들어온 경위에 맞는 쓸 데이터를 찾는다. 없으면 false.
        public bool TryGetHubEntryData(EHubEntry hubEntry, out HubEntryData data)
        {
            foreach (HubEntryData entryData in hubEntryDatas)
            {
                if (entryData.hubEntry == hubEntry)
                {
                    data = entryData;
                    return true;
                }
            }

            data = default;
            return false;
        }
    }

    [System.Serializable]
    public enum EHubEntry
    {
        Boot,
        HostSession,
        JoinSession,
        LeaveSession
    }

    [System.Serializable]
    public struct HubEntryData
    {
        [Header("허브에 오게된 경우")]
        public EHubEntry hubEntry;

        [Header("캐릭터 Transform")]
        public bool shouldChangePos;
        public Vector3 characterPosition;
        public Vector3 characterRotation;
        public Vector3 characterScale;
        
        [Header("호출 Timeline")]
        public string timelineAddress;
    }
}
