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

            ApplyStat();
        }

        public override void FixedUpdateNetwork()
        {
            Vector3 direction = Vector3.zero;
            if (GetInput(out PlayerNetworkInput input))
                direction = new Vector3(input.move.x, 0f, input.move.y);

            kcc.SetInputDirection(direction);

            if (direction.sqrMagnitude > 0.0001f)
                kcc.SetLookRotation(Quaternion.LookRotation(direction));

            kcc.ManualFixedUpdate();
        }

        private void ApplyStat()
        {
            EnvironmentProcessor environment = GetComponent<EnvironmentProcessor>();
            if (environment == null)
            {
                Debug.LogError($"[PlayerMovement] {name}에 EnvironmentProcessor 컴포넌트가 없습니다.", this);
                return;
            }

            PlayerCharacterStat stat = GetComponent<PlayerCharacter>().Stat;
            if (stat == null)
            {
                Debug.LogWarning($"[PlayerMovement] {name}의 스탯이 없어 EnvironmentProcessor의 기본 속도를 씁니다.", this);
                return;
            }

            environment.KinematicSpeed = stat.walkSpeed;
        }

        public override void Render()
        {
            kcc.ManualRenderUpdate();
        }
    }
}
