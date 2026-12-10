using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using ProjectTPS.Loading;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class HubLoader : BootstrapFlow
    {
        public override UniTask<bool> RunAsync(CancellationToken ct, BootstrapAddressableData data = null)
        {
            if (data == null)
            {
                Debug.LogError("[HubLoader] Bootstrap Addressable Data를 전달받지 못했습니다. BootstrapFlowManager에 지정됐는지 확인하세요.", this);
                return UniTask.FromResult(false);
            }

            return Global.Get<LoadingManager>().ChangeWorldAsync(data.HubSceneAddress, ct);
        }
    }
}
