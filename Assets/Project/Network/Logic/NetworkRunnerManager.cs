using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Bootstrap;
using UnityEngine;

namespace ProjectTPS.Network
{
    public class NetworkRunnerManager : BootstrapParticipantBase
    {
        public NetworkRunner Runner { get; private set; }

        public override UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            return StartRunnerAsync(new StartGameArgs { GameMode = GameMode.Single }, ct);
        }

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

            // 3. 시작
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
    }
}
