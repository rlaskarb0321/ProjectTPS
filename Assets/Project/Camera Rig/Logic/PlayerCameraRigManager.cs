using Unity.Cinemachine;
using UnityEngine;

namespace ProjectTPS.Character.CameraRig
{
    public class PlayerCameraRigManager : MonoBehaviour
    {
        private const int ActivePriority = 10;
        private const int InactivePriority = 0;

        [SerializeField] private PlayerCameraRig[] playerCameraRigs;

        public void SetTrackingTarget(Transform target)
        {
            foreach (PlayerCameraRig rig in playerCameraRigs)
            {
                if (TryGetVCam(rig.CameraRig, out CinemachineCamera vcam))
                    vcam.Target.TrackingTarget = target;
            }
        }

        public bool ChangeCamera(ECharacterState characterState)
        {
            if (TryFindCameraRig(characterState, out Transform cameraRig) == false)
            {
                Debug.LogError($"[PlayerCameraRigManager] {characterState} 상태의 Camera Rig가 없습니다.", this);
                return false;
            }

            if (TryGetVCam(cameraRig, out CinemachineCamera activeVCam) == false)
                return false;

            foreach (PlayerCameraRig rig in playerCameraRigs)
            {
                if (TryGetVCam(rig.CameraRig, out CinemachineCamera vcam))
                    vcam.Priority = InactivePriority;
            }

            activeVCam.Priority = ActivePriority;
            return true;
        }

        private bool TryFindCameraRig(ECharacterState characterState, out Transform cameraRig)
        {
            foreach (PlayerCameraRig rig in playerCameraRigs)
            {
                if (rig.TryGetCameraRig(characterState, out cameraRig))
                    return true;
            }

            cameraRig = null;
            return false;
        }

        private bool TryGetVCam(Transform cameraRig, out CinemachineCamera vcam)
        {
            if (cameraRig != null && cameraRig.TryGetComponent(out vcam))
                return true;

            Debug.LogError($"[PlayerCameraRigManager] Camera Rig에 CinemachineCamera가 없습니다: {(cameraRig != null ? cameraRig.name : "(비어 있음)")}", this);
            vcam = null;
            return false;
        }
    }

    [System.Serializable]
    public struct PlayerCameraRig
    {
        [SerializeField] private string name;
        [SerializeField] private ECharacterState characterState;
        [SerializeField] private Transform cameraRig;

        public ECharacterState CharacterState { get => characterState; }
        public Transform CameraRig { get => cameraRig; }

        public bool TryGetCameraRig(ECharacterState characterState, out Transform cameraRig)
        {
            if (this.characterState == characterState)
            {
                cameraRig = this.cameraRig;
                return true;
            }

            cameraRig = null;
            return false;
        }
    }
}
