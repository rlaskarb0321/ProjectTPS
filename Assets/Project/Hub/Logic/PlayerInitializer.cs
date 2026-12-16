using System.Threading;
using Cysharp.Threading.Tasks;

namespace ProjectTPS.Hub
{
    // Hub 진입 시 플레이어 캐릭터를 준비한다 (Spawn, 시작 위치 지정 등).
    public class PlayerInitializer : HubWorldInitializerBase
    {
        public override UniTask<bool> InitializeAsync(HubWorldCatalog catalog, CancellationToken ct)
        {
            // TODO: 플레이어 캐릭터 Spawn, 시작 위치 지정
            return UniTask.FromResult(true);
        }

        public override UniTask ExitAsync(CancellationToken ct)
        {
            // TODO: 플레이어 캐릭터 Despawn
            return UniTask.CompletedTask;
        }
    }
}
