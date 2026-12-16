using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public abstract class HubWorldInitializerBase : MonoBehaviour
    {
        // Hub 씬 로드 직후 호출된다. catalog는 HubWorldManager가 로드해 둔 Hub World Catalog. 실패하면 false.
        public virtual UniTask<bool> InitializeAsync(HubWorldCatalog catalog, CancellationToken ct)
        {
            return UniTask.FromResult(true);
        }

        // Hub를 떠나기 전, 씬이 아직 남아 있을 때 호출된다.
        public virtual UniTask ExitAsync(CancellationToken ct)
        {
            return UniTask.CompletedTask;
        }
    }
}
