using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Addons.KCC;
using UnityEngine;

namespace ProjectTPS.Character
{
    public struct PlayerComponentContext
    {
        public readonly KCC kcc;
        public readonly PlayerStateMachine stateMachine;

        public PlayerComponentContext(KCC kcc, PlayerStateMachine stateMachine)
        {
            this.kcc = kcc;
            this.stateMachine = stateMachine;
        }
    }

    public struct PlayerNetworkState : INetworkStruct
    {
        public NetworkBool isSprintMode;
    }
    
    public class PlayerStateMachine : NetworkBehaviour
    {
        public event Action<ECharacterState, ECharacterState> OnStateChanged;
        
        [SerializeField] private ECharacterState[] stateTypes =
        {
            ECharacterState.Idle,
            ECharacterState.Walking,
            ECharacterState.Sprinting,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };

        private Dictionary<ECharacterState, PlayerStateBase> states;
        private PlayerComponentContext componentContext;

        [Networked] public ECharacterState CurrentState { get; private set; }
        [Networked] public ref PlayerNetworkState NetworkState => ref MakeRef<PlayerNetworkState>();
        
        public override void Spawned()
        {
            states = new Dictionary<ECharacterState, PlayerStateBase>();
            componentContext = new PlayerComponentContext
            (
                GetComponent<KCC>(),
                this
            );
            
            foreach (ECharacterState type in stateTypes)
            {
                if (states.ContainsKey(type))
                {
                    Debug.LogWarning($"[PlayerStateMachine] {type} 상태가 중복으로 지정되었습니다.", this);
                    continue;
                }

                PlayerStateBase state = CreateState(type);
                if (state != null)
                {
                    states.Add(type, state);
                    state.Init(componentContext);
                }
            }

            if (states.ContainsKey(ECharacterState.Idle) == false)
            {
                Debug.LogError("[PlayerStateMachine] Idle 상태가 지정되지 않았습니다. 상태 머신이 동작하지 않습니다.", this);
                states = null;
                return;
            }

            if (HasStateAuthority)
                CurrentState = ECharacterState.Idle;
        }

        public override void FixedUpdateNetwork()
        {
            if (states == null)
                return;

            bool inputArrived = false;
            PlayerNetworkInput input;
            PlayerStateBase current = null;
            PlayerStateBase next = null;

            inputArrived = GetInput(out input);
            current = states[CurrentState];
            current.OnUpdateState(input, inputArrived);

            if (current.CanExitState(input, inputArrived) == false)
                return;

            next = FindNextState(current);
            
            if (next != null)
                ChangeState(next);
        }

        private PlayerStateBase FindNextState(PlayerStateBase current)
        {
            PlayerStateBase highPriority = null;

            foreach (ECharacterState transition in current.Transitions)
            {
                if (states.TryGetValue(transition, out PlayerStateBase candidate) == false) continue;
                if (candidate.CanEnterState() == false) continue;

                if (highPriority == null || highPriority.TransitionPriority < candidate.TransitionPriority)
                    highPriority = candidate;
            }

            return highPriority;
        }

        private void ChangeState(PlayerStateBase next)
        {
            ECharacterState prev = CurrentState;

            states[prev].OnExitState();
            CurrentState = next.StateType;
            next.OnEnterState();

            if (prev != CurrentState)
                OnStateChanged?.Invoke(prev, CurrentState);
        }

        private PlayerStateBase CreateState(ECharacterState type)
        {
            switch (type)
            {
                case ECharacterState.Idle: return new IdleState();
                case ECharacterState.Walking: return new WalkingState();
                case ECharacterState.Sprinting: return new SprintState();
                default:
                    Debug.LogError($"[PlayerStateMachine] {type} 상태 클래스가 아직 없습니다.", this);
                    return null;
            }
        }
    }
}
