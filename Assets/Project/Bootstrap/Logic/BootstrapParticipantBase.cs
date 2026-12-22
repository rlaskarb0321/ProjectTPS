using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public abstract class BootstrapParticipantBase : MonoBehaviour
    {
        public abstract UniTask<bool> InitializeAsync(CancellationToken ct);
    }
}
