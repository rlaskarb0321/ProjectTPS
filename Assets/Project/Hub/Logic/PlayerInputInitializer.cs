using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Character;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class PlayerInputInitializer : HubWorldInitializerBase
    {
        private NetworkRunner registeredRunner;
        private HubNetworkCallbacks registeredCallbacks;

        public override UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, ENetworkEntry netEntry, CancellationToken ct)
        {
            HubNetworkCallbacks callbacks = GetComponent<HubNetworkCallbacks>();
            PlayerInputCollector collector = GetComponent<PlayerInputCollector>();
            
            if (collector == null || callbacks == null)
            {
                Debug.LogError("[PlayerInputInitializer] 같은 GameObject에서 Collector 또는 Callbacks를 찾지 못했습니다.", this);
                return UniTask.FromResult(false);
            }

            NetworkRunner runner = Global.Runner;
            if (runner == null || runner.IsRunning == false)
            {
                Debug.LogError("[PlayerInputInitializer] 실행 중인 NetworkRunner가 없습니다.", this);
                return UniTask.FromResult(false);
            }

            // 1. Fusion이 OnInput을 부르도록 등록
            runner.AddCallbacks(callbacks);
            registeredRunner = runner;
            registeredCallbacks = callbacks;

            // 2. 키 읽기 시작 (Collector의 OnEnable이 불린다)
            collector.enabled = true;
            return UniTask.FromResult(true);
        }

        public override UniTask ExitAsync(CancellationToken ct)
        {
            Release();
            return UniTask.CompletedTask;
        }

        private void OnDestroy()
        {
            Release();
        }

        private void Release()
        {
            PlayerInputCollector collector = GetComponent<PlayerInputCollector>();

            if (collector != null)
                collector.enabled = false;

            // 등록했던 Runner에서 등록했던 Callbacks를 해제
            if (registeredRunner != null)
                registeredRunner.RemoveCallbacks(registeredCallbacks);

            registeredRunner = null;
            registeredCallbacks = null;
        }
    }
}
