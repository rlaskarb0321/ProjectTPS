namespace ProjectTPS.Character
{
    public class SprintState : PlayerStateBase
    {
        public override ECharacterState StateType => ECharacterState.Sprinting;
        public override ECharacterState[] Transitions => new[]
        {
            ECharacterState.Idle,
            ECharacterState.Walking,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };
        public override int TransitionPriority => 10;
        
        public override bool CanEnterState() => true;
        public override bool CanExitState(in PlayerNetworkInput input, bool inputArrived) => true;
    }
}
