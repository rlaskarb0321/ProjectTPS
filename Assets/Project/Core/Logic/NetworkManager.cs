using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Bootstrap;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class NetworkManager : BootstrapFlow, IGlobalInstance
    {
        public NetworkRunner Runner { get; private set; }

        public override async UniTask<bool> RunAsync(CancellationToken ct, BootstrapAddressableData data = null)
        {
            if (Runner != null)
            {
                Debug.LogError("[NetworkManager] 이미 실행 중인 NetworkRunner가 있습니다.", this);
                return false;
            }

            NetworkRunner runner = CreateRunner("[NetworkRunner - Single]");
            StartGameResult result = await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Single,
                SceneManager = runner.GetComponent<NetworkSceneManagerDefault>(),
                ObjectProvider = runner.GetComponent<NetworkObjectProviderDefault>()
            });

            if (result.Ok == false)
            {
                Debug.LogError($"[NetworkManager] Single 세션 시작 실패: {result.ShutdownReason}", this);
                if (runner != null)
                    Destroy(runner.gameObject);

                return false;
            }

            if (ct.IsCancellationRequested)
            {
                await runner.Shutdown();
                return false;
            }

            Runner = runner;
            return true;
        }

        public async UniTask<SceneRef> GetSceneRefAsync(string sceneAddress)
        {
            if (Runner == null)
                return SceneRef.None;

            var sceneManager = Runner.GetComponent<NetworkSceneManagerDefault>();
            await sceneManager.LoadAddressableScenePathsAsync();
            return sceneManager.GetSceneRef(sceneAddress);
        }

        private static NetworkRunner CreateRunner(string name)
        {
            var go = new GameObject(name);
            var runner = go.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            go.AddComponent<NetworkSceneManagerDefault>();
            go.AddComponent<NetworkObjectProviderDefault>();

            return runner;
        }
        
        
        private void Awake()
        {
            Global.Register(this);
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
        }
    }
}
