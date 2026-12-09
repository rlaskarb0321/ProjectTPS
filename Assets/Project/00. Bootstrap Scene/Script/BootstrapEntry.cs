using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    // BootstrapFlow가 흐름을 넘겨주는 진입부. 구체적인 내용은 상속한 스크립트가 정한다.
    public abstract class BootstrapEntry : MonoBehaviour
    {
        public abstract UniTask RunAsync(CancellationToken ct);
    }
}
