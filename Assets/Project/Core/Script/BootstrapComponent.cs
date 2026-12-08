using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Core
{
    public abstract class BootstrapComponent : MonoBehaviour
    {
        public abstract UniTask BootstrapAsync(CancellationToken ct);
    }
}
