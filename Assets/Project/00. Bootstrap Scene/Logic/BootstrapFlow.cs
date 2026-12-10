using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    // BootstrapFlowManager가 순서대로 실행하는 Bootstrap 단계.
    // 실패하면 false를 돌려주고, 매니저는 이후 단계를 실행하지 않는다.
    // data는 매니저가 가진 Bootstrap 데이터로, 필요 없는 단계는 무시하면 된다.
    public abstract class BootstrapFlow : MonoBehaviour
    {
        public abstract UniTask<bool> RunAsync(CancellationToken ct, BootstrapAddressableData data = null);
    }
}
