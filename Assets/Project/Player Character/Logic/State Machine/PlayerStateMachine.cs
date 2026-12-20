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
        public readonly PlayerCharacterStat stat;

        public PlayerComponentContext
        (
            KCC kcc,
            PlayerStateMachine stateMachine,
            PlayerCharacterStat stat
        )
        {
            this.kcc = kcc;
            this.stateMachine = stateMachine;
            this.stat = stat;
        }
    }

    [System.Serializable]
    public struct PlayerNetworkState : INetworkStruct
    {
        public NetworkBool isWalkMode;
        public float desiredLocomotionSpeed;
    }
    
    public class PlayerStateMachine : NetworkBehaviour
    {
        public event Action<ECharacterState, ECharacterState> OnStateChanged;
        
        [SerializeField] private ECharacterState[] stateTypes =
        {
            ECharacterState.Idle,
            ECharacterState.Locomotion,
            ECharacterState.Sprinting,
            ECharacterState.AimLeft,
            ECharacterState.AimRight
        };

        private Dictionary<ECharacterState, PlayerStateBase> states;
        private PlayerComponentContext componentContext;

        [Networked] public ECharacterState CurrentState { get; private set; }
        [Networked] public ref PlayerNetworkState NetworkState => ref MakeRef<PlayerNetworkState>();
        [Networked] private NetworkButtons PreviousButtons { get; set; }
        
        public override void Spawned()
        {
            states = new Dictionary<ECharacterState, PlayerStateBase>();
            componentContext = new PlayerComponentContext
            (
                GetComponent<KCC>(),
                this,
                GetComponent<PlayerCharacter>().Stat
            );

            componentContext.kcc.SetManualUpdate(true);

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
            {
                componentContext.kcc.ManualFixedUpdate();
                return;
            }

            bool inputArrived = false;
            PlayerNetworkInput input;
            NetworkButtons previousButtons;
            PlayerStateBase current = null;
            PlayerStateBase next = null;

            inputArrived = GetInput(out input);

            // 덮어쓰기 전 값을 잡아 두고, 저장은 여기서 한 번만 한다.
            // 입력이 도착하지 않은 틱은 저장하지 않는다. (기본값 0으로 덮으면 다음 틱에 "방금 눌림"이 잘못 잡힌다)
            previousButtons = PreviousButtons;
            if (inputArrived == true)
                PreviousButtons = input.buttons;

            current = states[CurrentState];
            current.OnUpdateState(input, inputArrived, previousButtons);
            componentContext.kcc.ManualFixedUpdate();

            if (current.CanExitState(input, inputArrived) == false)
                return;

            next = FindNextState(current, input, inputArrived);
            
            if (next != null)
                ChangeState(next);
        }

        public override void Render()
        {
            componentContext.kcc.ManualRenderUpdate();
        }

        private PlayerStateBase FindNextState(PlayerStateBase current, in PlayerNetworkInput input, bool inputArrived)
        {
            PlayerStateBase highPriority = null;

            foreach (ECharacterState transition in current.Transitions)
            {
                if (states.TryGetValue(transition, out PlayerStateBase candidate) == false) continue;
                if (current.StateType == candidate.StateType) continue;
                if (candidate.CanEnterState(CurrentState, input, inputArrived) == false) continue;

                if (highPriority == null || highPriority.TransitionPriority <= candidate.TransitionPriority)
                    highPriority = candidate;
            }

            return highPriority;
        }

        private void ChangeState(PlayerStateBase next)
        {
            ECharacterState prev = CurrentState;

            states[prev].OnExitState();
            CurrentState = next.StateType;
            print($"Current: {CurrentState}");
            next.OnEnterState();

            if (prev != CurrentState)
                OnStateChanged?.Invoke(prev, CurrentState);
        }

        private PlayerStateBase CreateState(ECharacterState type)
        {
            switch (type)
            {
                case ECharacterState.Idle: return new IdleState();
                case ECharacterState.Locomotion: return new LocomotionState();
                case ECharacterState.Sprinting: return new SprintState();
                default:
                    Debug.LogError($"[PlayerStateMachine] {type} 상태 클래스가 아직 없습니다.", this);
                    return null;
            }
        }
    }
}
