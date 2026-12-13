using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Bootstrap;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ProjectTPS.Core
{
    public class SceneCatalogHolder : BootstrapFlow, IGlobalInstance
    {
        [Tooltip("Scene Catalog의 Addressable 주소")]
        [SerializeField] private string sceneCatalogAddress;

        private AsyncOperationHandle<SceneCatalog> handle;

        public SceneCatalog Catalog { get; private set; }

        public override async UniTask<bool> RunAsync(CancellationToken ct)
        {
            if (Catalog != null)
            {
                Debug.LogError("[SceneCatalogHolder] Scene Catalog가 이미 로드되어 있습니다.", this);
                return false;
            }

            try
            {
                handle = Addressables.LoadAssetAsync<SceneCatalog>(sceneCatalogAddress);
                await handle.Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneCatalogHolder] Scene Catalog 로드 실패: {sceneCatalogAddress} ({e.Message})", this);
                return false;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                Debug.LogError($"[SceneCatalogHolder] Scene Catalog 로드 실패: {sceneCatalogAddress} (Addressable 등록과 주소 확인)", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();

            Catalog = handle.Result;
            Global.Register(this);
            return true;
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
            Catalog = null;

            if (handle.IsValid())
                Addressables.Release(handle);
        }
    }
}
