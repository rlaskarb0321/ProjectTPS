using System;
using Cysharp.Threading.Tasks;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class HubWorldManager : MonoBehaviour
    {
        [SerializeField] private HubWorldInitializerBase[] initializers;

        private void Awake()
        {
            AppRegistry.SceneTransitionManager.OnWorldLoaded += InitHubWorldAsync;
        }

        private async UniTask InitHubWorldAsync()
        {
            if (initializers == null || initializers.Length == 0)
            {
                Debug.Log("Initializer 가 null 혹은 길이가 0");
                return;
            }
            
            for (int i = 0; i < initializers.Length; i++)
            {
                HubWorldInitializerBase hubInitializer = initializers[i];
                if (hubInitializer == null)
                {
                    Debug.LogError($"[InitHubWorld] {i}번 Initializer 가 null");
                    return;
                }
                
                await hubInitializer.InitializeAsync();
            }
            
            Debug.Log($"Init Hub World");
        }
    }
}