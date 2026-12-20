using Fusion.Addons.KCC;

namespace ProjectTPS.Character
{
    // EnvironmentProcessor에서 속도를 정하는 단계만 바꾼다.
    // 고정값(KinematicSpeed) 대신, 상태가 적어 둔 desiredLocomotionSpeed를 읽는다. 나머지(중력, 가속, 마찰)는 부모 그대로.
    public class PlayerEnvironmentProcessor : EnvironmentProcessor
    {
        public override void Execute(ISetKinematicSpeed stage, KCC kcc, KCCData data)
        {
            PlayerStateMachine stateMachine;

            // 이 Processor는 여러 캐릭터가 공유할 수도 있으므로, 처리 중인 kcc에서 매번 찾는다.
            if (kcc.TryGetComponent(out stateMachine) == false)
            {
                base.Execute(stage, kcc, data);
                return;
            }

            data.KinematicSpeed = stateMachine.NetworkState.desiredLocomotionSpeed;
            SuppressOtherProcessors(kcc);
        }
    }
}
