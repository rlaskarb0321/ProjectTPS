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

        // target World로 전환한다.
        // onWorldExited: 이전 World를 모두 정리한 뒤, 새 World를 로드하기 전에 실행할 작업 (예: Runner 전환).
        //                화면이 가려진 상태에서 실행되고, 새 World는 그 작업이 끝난 시점의 Runner로 로드된다.
        public async UniTask<bool> ChangeWorldAsync(WorldEntry target, CancellationToken ct, ENetworkEntry netEntry,
            Func<CancellationToken, UniTask> onWorldExited = null)
        {
            NetworkRunner runner;

            if (isChanging)
            {
                Debug.LogError($"[LoadingManager] 이미 World 전환 중입니다. 요청 무시: {target.worldType}", this);
                return false;
            }

            runner = Global.Runner;
            if (runner == null)
            {
                Debug.LogError("[LoadingManager] 실행 중인 NetworkRunner가 없습니다.", this);
                return false;
            }

            isChanging = true;
            try
            {
                await FadeOutAsync(ct);

                if (currentWorld != null)
                {
                    Global.Unregister(currentWorld.Context);
                    await currentWorld.ExitAsync(ct);
                }

                ReleaseCurrentWorldObject();

                if (currentWorldSceneRef != SceneRef.None)
                    await runner.UnloadScene(currentWorldSceneRef);

                currentWorld = null;
                currentWorldSceneRef = SceneRef.None;

                // 2. World 사이 작업 (Runner 전환 등). 끝나면 Runner가 바뀌었을 수 있으니 다시 읽는다.
                if (onWorldExited != null)
                {
                    await onWorldExited(ct);

                    runner = Global.Runner;
                    if (runner == null)
                    {
                        Debug.LogError("[LoadingManager] World 사이 작업 뒤 실행 중인 NetworkRunner가 없습니다.", this);
                        return false;
                    }
                }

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
