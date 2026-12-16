using UnityEngine;

namespace ProjectTPS.Character
{
    // 로컬 키 입력을 읽는다. (1단계: Move 값을 읽어 로그로 확인)
    public class PlayerInputCollector : MonoBehaviour
    {
        private PlayerControls controls;

        private void Awake()
        {
            controls = new PlayerControls();
        }

        private void OnEnable()
        {
            controls.Player.Enable();
        }

        private void OnDisable()
        {
            controls.Player.Disable();
        }

        private void Update()
        {
            Vector2 move = controls.Player.Move.ReadValue<Vector2>();
            Debug.Log(move);
        }
    }
}
