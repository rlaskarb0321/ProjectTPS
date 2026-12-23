using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Network;
using ProjectTPS.Registry;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine.InputSystem;
#endif

namespace ProjectTPS.Loading
{
    public class SceneTransitionManager : NetworkCallbacksBase, IAppInstance
    {
        [SerializeField] private LoadingCanvasManager loadingCanvasManager;
        
        private readonly List<Func<UniTask>> worldLoadedHandlers = new();
        private bool isTransitioning;
        private SceneTransitionData transitionData;

        public SceneTransitionData TransitionData => transitionData;

        public event Func<UniTask> OnWorldLoaded
        {
            add => worldLoadedHandlers.Add(value);
            remove => worldLoadedHandlers.Remove(value);
        }
        
        public override void OnSceneLoadDone(NetworkRunner runner)
        {
            // OnWorldLoaded 사용
            RunWorldLoadedAsync().Forget();
        }
        
        // Runner를 새로 시작하는 전환 (Boot -> Single, Single <-> Host/Client)
        public async UniTask SwitchSessionAsync(SceneTransitionData request, StartGameArgs args)
        {
            NetworkRunnerManager runnerManager = AppRegistry.NetworkRunnerManager;
            bool isStarted;

            if (isTransitioning)
                return;

            isTransitioning = true;
            transitionData = request;

            await loadingCanvasManager.FadeInAsync(destroyCancellationToken);
            await runnerManager.ShutdownRunnerAsync();

            if (request.previousScene != ESceneType.None)
                await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());

            isStarted = await runnerManager.StartRunnerAsync(args, destroyCancellationToken);
            if (isStarted == false)
                return;

            RequestSceneTransition(request);
        }

        private void RequestSceneTransition(SceneTransitionData request)
        {
            NetworkRunner runner = AppRegistry.Runner;
            
            if (runner == null)
            {
                Debug.LogError("[SceneTransitionManager] NetworkRunner 가 null");
                return;
            }

            if (AppRegistry.SceneAddressTable == null ||
                AppRegistry.SceneAddressTable.TryGetAddress(request.nextScene, out string loadSceneAddress) == false)
            {
                Debug.LogError($"[SceneTransitionManager] {request.nextScene}에 맞는 Scene Address 가 없음");
                return;
            }

            if (runner.IsSceneAuthority == false)
                return;

            SceneRef sceneRef = runner.SceneManager.GetSceneRef(loadSceneAddress);
            if (sceneRef.IsValid == false)
            {
                Debug.LogError($"[SceneTransitionManager] {loadSceneAddress}의 SceneRef 를 찾지 못함 (Addressable 등록과 FusionScenes 라벨 확인)");
                return;
            }

            LoadSceneAsync(runner, sceneRef).Forget();
        }

        private async UniTaskVoid LoadSceneAsync(NetworkRunner runner, SceneRef sceneRef)
        {
            await loadingCanvasManager.FadeInAsync(destroyCancellationToken);
            await runner.LoadScene(sceneRef, LoadSceneMode.Additive, setActiveOnLoad: true);
        }

        private async UniTaskVoid RunWorldLoadedAsync()
        {
            UniTask[] worldInitTasks = new UniTask[worldLoadedHandlers.Count];
            
            for (int i = 0; i < worldLoadedHandlers.Count; i++)
                worldInitTasks[i] = worldLoadedHandlers[i].Invoke();

            worldLoadedHandlers.Clear();
            
            await UniTask.WhenAll(worldInitTasks);
            await loadingCanvasManager.FadeOutAsync(destroyCancellationToken);
            isTransitioning = false;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        #region 테스트: . 키로 Single <-> 세션(Host 또는 Client) 전환
        private void Update()
        {
            if (Keyboard.current == null || Keyboard.current.periodKey.wasPressedThisFrame == false)
                return;

            SwitchTestSession();
        }

        private void SwitchTestSession()
        {
            NetworkRunner runner = AppRegistry.Runner;
            SceneTransitionData request;
            StartGameArgs args;

            // 전환 중에는 Runner가 비어 있다.
            if (runner == null)
                return;

            if (runner.GameMode == GameMode.Single)
            {
                // request = new SceneTransitionData(ESessionEntryTicket.HostSession, ESceneType.Hub, ESceneType.Hub);
                request = new SceneTransitionData(ESceneType.Hub, ESceneType.Hub);
                args = new StartGameArgs
                {
                    GameMode = GameMode.AutoHostOrClient,
                    SessionName = $"Session Test - {GameMode.AutoHostOrClient}"
                };
            }
            else
            {
                request = new SceneTransitionData(ESceneType.Hub, ESceneType.Hub);
                args = new StartGameArgs { GameMode = GameMode.Single };
            }

            SwitchSessionAsync(request, args).Forget();
        }
        #endregion
#endif

        private void Awake()
        {
            AppRegistry.Register(this);

            // 로딩 씬은 Runner 시작 전에 로드되므로, 여기서 등록하면 첫 Runner부터 콜백을 받는다.
            AppRegistry.NetworkRunnerManager.AddPersistentCallbacks(this);
        }

        private void OnDestroy()
        {
            AppRegistry.Unregister(this);

            // 앱 종료 때는 NetworkRunnerManager가 먼저 파괴되었을 수 있다.
            if (AppRegistry.NetworkRunnerManager != null)
                AppRegistry.NetworkRunnerManager.RemovePersistentCallbacks(this);
        }
    }
}
