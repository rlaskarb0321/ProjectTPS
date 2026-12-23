using UnityEngine;
using UnityEngine.Timeline;

namespace ProjectTPS.Hub
{
    [System.Serializable]
    public class HubEntryData
    {
        public TimelineAsset timelineAsset;
        public Vector3 position;
        public Vector3 eulerAngles;
    }

    public enum EHubEntryType
    {
        BootOrLeaveSession,
        HostSession,
        JoinSession,
        StageWin,
        StageLose
    }

    [System.Serializable]
    public class HubEntryDataMapping
    {
        public EHubEntryType entryType;
        public HubEntryData entryData;
    }
}
