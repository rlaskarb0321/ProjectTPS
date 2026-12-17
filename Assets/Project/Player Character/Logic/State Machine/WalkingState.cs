namespace ProjectTPS.Character
{
    public class WalkingState : PlayerStateBase
    {
        public override ECharacterState StateType => ECharacterState.Walking;
        public override ECharacterState[] Transitions => new[]
        {
            ECharacterState.Idle,
            ECharacterState.Sprinting,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };
        public override int TransitionPriority => 10;
        
        public override bool CanEnterState() => true;
        public override bool CanExitState(in PlayerNetworkInput input, bool inputArrived) => true;
    }
}
