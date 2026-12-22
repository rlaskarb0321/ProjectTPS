using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Bootstrap
{
    public class LoadingSceneLoader : BootstrapParticipantBase
    {
        [SerializeField] private string loadingSceneAddress;

        public override async UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            AsyncOperationHandle<SceneInstance> handle;

            handle = Addressables.LoadSceneAsync(loadingSceneAddress, LoadSceneMode.Additive, activateOnLoad: true);
            await handle.Task;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[LoadingSceneLoader] 로딩 씬 로드 실패: {loadingSceneAddress} (Addressable 등록과 주소 확인)");
                return false;
            }

            ct.ThrowIfCancellationRequested();
            return true;
        }
    }
}
