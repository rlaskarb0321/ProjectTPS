using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using ProjectTPS.Loading;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class HubLoader : BootstrapFlow
    {
        public override UniTask<bool> RunAsync(CancellationToken ct)
        {
            if (Global.Catalog.TryGetWorld(EWorldType.Hub, out WorldEntry hub) == false)
            {
                Debug.LogError("[HubLoader] Global Catalog에 Hub World가 없습니다.", this);
                return UniTask.FromResult(false);
            }

            return Global.Get<LoadingManager>().ChangeWorldAsync(hub, ct, ENetworkEntry.Boot);
        }
    }
}
