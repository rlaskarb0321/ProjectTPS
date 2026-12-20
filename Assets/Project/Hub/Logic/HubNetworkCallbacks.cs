using Fusion;
using ProjectTPS.Character;
using ProjectTPS.Core;
using UnityEngine;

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
            Vector2 cameraDelta = collector.ConsumeCameraDelta();
            PlayerNetworkInput data = new PlayerNetworkInput
            {
                move = collector.Move,
                buttons = collector.ConsumeButtons(),
                cameraYawDelta = cameraDelta.x,
                cameraPitchDelta = cameraDelta.y
            };

            input.Set(data);
        }
    }
}
