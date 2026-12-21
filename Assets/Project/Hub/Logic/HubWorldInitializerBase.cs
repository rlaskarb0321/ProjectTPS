using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public abstract class HubWorldInitializerBase : MonoBehaviour
    {
        public virtual UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, ENetworkEntry netEntry, CancellationToken ct)
        {
            return UniTask.FromResult(true);
        }

        public virtual UniTask OnFadeInAsync(CancellationToken ct)
        {
            return UniTask.CompletedTask;
        }

        public virtual void OnEntered()
        {
        }

        public virtual UniTask ExitAsync(CancellationToken ct)
        {
            return UniTask.CompletedTask;
        }
    }
}
