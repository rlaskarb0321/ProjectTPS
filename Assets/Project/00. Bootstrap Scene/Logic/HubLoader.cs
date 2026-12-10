using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Bootstrap
{
    public class HubLoader : BootstrapFlow
    {
        public override async UniTask<bool> RunAsync(CancellationToken ct, BootstrapAddressableData data = null)
        {
            if (data == null)
            {
                Debug.LogError("[HubLoader] Bootstrap Addressable Data를 전달받지 못했습니다. BootstrapFlowManager에 지정됐는지 확인하세요.", this);
                return false;
            }

            NetworkRunner runner = Global.Runner;
            if (runner == null)
            {
                Debug.LogError("[HubLoader] 실행 중인 NetworkRunner가 없습니다. NetworkManager 단계가 먼저 실행돼야 합니다.", this);
                return false;
            }

            string address = data.HubSceneAddress;
            SceneRef hubSceneRef = await Global.Get<NetworkManager>().GetSceneRefAsync(address);
            if (hubSceneRef == SceneRef.None)
            {
                Debug.LogError($"[HubLoader] Hub 씬을 찾을 수 없습니다: {address} ('FusionScenes' 라벨 확인)", this);
                return false;
            }

            ct.ThrowIfCancellationRequested();

            try
            {
                await runner.LoadScene(hubSceneRef, LoadSceneMode.Additive, setActiveOnLoad: true);
            }
            catch (Exception e)
            {
                Debug.LogError($"[HubLoader] Hub 씬 로드 실패: {e.Message}", this);
                return false;
            }

            return true;
        }
    }
}
