using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Network;
using ProjectTPS.Registry;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Loading
{
    public class SceneTransitionManager : NetworkCallbacksBase, IAppInstance
    {
        [SerializeField] private LoadingCanvasManager loadingCanvasManager;
        
        private readonly List<Func<UniTask>> worldLoadedHandlers = new();
        private bool isTransitioning;

        public event Func<UniTask> OnWorldLoaded
        {
            add => worldLoadedHandlers.Add(value);
            remove => worldLoadedHandlers.Remove(value);
        }
        
        public void RequestSceneTransition(SceneTransitionData request)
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
            runner.LoadScene(sceneRef, LoadSceneMode.Additive, setActiveOnLoad: true);
        }

        public override void OnSceneLoadDone(NetworkRunner runner)
        {
            // OnWorldLoaded 사용
            RunWorldLoadedAsync().Forget();
        }

        private async UniTaskVoid RunWorldLoadedAsync()
        {
            UniTask[] worldInitTasks;

            if (worldLoadedHandlers.Count == 0)
                return;

            worldInitTasks = new UniTask[worldLoadedHandlers.Count];
            for (int i = 0; i < worldLoadedHandlers.Count; i++)
                worldInitTasks[i] = worldLoadedHandlers[i].Invoke();

            worldLoadedHandlers.Clear();
            
            await UniTask.WhenAll(worldInitTasks);
            await loadingCanvasManager.FadeOutAsync(destroyCancellationToken);
        }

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
