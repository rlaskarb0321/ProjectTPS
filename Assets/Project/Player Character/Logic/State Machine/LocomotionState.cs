using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class LocomotionState : PlayerStateBase
    {
        public override ECharacterState StateType => ECharacterState.Locomotion;
        public override ECharacterState[] Transitions => new[]
        {
            ECharacterState.Idle,
            ECharacterState.Sprinting,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };
        public override int TransitionPriority => 10;

        public override bool CanEnterState(ECharacterState prevState, in PlayerNetworkInput input, bool inputArrived)
        {
            if (inputArrived == false)
                return false;

            bool hasMove = input.move.sqrMagnitude > 0.001f;
            bool sprintHeld = input.buttons.IsSet(EPlayerButton.Sprint);

            if (hasMove == false || sprintHeld == true)
                return false;
            
            return true;
        }

        public override bool CanExitState(in PlayerNetworkInput input, bool inputArrived)
        {
            if (inputArrived == false)
                return false;

            // Loco는 언제나 나갈 수 있고, 다른 state들이 Enter 에서 검증한 상태로 전이됨
            return true;
        }

        public override void OnEnterState()
        {
        }

        public override void OnExitState()
        {
        }

        public override void OnUpdateState(in PlayerNetworkInput input, bool inputArrived, NetworkButtons previousButtons)
        {
            ref PlayerNetworkState networkState = ref Context.stateMachine.NetworkState;
            Vector3 direction;

            if (inputArrived == false)
                return;

            if (input.buttons.WasPressed(previousButtons, EPlayerButton.WalkToggle))
                networkState.isWalkMode = !networkState.isWalkMode;

            networkState.desiredLocomotionSpeed = networkState.isWalkMode ?
                Context.stat.walkSpeed : Context.stat.runSpeed;
            direction = new Vector3(input.move.x, 0f, input.move.y);
            Context.kcc.SetInputDirection(direction);

            if (direction.sqrMagnitude > 0.0001f)
                Context.kcc.SetLookRotation(Quaternion.LookRotation(direction));
        }

        private bool IsOnlyLocomotion(in PlayerNetworkInput input)
        {
            // Aim L/R 상태에서 Loco 합성 등을 고려한 메소드
            
            return true;
        }
    }
}
