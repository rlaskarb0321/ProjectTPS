using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ProjectTPS.Hub
{
    public class HubWorldManager : MonoBehaviour, IWorldMode
    {
        [SerializeField] private HubWorldInitializerBase[] initializers;

        private AsyncOperationHandle<HubWorldCatalog> worldCatalogHandle;

        public string WorldModeName { get => "Hub World"; }
        public HubWorldCatalog WorldCatalog { get; private set; }
        public WorldContext Context { get; } = new();

        public async UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            if (WorldCatalog == null)
            {
                Debug.LogError("[HubWorldManager] Hub World Catalog가 로드되지 않았습니다.", this);
                return false;
            }

            for (int i = 0; i < initializers.Length; i++)
            {
                HubWorldInitializerBase initializer = initializers[i];
                if (initializer == null)
                {
                    Debug.LogError($"[HubWorldManager] Initializers[{i}]가 비어 있습니다.", this);
                    return false;
                }

                if (await initializer.InitializeAsync(WorldCatalog, Context, ct) == false)
                {
                    Debug.LogError($"[HubWorldManager] {initializer.GetType().Name} 초기화 실패", initializer);
                    return false;
                }
            }

            return true;
        }

        public async UniTask ExitAsync(CancellationToken ct)
        {
            for (int i = initializers.Length - 1; i >= 0; i--)
            {
                HubWorldInitializerBase initializer = initializers[i];
                if (initializer != null)
                    await initializer.ExitAsync(ct);
            }

            Context.Clear();
            ReleaseWorldCatalog();
        }

        public async UniTask LoadWorldCatalogAsync(string worldCatalogAddress, CancellationToken ct)
        {
            if (WorldCatalog != null)
                return;

            try
            {
                worldCatalogHandle = Addressables.LoadAssetAsync<HubWorldCatalog>(worldCatalogAddress);
                await worldCatalogHandle.Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[HubWorldManager] Hub World Catalog 로드 실패: {worldCatalogAddress} ({e.Message})", this);
                ReleaseWorldCatalog();
                return;
            }

            if (worldCatalogHandle.Status != AsyncOperationStatus.Succeeded || worldCatalogHandle.Result == null)
            {
                Debug.LogError($"[HubWorldManager] Hub World Catalog 로드 실패: {worldCatalogAddress} (Addressable 등록과 주소 확인)", this);
                ReleaseWorldCatalog();
                return;
            }

            ct.ThrowIfCancellationRequested();
            WorldCatalog = worldCatalogHandle.Result;
        }

        private void ReleaseWorldCatalog()
        {
            WorldCatalog = null;

            if (worldCatalogHandle.IsValid())
                Addressables.Release(worldCatalogHandle);

            worldCatalogHandle = default;
        }

        // ExitAsync 없이 파괴되는 경우(예: Play 종료)에도 해제되도록 한다.
        private void OnDestroy()
        {
            ReleaseWorldCatalog();
        }
    }
}
