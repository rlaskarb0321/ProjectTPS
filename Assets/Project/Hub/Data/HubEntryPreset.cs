using UnityEngine;

namespace ProjectTPS.Hub
{
    [CreateAssetMenu(
        fileName = "Hub Entry Preset",
        menuName = "ProjectTPS/Data/Hub Entry Preset")]
    public class HubEntryPreset : ScriptableObject
    {
        [SerializeField] private HubEntryDataMapping[] mappings;

        // entryType의 진입 데이터를 찾는다. 등록되어 있지 않으면 false.
        public bool TryGetEntryData(EHubEntryType entryType, out HubEntryData entryData)
        {
            for (int i = 0; i < mappings.Length; i++)
            {
                if (mappings[i].entryType == entryType)
                {
                    entryData = mappings[i].entryData;
                    return true;
                }
            }

            entryData = null;
            return false;
        }
    }
}
