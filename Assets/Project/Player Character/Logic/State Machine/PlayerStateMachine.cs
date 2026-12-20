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
        public float cameraYaw;
        public float cameraPitch;
    }
    
    public class PlayerStateMachine : NetworkBehaviour
    {
        private const float MinCameraPitch = -60f;
        private const float MaxCameraPitch = 30f;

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
        private Transform cameraTarget;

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
            cameraTarget = GetComponent<PlayerCharacter>().CamTarget;

            if (HasStateAuthority)
                NetworkState.cameraYaw = transform.eulerAngles.y;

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
            previousButtons = PreviousButtons;
            
            if (inputArrived == true)
                PreviousButtons = input.buttons;

            if (inputArrived == true)
                ApplyCameraInput(input);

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

            if (cameraTarget != null)
                cameraTarget.rotation = Quaternion.Euler(NetworkState.cameraPitch, NetworkState.cameraYaw, 0f);
        }

        private void ApplyCameraInput(in PlayerNetworkInput input)
        {
            ref PlayerNetworkState networkState = ref NetworkState;

            networkState.cameraYaw = Mathf.Repeat(networkState.cameraYaw + input.cameraYawDelta + 180f, 360f) - 180f;
            networkState.cameraPitch = Mathf.Clamp(networkState.cameraPitch + input.cameraPitchDelta, MinCameraPitch, MaxCameraPitch);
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
