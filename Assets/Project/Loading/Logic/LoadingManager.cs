using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Loading
{
    public class LoadingManager : MonoBehaviour, IGlobalInstance
    {
        [Tooltip("World 전환 시 화면을 가리는 패널")]
        [SerializeField] private LoadingPanel loadingPanel;

        private SceneRef currentWorldSceneRef = SceneRef.None;
        private GameObject currentWorldObject;
        private IWorldMode currentWorld;
        private bool isChanging;

        // ExitWorldAsync가 시작되어 EnterWorldAsync를 기다리는 중인가. (화면이 가려진 상태)
        public bool IsWorldExited { get; private set; }

        // 지금 ExitWorldAsync를 시작할 수 있는가.
        public bool CanExitWorld { get => isChanging == false && IsWorldExited == false; }

        // target World로 전환한다. (나가기 → 들어가기를 한 번에)
        // 사이에 할 일(Runner 전환 등)이 있으면 ExitWorldAsync와 EnterWorldAsync를 직접 나눠 부른다.
        public async UniTask<bool> ChangeWorldAsync(WorldEntry target, CancellationToken ct, ENetworkEntry netEntry)
        {
            if (await ExitWorldAsync(ct) == false)
                return false;

            return await EnterWorldAsync(target, ct, netEntry);
        }

        // 1. 화면을 가리고 현재 World를 정리한다. 끝나도 화면은 가려진 채로 EnterWorldAsync를 기다린다.
        //    부른 쪽은 반드시 EnterWorldAsync를 불러야 한다. (도중에 예외가 나도 IsWorldExited면 다시 들어갈 수 있다)
        public async UniTask<bool> ExitWorldAsync(CancellationToken ct)
        {
            NetworkRunner runner;
            IWorldMode exitingWorld;
            SceneRef exitingSceneRef;

            if (CanExitWorld == false)
            {
                Debug.LogError("[LoadingManager] 이미 World 전환 중이거나 EnterWorldAsync를 기다리는 중입니다. 요청 무시", this);
                return false;
            }

            runner = Global.Runner;
            if (runner == null)
            {
                Debug.LogError("[LoadingManager] 실행 중인 NetworkRunner가 없습니다.", this);
                return false;
            }

            // 여기서부터 나가기가 시작된 것으로 본다. 상태를 먼저 비워 두어, 도중에 예외가 나도 다시 들어갈 수 있게 한다.
            exitingWorld = currentWorld;
            exitingSceneRef = currentWorldSceneRef;
            currentWorld = null;
            currentWorldSceneRef = SceneRef.None;
            IsWorldExited = true;

            isChanging = true;
            try
            {
                await FadeOutAsync(ct);

                if (exitingWorld != null)
                {
                    Global.Unregister(exitingWorld.Context);
                    await exitingWorld.ExitAsync(ct);
                }

                ReleaseCurrentWorldObject();

                // 이 씬을 로드한 Runner(전환 전 Runner)로 언로드한다.
                if (exitingSceneRef != SceneRef.None)
                    await runner.UnloadScene(exitingSceneRef);

                return true;
            }
            finally
            {
                isChanging = false;
            }
        }

        // 2. 화면이 가려진 상태에서 target World로 들어간다. ExitWorldAsync 다음에만 부를 수 있다.
        //    World는 지금 실행 중인 Runner(Global.Runner)로 로드된다.
        public async UniTask<bool> EnterWorldAsync(WorldEntry target, CancellationToken ct, ENetworkEntry netEntry)
        {
            NetworkRunner runner;

            if (isChanging || IsWorldExited == false)
            {
                Debug.LogError($"[LoadingManager] EnterWorldAsync는 ExitWorldAsync 다음에만 부를 수 있습니다. 요청 무시: {target.worldType}", this);
                return false;
            }

            runner = Global.Runner;
            if (runner == null)
            {
                Debug.LogError("[LoadingManager] 실행 중인 NetworkRunner가 없습니다.", this);
                return false;
            }

            // 들어가기는 한 번만 시도한다. 도중에 실패하면 다시 ExitWorldAsync부터 시작해 남은 것을 정리한다.
            IsWorldExited = false;

            isChanging = true;
            try
            {
                // 3. 목표 World의 맵 씬 로드
                SceneRef sceneRef = await Global.Get<NetworkManager>().GetSceneRefAsync(target.worldSceneAddress);
                if (sceneRef == SceneRef.None)
                {
                    Debug.LogError($"[LoadingManager] World 씬을 찾을 수 없습니다: {target.worldSceneAddress} ('FusionScenes' 라벨 확인)", this);
                    return false;
                }

                ct.ThrowIfCancellationRequested();
                await runner.LoadScene(sceneRef, LoadSceneMode.Additive, setActiveOnLoad: true);
                currentWorldSceneRef = sceneRef;

                // 4. World Mode 프리팹 생성 → World 받기 (활성 씬인 맵 씬 안에 생성된다)
                IWorldMode world = await CreateWorldAsync(target);
                if (world == null)
                    return false;

                // 5. World Catalog 로드 (World를 만든 WorldEntry의 주소를 그대로 넘긴다)
                await world.LoadWorldCatalogAsync(target.worldCatalogAddress, ct);

                // 6. World 초기화
                if (await world.InitializeAsync(ct, netEntry) == false)
                {
                    Debug.LogError($"[LoadingManager] {world.WorldModeName} 초기화 실패", this);
                    return false;
                }

                currentWorld = world;
                Global.Register(world.Context);

                // 7. 페이드 인과 World의 페이드 인 작업(주로 연출)을 함께 시작하고, 둘 다 끝나면 반환한다.
                await UniTask.WhenAll(FadeInAsync(ct), world.OnFadeInAsync(ct));

                // 8. 진입 완료 알림 (입력 켜기 등)
                world.OnEntered();
                return true;
            }
            finally
            {
                isChanging = false;
            }
        }

        private async UniTask<IWorldMode> CreateWorldAsync(WorldEntry target)
        {
            GameObject worldObject;
            try
            {
                worldObject = await Addressables.InstantiateAsync(target.worldModeAddress).Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[LoadingManager] World Mode 프리팹 생성 실패: {target.worldModeAddress} ({e.Message})", this);
                return null;
            }

            if (worldObject == null)
            {
                Debug.LogError($"[LoadingManager] World Mode 프리팹 생성 실패: {target.worldModeAddress} (Addressable 등록과 주소 확인)", this);
                return null;
            }

            if (worldObject.TryGetComponent(out IWorldMode world) == false)
            {
                Debug.LogError($"[LoadingManager] World Mode 프리팹에 IWorldMode가 없습니다: {target.worldModeAddress}", this);
                Addressables.ReleaseInstance(worldObject);
                return null;
            }

            currentWorldObject = worldObject;
            return world;
        }

        private void ReleaseCurrentWorldObject()
        {
            if (currentWorldObject != null)
                Addressables.ReleaseInstance(currentWorldObject);

            currentWorldObject = null;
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
            if (currentWorld != null)
                Global.Unregister(currentWorld.Context);

            Global.Unregister(this);
        }
    }
}
