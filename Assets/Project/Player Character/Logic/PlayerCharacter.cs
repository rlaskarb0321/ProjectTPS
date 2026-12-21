using Fusion;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerCharacter : NetworkBehaviour, IWorldInstance
    {
        [SerializeField] private Transform camTarget;

        [Tooltip("이 캐릭터의 기본 스탯. 프리팹과 함께 로드되므로 Spawned 시점에 모든 머신에서 바로 쓸 수 있다.")]
        [SerializeField] private PlayerCharacterStat stat;

        public PlayerCharacterStat Stat => stat;
        public Transform CamTarget => camTarget;
    }
}
