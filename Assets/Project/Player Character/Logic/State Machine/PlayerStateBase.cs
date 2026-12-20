using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public abstract class PlayerStateBase
    {
        private PlayerComponentContext context;
        
        public abstract ECharacterState StateType { get; }
        public abstract ECharacterState[] Transitions { get; }
        public abstract int TransitionPriority { get; }
        public PlayerComponentContext Context => context;

        public abstract bool CanEnterState(ECharacterState prevState, in PlayerNetworkInput input, bool inputArrived);
        public abstract bool CanExitState(in PlayerNetworkInput input, bool inputArrived);

        public virtual void OnEnterState() { }
        public virtual void OnUpdateState(in PlayerNetworkInput input, bool inputArrived, NetworkButtons previousButtons) { }
        public virtual void OnExitState() { }

        public void Init(PlayerComponentContext inContext)
        {
            context = inContext;
        }

        // 이동 입력을 카메라 기준 월드 방향으로 바꾼다. W = 카메라가 보는 쪽(수평)
        protected Vector3 GetCameraRelativeDirection(in PlayerNetworkInput input)
        {
            Quaternion cameraYaw = Quaternion.Euler(0f, Context.stateMachine.NetworkState.cameraYaw, 0f);

            return cameraYaw * new Vector3(input.move.x, 0f, input.move.y);
        }
    }

    public enum ECharacterState
    {
        Idle,
        Locomotion,
        Sprinting,
        AimLeft,
        AimRight
    }
}
