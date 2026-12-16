using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public abstract class HubWorldInitializerBase : MonoBehaviour
    {
        // Hub 씬 로드 직후 호출된다. 실패하면 false.
        // catalog: HubWorldManager가 로드해 둔 Hub World Catalog
        // context: Hub World의 저장소. 다른 곳이 쓸 대상을 등록한다 (초기화 중에는 Global.World 대신 이것을 쓴다).
        public virtual UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, CancellationToken ct)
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
