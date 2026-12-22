using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Bootstrap;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Network
{
    public class NetworkRunnerManager : BootstrapParticipantBase, IAppInstance
    {
        public NetworkRunner Runner { get; private set; }

        // Runner가 재시작되어도 매번 새 Runner에 다시 붙는 콜백들.
        private readonly List<INetworkRunnerCallbacks> persistentCallbacks = new();

        public override UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            return StartRunnerAsync(new StartGameArgs { GameMode = GameMode.Single }, ct);
        }

#region NetworkRunner Logic
        // 실행 중인 Runner가 있으면 끄고, args로 새 Runner를 시작한다.
        public async UniTask<bool> StartRunnerAsync(StartGameArgs args, CancellationToken ct)
        {
            NetworkRunner runner;
            StartGameResult result;

            // 1. 이전 Runner 종료
            await ShutdownRunnerAsync();

            // 2. 새 Runner 생성
            runner = CreateRunner(args.GameMode);
            args.SceneManager = runner.GetComponent<NetworkSceneManagerDefault>();
            args.ObjectProvider = runner.GetComponent<NetworkObjectProviderDefault>();

            // 3. 콜백 등록 (StartGame 전에 붙여야 첫 OnPlayerJoined, OnSceneLoadDone을 놓치지 않는다)
            foreach (INetworkRunnerCallbacks callbacks in persistentCallbacks)
                runner.AddCallbacks(callbacks);

            // 4. 시작
            result = await runner.StartGame(args);
            if (result.Ok == false)
            {
                Debug.LogError($"[NetworkRunnerManager] {args.GameMode} 시작 실패: {result.ShutdownReason}", this);
                if (runner != null)
                    Destroy(runner.gameObject);

                return false;
            }

            // 시작하는 동안 취소되었으면 되돌린다.
            if (ct.IsCancellationRequested)
            {
                await runner.Shutdown();
                return false;
            }

            Runner = runner;
            return true;
        }

        private async UniTask ShutdownRunnerAsync()
        {
            NetworkRunner runner = Runner;

            if (runner == null)
                return;

            Runner = null;
            await runner.Shutdown();
        }

        private static NetworkRunner CreateRunner(GameMode gameMode)
        {
            GameObject runnerObject = new GameObject($"[NetworkRunner - {gameMode}]");
            NetworkRunner runner = runnerObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            runnerObject.AddComponent<NetworkSceneManagerDefault>();
            runnerObject.AddComponent<NetworkObjectProviderDefault>();
            return runner;
        }
#endregion

#region Persistent Callbacks
        // 지금 Runner와 이후 새로 시작하는 모든 Runner에 callbacks를 붙인다.
        public void AddPersistentCallbacks(INetworkRunnerCallbacks callbacks)
        {
            if (persistentCallbacks.Contains(callbacks))
                return;

            persistentCallbacks.Add(callbacks);

            if (Runner != null)
                Runner.AddCallbacks(callbacks);
        }

        public void RemovePersistentCallbacks(INetworkRunnerCallbacks callbacks)
        {
            persistentCallbacks.Remove(callbacks);

            if (Runner != null)
                Runner.RemoveCallbacks(callbacks);
        }
#endregion

        private void Awake()
        {
            AppRegistry.Register(this);
        }

        private void OnDestroy()
        {
            AppRegistry.Unregister(this);
        }
    }
}
