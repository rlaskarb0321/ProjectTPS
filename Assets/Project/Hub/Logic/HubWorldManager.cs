using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using ProjectTPS.Loading;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class HubWorldManager : MonoBehaviour, IWorldMode
    {
        [SerializeField] private HubWorldInitializerBase[] initializers;
        
        public string WorldModeName { get => "Hub World"; }

        private void Awake()
        {
            Global.Get<LoadingManager>().RegisterWorld(this);
        }

        public async UniTask<bool> InitializeAsync(CancellationToken ct)
        {
            for (int i = 0; i < initializers.Length; i++)
            {
                HubWorldInitializerBase initializer = initializers[i];
                if (initializer == null)
                {
                    Debug.LogError($"[HubWorldManager] Initializers[{i}]가 비어 있습니다.", this);
                    return false;
                }

                if (await initializer.InitializeAsync(ct) == false)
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
        }
    }
}
