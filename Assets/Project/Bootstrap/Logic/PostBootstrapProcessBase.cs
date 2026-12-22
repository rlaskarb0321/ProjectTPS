using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public abstract class PostBootstrapProcessBase : MonoBehaviour
    {
        public abstract UniTask<bool> InitializePostBootAsync(CancellationToken ct);
    }
}
