using System;
using Fusion;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerInputCollector : MonoBehaviour
    {
        private PlayerControls controls;
        private NetworkButtons pendingButtons;

        public Vector2 Move => controls.Player.Move.ReadValue<Vector2>();

        private void Update()
        {
            if (controls.Player.WalkToggle.WasPressedThisFrame())
                pendingButtons.Set(EPlayerButton.WalkToggle, true);
        }

        public NetworkButtons ConsumeButtons()
        {
            NetworkButtons buttons = pendingButtons;   

            buttons.Set(EPlayerButton.Sprint, controls.Player.SprintHeld.IsPressed());
            pendingButtons = default;

            return buttons;
        }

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
