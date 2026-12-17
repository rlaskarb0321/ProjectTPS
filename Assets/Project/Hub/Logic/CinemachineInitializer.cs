using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Character;
using ProjectTPS.Character.CameraRig;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ProjectTPS.Hub
{
    // Hub 진입 시 카메라를 준비한다 (Cinemachine 카메라, 진입 Timeline 등).
    public class CinemachineInitializer : HubWorldInitializerBase
    {
        private PlayerCameraRigManager cameraRig;
        private PlayerStateMachine subscribedStateMachine;

        public override async UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, CancellationToken ct)
        {
            // 1. 대표 캐릭터 → Camera Rig 주소
            ECharacterType characterType = Global.PlayerData.representativeCharacter;
            (bool found, CharacterEntry character) = await Global.Catalog.TryGetCharacterAsync(characterType);
            if (found == false)
                return false;

            ct.ThrowIfCancellationRequested();

            // 2. Camera Rig 생성
            cameraRig = await CreateCameraRigAsync(character.camRigAddress);
            if (cameraRig == null)
                return false;

            ct.ThrowIfCancellationRequested();

            // 3. Rig의 VCam들을 내 캐릭터의 CamTarget에 연결 (PlayerInitializer가 먼저 등록해 둔다)
            if (context.TryGet(out PlayerCharacter playerCharacter) == false)
            {
                Debug.LogError("[CinemachineInitializer] WorldContext에 PlayerCharacter가 없습니다. Initializers 순서를 확인하세요.", this);
                ReleaseCameraRig();
                return false;
            }

            if (playerCharacter.CamTarget == null)
            {
                Debug.LogError($"[CinemachineInitializer] {playerCharacter.name}의 CamTarget이 지정되지 않았습니다.", playerCharacter);
                ReleaseCameraRig();
                return false;
            }

            cameraRig.SetTrackingTarget(playerCharacter.CamTarget);
            cameraRig.name = $"{playerCharacter.name} Camera Rig Group";

            // 4. 캐릭터의 현재 상태에 맞는 VCam으로 빙의
            if (playerCharacter.TryGetComponent(out PlayerStateMachine stateMachine) == false)
            {
                Debug.LogError($"[CinemachineInitializer] {playerCharacter.name}에 PlayerStateMachine이 없습니다.", playerCharacter);
                ReleaseCameraRig();
                return false;
            }

            cameraRig.ChangeCamera(stateMachine.CurrentState);

            // 5. 이후 상태가 바뀔 때마다 VCam 전환
            stateMachine.OnStateChanged += HandleStateChanged;
            subscribedStateMachine = stateMachine;

            // TODO: 진입 Timeline 바인딩
            return true;
        }

        public override UniTask ExitAsync(CancellationToken ct)
        {
            // 캐릭터가 Despawn되기 전에 연결부터 끊는다.
            UnsubscribeStateChanged();

            if (cameraRig != null)
                cameraRig.SetTrackingTarget(null);

            ReleaseCameraRig();
            return UniTask.CompletedTask;
        }

        private void HandleStateChanged(ECharacterState prev, ECharacterState next)
        {
            if (cameraRig != null)
                cameraRig.ChangeCamera(next);
        }

        private void UnsubscribeStateChanged()
        {
            if (subscribedStateMachine != null)
                subscribedStateMachine.OnStateChanged -= HandleStateChanged;

            subscribedStateMachine = null;
        }

        private async UniTask<PlayerCameraRigManager> CreateCameraRigAsync(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                Debug.LogError("[CinemachineInitializer] Character Catalog에 Camera Rig 주소가 비어 있습니다.", this);
                return null;
            }

            // 활성 씬(Hub 맵 씬)에 생성된다.
            GameObject rigObject;
            try
            {
                rigObject = await Addressables.InstantiateAsync(address).Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[CinemachineInitializer] Camera Rig 생성 실패: {address} ({e.Message})", this);
                return null;
            }

            if (rigObject == null)
            {
                Debug.LogError($"[CinemachineInitializer] Camera Rig 생성 실패: {address} (Addressable 등록과 주소 확인)", this);
                return null;
            }

            if (rigObject.TryGetComponent(out PlayerCameraRigManager rig) == false)
            {
                Debug.LogError($"[CinemachineInitializer] Camera Rig 루트에 PlayerCameraRigManager가 없습니다: {address}", this);
                Addressables.ReleaseInstance(rigObject);
                return null;
            }

            return rig;
        }

        private void ReleaseCameraRig()
        {
            if (cameraRig != null)
                Addressables.ReleaseInstance(cameraRig.gameObject);

            cameraRig = null;
        }

        // ExitAsync 없이 파괴되는 경우(예: Play 종료)에도 해제되도록 한다.
        private void OnDestroy()
        {
            UnsubscribeStateChanged();
            ReleaseCameraRig();
        }
    }
}
