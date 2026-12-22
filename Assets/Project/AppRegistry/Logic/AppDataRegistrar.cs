using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Bootstrap;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ProjectTPS.Registry
{
    // ScriptableObject 데이터는 Awake가 없어 스스로 등록할 수 없으므로, Bootstrap 때 Addressables로 불러와 AppRegistry에 등록한다.
    public class AppDataRegistrar : BootstrapParticipantBase
    {
        [SerializeField] private string sceneAddressTableAddress;

        private AsyncOperationHandle<SceneAddressTable> sceneAddressTableHandle;

        public override async UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            sceneAddressTableHandle = Addressables.LoadAssetAsync<SceneAddressTable>(sceneAddressTableAddress);
            await sceneAddressTableHandle.Task;

            if (sceneAddressTableHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[AppDataRegistrar] SceneAddressTable 로드 실패: {sceneAddressTableAddress} (Addressable 등록과 주소 확인)", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();

            AppRegistry.Register(sceneAddressTableHandle.Result);
            return true;
        }

        private void OnDestroy()
        {
            if (sceneAddressTableHandle.IsValid() == false)
                return;

            AppRegistry.Unregister(sceneAddressTableHandle.Result);
            sceneAddressTableHandle.Release();
        }
    }
}
