using System.Threading;
using Cysharp.Threading.Tasks;

namespace ProjectTPS.Core
{
    public interface IWorldMode
    {
        public string WorldModeName { get; }
        WorldContext Context { get; }

        UniTask<bool> InitializeAsync(CancellationToken ct);
        
        UniTask LoadWorldCatalogAsync(string worldCatalogAddress, CancellationToken ct);

        UniTask ExitAsync(CancellationToken ct);
    }
}
