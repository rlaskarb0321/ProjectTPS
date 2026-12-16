using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Bootstrap;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ProjectTPS.Core
{
    public class GlobalCatalogHolder : BootstrapFlow, IGlobalInstance
    {
        [Tooltip("Global Catalog의 Addressable 주소")]
        [SerializeField] private string globalCatalogAddress;

        private AsyncOperationHandle<GlobalCatalog> handle;
        private GlobalCatalog catalog;

        public override async UniTask<bool> RunAsync(CancellationToken ct)
        {
            if (catalog != null)
            {
                Debug.LogError("[GlobalCatalogHolder] Global Catalog가 이미 로드되어 있습니다.", this);
                return false;
            }

            try
            {
                handle = Addressables.LoadAssetAsync<GlobalCatalog>(globalCatalogAddress);
                await handle.Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[GlobalCatalogHolder] Global Catalog 로드 실패: {globalCatalogAddress} ({e.Message})", this);
                return false;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                Debug.LogError($"[GlobalCatalogHolder] Global Catalog 로드 실패: {globalCatalogAddress} (Addressable 등록과 주소 확인)", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();

            catalog = handle.Result;
            Global.Register(this);
            return true;
        }

        #region Global Catalog 조회

        public string LoadingSceneAddress => catalog.GetLoadingSceneAddress();

        public bool TryGetWorld(EWorldType worldType, out WorldEntry entry)
        {
            return catalog.TryGetWorld(worldType, out entry);
        }

        #endregion

        #region 하위 Catalog 조회

        public UniTask<(bool Found, CharacterEntry Entry)> TryGetCharacterAsync(ECharacterType characterType)
        {
            return PeekAsync<CharacterCatalog, CharacterEntry>(
                catalog.GetCharacterCatalogAddress(),
                characterCatalog => (characterCatalog.TryGetCharacter(characterType, out CharacterEntry entry), entry));
        }

        // 주소의 Catalog를 잠깐 로드해서 read로 값만 꺼내고 바로 해제한다. (같은 번들이 열려 있으면 에셋은 UnloadUnusedAssets 전까지 메모리에 남을 수 있다)
        private async UniTask<(bool Found, TResult Result)> PeekAsync<TCatalog, TResult>
        (
            string address, 
            Func<TCatalog, (bool Found, TResult Result)> read
        ) where TCatalog : ScriptableObject
        {
            string catalogName = typeof(TCatalog).Name;
            AsyncOperationHandle<TCatalog> peekHandle = default;
            try
            {
                peekHandle = Addressables.LoadAssetAsync<TCatalog>(address);
                TCatalog catalog = await peekHandle.Task;

                if (peekHandle.Status != AsyncOperationStatus.Succeeded || catalog == null)
                {
                    Debug.LogError($"[GlobalCatalogHolder] {catalogName} 로드 실패: {address} (Addressable 등록과 주소 확인)", this);
                    return (false, default);
                }

                (bool found, TResult result) = read(catalog);
                if (found == false)
                    Debug.LogError($"[GlobalCatalogHolder] {catalogName}에서 요청한 항목을 찾지 못했습니다.", this);

                return (found, result);
            }
            catch (Exception e)
            {
                Debug.LogError($"[GlobalCatalogHolder] {catalogName} 로드 실패: {address} ({e.Message})", this);
                return (false, default);
            }
            finally
            {
                if (peekHandle.IsValid())
                    Addressables.Release(peekHandle);
            }
        }

        #endregion

        private void OnDestroy()
        {
            Global.Unregister(this);
            catalog = null;

            if (handle.IsValid())
                Addressables.Release(handle);
        }
    }
}
