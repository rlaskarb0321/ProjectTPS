using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Loading
{
    public class LoadingManager : MonoBehaviour, IGlobalInstance
    {
        [Tooltip("현재 World 이름")]
        [SerializeField] private string currentWorld;

        [Tooltip("전환 중인 목표 World 주소")]
        [SerializeField] private string nextWorld;

        [Tooltip("World 전환 시 화면을 가리는 패널")]
        [SerializeField] private LoadingPanel loadingPanel;

        private IWorldMode pendingWorld;
        private SceneRef currentWorldSceneRef = SceneRef.None;

        public IWorldMode CurrentWorld { get; private set; }
        public bool IsChanging { get; private set; }

        public void RegisterWorld(IWorldMode world)
        {
            if (pendingWorld != null)
            {
                Debug.LogError($"[LoadingManager] 이미 등록 대기 중인 World가 있습니다: {pendingWorld.WorldModeName}. {world.WorldModeName} 등록을 무시합니다.", this);
                return;
            }

            pendingWorld = world;
        }

        public async UniTask<bool> ChangeWorldAsync(string worldAddress, CancellationToken ct)
        {
            if (IsChanging)
            {
                Debug.LogError($"[LoadingManager] 이미 World 전환 중입니다. 요청 무시: {worldAddress}", this);
                return false;
            }

            NetworkRunner runner = Global.Runner;
            if (runner == null)
            {
                Debug.LogError("[LoadingManager] 실행 중인 NetworkRunner가 없습니다.", this);
                return false;
            }

            IsChanging = true;
            nextWorld = worldAddress;
            try
            {
                await FadeOutAsync(ct);

                // 1. 이전 World 정리
                if (CurrentWorld != null)
                {
                    await CurrentWorld.ExitAsync(ct);
                    await runner.UnloadScene(currentWorldSceneRef);

                    CurrentWorld = null;
                    currentWorldSceneRef = SceneRef.None;
                    currentWorld = string.Empty;
                }

                // 2. 목표 World 로드
                SceneRef sceneRef = await Global.Get<NetworkManager>().GetSceneRefAsync(worldAddress);
                if (sceneRef == SceneRef.None)
                {
                    Debug.LogError($"[LoadingManager] World 씬을 찾을 수 없습니다: {worldAddress} ('FusionScenes' 라벨 확인)", this);
                    return false;
                }

                ct.ThrowIfCancellationRequested();
                pendingWorld = null;
                await runner.LoadScene(sceneRef, LoadSceneMode.Additive, setActiveOnLoad: true);

                // 3. 등록된 World 받기
                IWorldMode world = pendingWorld;
                pendingWorld = null;
                if (world == null)
                {
                    Debug.LogError($"[LoadingManager] World 씬에 IWorldMode가 없습니다 (Awake에서 RegisterWorld 확인): {worldAddress}", this);
                    return false;
                }

                // 4. World 초기화.
                if (await world.InitializeAsync(ct) == false)
                {
                    Debug.LogError($"[LoadingManager] {world.WorldModeName} 초기화 실패", this);
                    return false;
                }

                CurrentWorld = world;
                currentWorldSceneRef = sceneRef;
                currentWorld = world.WorldModeName;

                await FadeInAsync(ct);
                return true;
            }
            finally
            {
                IsChanging = false;
                nextWorld = string.Empty;
            }
        }

        private UniTask FadeOutAsync(CancellationToken ct)
        {
            return loadingPanel.FadeOutAsync(ct);
        }

        private UniTask FadeInAsync(CancellationToken ct)
        {
            return loadingPanel.FadeInAsync(ct);
        }

        private void Awake()
        {
            if (loadingPanel == null)
                Debug.LogError("[LoadingManager] Loading Panel이 지정되지 않았습니다.", this);

            Global.Register(this);
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
        }
    }
}
