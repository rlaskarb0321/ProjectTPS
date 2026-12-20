using System;
using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerInputCollector : MonoBehaviour
    {
        [SerializeField] private float lookSensitivity = 0.1f;
        [SerializeField] private bool lockCursorOnStart = true;

        private PlayerControls controls;
        private NetworkButtons pendingButtons;
        private Vector2 pendingLookDelta;

        public Vector2 Move => controls.Player.Move.ReadValue<Vector2>();

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // 테스트 전용: / 키로 커서 잠금을 켜고 끈다. 릴리스 빌드에서는 이 코드가 빠진다.
            // 커서 잠금은 내 머신의 화면 설정이라 네트워크 입력에 넣지 않고 여기서 바로 처리한다.
            if (controls.Player.CursorLockToggle.WasPressedThisFrame())
                SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);
#endif

            if (controls.Player.WalkToggle.WasPressedThisFrame())
                pendingButtons.Set(EPlayerButton.WalkToggle, true);

            // 커서가 풀려 있을 때(에디터나 UI를 클릭할 때)는 카메라가 돌지 않게 모으지 않는다.
            if (Cursor.lockState == CursorLockMode.Locked)
                pendingLookDelta += controls.Player.Look.ReadValue<Vector2>();
        }

        public NetworkButtons ConsumeButtons()
        {
            NetworkButtons buttons = pendingButtons;   

            buttons.Set(EPlayerButton.Sprint, controls.Player.SprintHeld.IsPressed());
            pendingButtons = default;

            return buttons;
        }

        public Vector2 ConsumeCameraDelta()
        {
            Vector2 delta = pendingLookDelta * lookSensitivity;

            pendingLookDelta = default;
            return new Vector2(delta.x, -delta.y);
        }

        private void Awake()
        {
            controls = new PlayerControls();
        }

        private void OnEnable()
        {
            controls.Player.Enable();
            SetCursorLocked(lockCursorOnStart);
        }

        private void OnDisable()
        {
            controls.Player.Disable();
            SetCursorLocked(false);
        }

        private void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = locked == false;
        }
    }
}
