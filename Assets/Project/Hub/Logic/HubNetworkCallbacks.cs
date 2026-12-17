using Fusion;
using ProjectTPS.Character;
using ProjectTPS.Core;

namespace ProjectTPS.Hub
{
    // Hub에서 Fusion에 보낼 입력을 정한다.
    public class HubNetworkCallbacks : NetworkRunnerCallbacksBase
    {
        private PlayerInputCollector collector;

        private void Awake()
        {
            collector = GetComponent<PlayerInputCollector>();
        }

        public override void OnInput(NetworkRunner runner, NetworkInput input)
        {
            PlayerNetworkInput data = new PlayerNetworkInput
            {
                move = collector.Move
            };

            data.buttons.Set(EPlayerButton.WalkToggle, collector.IsWalking);
            input.Set(data);
        }
    }
}
