using Fusion;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class HubNetworkCallbacks : NetworkRunnerCallbacksBase
    {
        public override void OnInput(NetworkRunner runner, NetworkInput input)
        {
            base.OnInput(runner, input);
            
        }
    }
}
