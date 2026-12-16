using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    // BootstrapFlowManager가 순서대로 실행하는 Bootstrap 단계.
    // 실패하면 false를 돌려주고, 매니저는 이후 단계를 실행하지 않는다.
    // 필요한 공용 데이터(Global Catalog 등)는 Global에서 꺼내 쓴다.
    public abstract class BootstrapFlow : MonoBehaviour
    {
        public abstract UniTask<bool> RunAsync(CancellationToken ct);
    }
}
