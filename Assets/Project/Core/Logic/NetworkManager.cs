using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Bootstrap;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class NetworkManager : BootstrapFlow, IGlobalInstance
    {
        private bool isSwitching;
        
        public NetworkRunner Runner { get; private set; }

        public async UniTask<SceneRef> GetSceneRefAsync(string sceneAddress)
        {
            if (Runner == null)
                return SceneRef.None;

            var sceneManager = Runner.GetComponent<NetworkSceneManagerDefault>();
            await sceneManager.LoadAddressableScenePathsAsync();
            return sceneManager.GetSceneRef(sceneAddress);
        }

        public override UniTask<bool> RunAsync(CancellationToken ct)
        {
            return StartRunnerAsync(new StartGameArgs { GameMode = GameMode.Single }, ct);
        }

        /// <summary>
        /// 포톤 퓨전2 게임모드 전환 요청 메서드
        /// </summary>
        public async UniTask<bool> StartRunnerAsync(StartGameArgs args, CancellationToken ct)
        {
            bool succeeded = false;

            if (isSwitching)
            {
                Debug.LogError("[NetworkManager] 이미 Runner를 시작하거나 전환하는 중입니다.", this);
                return false;
            }

            if (Runner != null && Runner.GameMode == args.GameMode)
            {
                Debug.LogWarning($"[NetworkManager] 이미 {args.GameMode}로 실행 중입니다.", this);
                return false;
            }

            isSwitching = true;

            // GameMode 전환 요청
            try
            {
                await ShutdownRunnerAsync();
                succeeded = await CreateAndStartRunnerAsync(args, ct);

                // 전환에 실패하면(오프라인 등) 혼자 플레이로
                if (succeeded == false && args.GameMode != GameMode.Single)
                    await CreateAndStartRunnerAsync(new StartGameArgs { GameMode = GameMode.Single }, ct);

                return succeeded;
            }
            finally
            {
                isSwitching = false;
            }
        }

        private async UniTask ShutdownRunnerAsync()
        {
            NetworkRunner runner = Runner;

            if (runner == null)
                return;

            Runner = null;
            await runner.Shutdown();
        }

        // 새 Runner를 만들고 StartGame을 부른다. 성공하면 Runner에 넣는다.
        private async UniTask<bool> CreateAndStartRunnerAsync(StartGameArgs args, CancellationToken ct)
        {
            NetworkRunner runner = null;
            StartGameResult result;

            runner = CreateRunner($"[NetworkRunner - {args.GameMode}]");
            args.SceneManager = runner.GetComponent<NetworkSceneManagerDefault>();
            args.ObjectProvider = runner.GetComponent<NetworkObjectProviderDefault>();

            result = await runner.StartGame(args);

            if (result.Ok == false)
            {
                Debug.LogError($"[NetworkManager] {args.GameMode} 시작 실패: {result.ShutdownReason}", this);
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
