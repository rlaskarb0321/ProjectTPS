using Fusion;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerCharacter : NetworkBehaviour, IWorldInstance
    {
        [SerializeField] private Transform camTarget;
        [SerializeField] private ECharacterState currentState;
        
        public PlayerCharacterStat Stat { get; private set; }
        public Transform CamTarget => camTarget;
        public ECharacterState CurrentState => currentState;

        public void SetStat(PlayerCharacterStat stat)
        {
            Stat = stat;
        }

        public override void Spawned()
        {
            base.Spawned();
            currentState = ECharacterState.Idle;
        }
    }
    
    public enum ECharacterState
    {
        Idle,
        Walking,
        Running,
        Sprinting,
        AimLeft,
        AimRight
    }
}
