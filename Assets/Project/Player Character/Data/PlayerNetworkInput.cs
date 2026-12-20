using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public struct PlayerNetworkInput : INetworkInput
    {
        public Vector2 move;
        public NetworkButtons buttons;
    }

    public enum EPlayerButton
    {
        WalkToggle = 0,
        Sprint = 1,
    }
}
