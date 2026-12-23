using Fusion;
using UnityEngine;

namespace ProjectTPS.Loading
{
    // public enum ESessionEntryTicket
    // {
    //     Boot,
    //     HostSession,
    //     JoinSession,
    //     LeaveSession
    // }

    public enum ESceneType
    {
        None,
        Hub
    }

    [System.Serializable]
    public struct SceneTransitionData
    {
        // [Header("Session 참여 티켓")]
        // public ESessionEntryTicket entryTicket;

        [Header("씬 전환 요청값")]
        public ESceneType previousScene;
        public ESceneType nextScene;

        public SceneTransitionData(
            // ESessionEntryTicket entryTicket,
            ESceneType previousScene,
            ESceneType nextScene
        )
        {
            // this.entryTicket = entryTicket;
            this.previousScene = previousScene;
            this.nextScene = nextScene;
        }
    }
}
