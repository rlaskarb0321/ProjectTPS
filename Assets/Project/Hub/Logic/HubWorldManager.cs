using System;
using System.Collections.Generic;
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

        public async UniTask<bool> InitializeAsync(CancellationToken ct, ENetworkEntry netEntry)
        {
            if (WorldCatalog == null)
            {
                Debug.LogError("[HubWorldManager] Hub World Catalog가 로드되지 않았습니다.", this);
                return false;
            }

            int i = 0;

            try
            {
                for (i = 0; i < initializers.Length; i++)
                {
                    HubWorldInitializerBase initializer = initializers[i];
                    if (initializer == null)
                    {
                        Debug.LogError($"[HubWorldManager] Initializers[{i}]가 비어 있습니다.", this);
                        await RollbackAsync(i - 1);
                        return false;
                    }

                    if (await initializer.InitializeAsync(WorldCatalog, Context, netEntry, ct) == false)
                    {
                        Debug.LogError($"[HubWorldManager] {initializer.GetType().Name} 초기화 실패", initializer);
                        await RollbackAsync(i);
                        return false;
                    }
                }
            }
            catch
            {
                // 취소나 예외로 중단돼도 그때까지 만든 것을 되돌린 뒤 그대로 던진다.
                await RollbackAsync(Mathf.Min(i, initializers.Length - 1));
                throw;
            }

            return true;
        }

        private async UniTask RollbackAsync(int lastIndex)
        {
            for (int i = lastIndex; i >= 0; i--)
            {
                HubWorldInitializerBase initializer = initializers[i];
                if (initializer != null)
                    await initializer.ExitAsync(CancellationToken.None);
            }

            Context.Clear();
        }

        // 모든 Initializer의 OnFadeInAsync를 동시에 시작하고, 전부 끝나면 반환한다.
        public UniTask OnFadeInAsync(CancellationToken ct)
        {
            List<UniTask> tasks = new List<UniTask>(initializers.Length);

            foreach (HubWorldInitializerBase initializer in initializers)
            {
                if (initializer != null)
                    tasks.Add(initializer.OnFadeInAsync(ct));
            }

            return UniTask.WhenAll(tasks);
        }

        public void OnEntered()
        {
            foreach (HubWorldInitializerBase initializer in initializers)
            {
                if (initializer != null)
                    initializer.OnEntered();
            }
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
