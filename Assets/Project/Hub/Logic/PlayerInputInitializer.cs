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

            runner.AddCallbacks(callbacks);
            registeredRunner = runner;
            registeredCallbacks = callbacks;
            return UniTask.FromResult(true);
        }

        // Hub 진입(연출 포함)이 끝나면 키 읽기를 시작한다. (Collector의 OnEnable이 불린다)
        public override void OnEntered()
        {
            if (TryGetComponent(out PlayerInputCollector collector))
                collector.enabled = true;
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
