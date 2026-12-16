using Fusion;
using Fusion.Addons.KCC;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerMovement : NetworkBehaviour
    {
        private KCC kcc;

        public override void Spawned()
        {
            kcc = GetComponent<KCC>();
            kcc.SetManualUpdate(true);
        }

        public override void FixedUpdateNetwork()
        {
            // 이번 틱에 이 캐릭터의 입력이 없으면 (내 캐릭터가 아니거나 입력이 오지 않음) 멈춘다.
            Vector3 direction = Vector3.zero;
            if (GetInput(out PlayerNetworkInput input))
                direction = new Vector3(input.move.x, 0f, input.move.y);

            kcc.SetInputDirection(direction);

            if (direction.sqrMagnitude > 0.0001f)
                kcc.SetLookRotation(Quaternion.LookRotation(direction));

            kcc.ManualFixedUpdate();
        }

        public override void Render()
        {
            kcc.ManualRenderUpdate();
        }
    }
}
