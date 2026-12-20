using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public struct PlayerNetworkInput : INetworkInput
    {
        public Vector2 move;
        public NetworkButtons buttons;
        public float cameraYawDelta;     // 이번 틱의 카메라 좌우 회전량(도, 오른쪽 +)
        public float cameraPitchDelta;   // 이번 틱의 카메라 상하 회전량(도, Unity 기준 아래 +)
    }

    public enum EPlayerButton
    {
        WalkToggle = 0,
        Sprint = 1,
    }
}
