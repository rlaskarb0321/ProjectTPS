using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Bootstrap
{
    public class LoadingSceneLoader : BootstrapFlow
    {
        public override async UniTask<bool> RunAsync(CancellationToken ct, BootstrapAddressableData data = null)
        {
            if (data == null)
            {
                Debug.LogError("[LoadingSceneLoader] Bootstrap Addressable Data를 전달받지 못했습니다. BootstrapFlowManager에 지정됐는지 확인하세요.", this);
                return false;
            }

            string address = data.LoadingSceneAddress;
            if (string.IsNullOrEmpty(address))
            {
                Debug.LogError("[LoadingSceneLoader] Loading 씬 주소가 비어 있습니다.", this);
                return false;
            }

            AsyncOperationHandle<SceneInstance> handle;
            try
            {
                handle = Addressables.LoadSceneAsync(address, LoadSceneMode.Additive);
                await handle.Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[LoadingSceneLoader] Loading 씬 로드 실패: {address} ({e.Message})", this);
                return false;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[LoadingSceneLoader] Loading 씬 로드 실패: {address} ({handle.OperationException?.Message})", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();
            return true;
        }
    }
}
