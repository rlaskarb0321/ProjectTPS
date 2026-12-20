using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class IdleState : PlayerStateBase
    {
        public override ECharacterState StateType => ECharacterState.Idle;
        public override ECharacterState[] Transitions => new[]
        {
            ECharacterState.Locomotion,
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
            
            return !hasMove;
        }

        public override bool CanExitState(in PlayerNetworkInput input, bool inputArrived)
        {
            // 입력이 도착하지 않은 틱에는 판단하지 않고 Idle을 유지한다.
            if (inputArrived == false)
                return false;

            return IsPlayerActing(input);
        }

        public override void OnUpdateState(in PlayerNetworkInput input, bool inputArrived, NetworkButtons previousButtons)
        {
            Context.kcc.SetInputDirection(Vector3.zero);
        }

        private bool IsPlayerActing(in PlayerNetworkInput input)
        {
            bool hasMove = input.move.sqrMagnitude > 0.001f;
            NetworkButtons buttons = input.buttons;
            bool hasButton = false;

            buttons.Set(EPlayerButton.WalkToggle, false);
            hasButton = buttons.Bits != 0;
            
            return hasMove || hasButton;
        }
    }
}
