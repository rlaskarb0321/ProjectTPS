using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerInputCollector : MonoBehaviour
    {
        private PlayerControls controls;

        public Vector2 Move => controls.Player.Move.ReadValue<Vector2>();
        public bool IsWalking => controls.Player.WalkToggle.IsPressed();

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
    }
}
