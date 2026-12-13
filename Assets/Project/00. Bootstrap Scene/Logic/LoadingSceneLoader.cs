using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Bootstrap
{
    public class LoadingSceneLoader : BootstrapFlow
    {
        public override async UniTask<bool> RunAsync(CancellationToken ct)
        {
            string loadingSceneAddress = Global.LoadingSceneAddress;
            if (string.IsNullOrEmpty(loadingSceneAddress))
            {
                Debug.LogError("[LoadingSceneLoader] Loading 씬 주소가 비어 있습니다.", this);
                return false;
            }

            AsyncOperationHandle<SceneInstance> handle;
            try
            {
                handle = Addressables.LoadSceneAsync(loadingSceneAddress, LoadSceneMode.Additive);
                await handle.Task;
            }
            catch (Exception e)
            {
                Debug.LogError($"[LoadingSceneLoader] Loading 씬 로드 실패: {loadingSceneAddress} ({e.Message})", this);
                return false;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[LoadingSceneLoader] Loading 씬 로드 실패: {loadingSceneAddress} ({handle.OperationException?.Message})", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();
            return true;
        }
    }
}
