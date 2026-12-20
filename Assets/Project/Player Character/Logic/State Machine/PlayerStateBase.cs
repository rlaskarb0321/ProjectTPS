using Fusion;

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
