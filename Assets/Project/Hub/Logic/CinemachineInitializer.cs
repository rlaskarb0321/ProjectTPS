using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;

namespace ProjectTPS.Hub
{
    // Hub 진입 시 카메라를 준비한다 (Cinemachine 카메라, 진입 Timeline 등).
    public class CinemachineInitializer : HubWorldInitializerBase
    {
        public override UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, CancellationToken ct)
        {
            // TODO: 진입 연출용 카메라 준비, Timeline 바인딩
            return UniTask.FromResult(true);
        }

        public override UniTask ExitAsync(CancellationToken ct)
        {
            // TODO: 카메라/Timeline 정리
            return UniTask.CompletedTask;
        }
    }
}
