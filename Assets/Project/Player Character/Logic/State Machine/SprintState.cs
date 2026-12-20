using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class SprintState : PlayerStateBase
    {
        public override ECharacterState StateType => ECharacterState.Sprinting;
        public override ECharacterState[] Transitions => new[]
        {
            ECharacterState.Idle,
            ECharacterState.Locomotion,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };
        public override int TransitionPriority => 15;

        public override bool CanEnterState(ECharacterState prevState, in PlayerNetworkInput input, bool inputArrived)
        {
            if (inputArrived == false)
                return false;
            
            bool sprintHeld = input.buttons.IsSet(EPlayerButton.Sprint);
            Debug.Log(sprintHeld);
            bool hasMove = input.move.sqrMagnitude > 0.001f;
            
            if (sprintHeld == false || hasMove == false)
                return false;
            
            return true;
        }

        public override bool CanExitState(in PlayerNetworkInput input, bool inputArrived)
        {
            bool sprintHeld = input.buttons.IsSet(EPlayerButton.Sprint);
            bool hasMove = input.move.sqrMagnitude > 0.001f;

            if (sprintHeld == false || hasMove == false)
                return true;

            return false;
        }

        public override void OnUpdateState(in PlayerNetworkInput input, bool inputArrived, NetworkButtons previousButtons)
        {
            bool sprintHeld = input.buttons.IsSet(EPlayerButton.Sprint);
            if (sprintHeld == false)
                return;
            
            ref PlayerNetworkState networkState = ref Context.stateMachine.NetworkState;
            Vector3 direction;

            networkState.desiredLocomotionSpeed = Context.stat.sprintSpeed;
            direction = new Vector3(input.move.x, 0f, input.move.y);
            Context.kcc.SetInputDirection(direction);

            if (direction.sqrMagnitude > 0.0001f)
                Context.kcc.SetLookRotation(Quaternion.LookRotation(direction));
        }
    }
}
