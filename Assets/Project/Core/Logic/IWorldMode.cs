using System.Threading;
using Cysharp.Threading.Tasks;

namespace ProjectTPS.Core
{
    public interface IWorldMode
    {
        public string WorldModeName { get; }
        WorldContext Context { get; }

        UniTask<bool> InitializeAsync(CancellationToken ct, ENetworkEntry netEntry);

        // InitializeAsync가 성공한 뒤, 페이드 인과 동시에 호출된다. (2단계: 화면이 밝아지며 시작할 일)
        UniTask OnFadeInAsync(CancellationToken ct);

        // 페이드 인과 OnFadeInAsync가 모두 끝나고, EnterWorldAsync가 true를 반환하기 직전에 호출된다. (3단계: 진입 완료)
        void OnEntered();
        
        UniTask LoadWorldCatalogAsync(string worldCatalogAddress, CancellationToken ct);

        UniTask ExitAsync(CancellationToken ct);
    }

    [System.Serializable]
    public enum ENetworkEntry
    {
        Boot,
        HostSession,
        JoinSession,
        LeaveSession
    }
}
