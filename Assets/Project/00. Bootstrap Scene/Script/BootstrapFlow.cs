using Cysharp.Threading.Tasks;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootstrapFlow : MonoBehaviour
    {
#region Quick Test
        [Header("For Quick Test")]
        [Tooltip("Quick Test가 켜져 있을 때 흐름을 넘겨받을 진입부")]
        [SerializeField] private BootstrapEntry quickTestEntry;
#endregion
        private async UniTaskVoid Start()
        {
            if (QuickTestSettings.IsTest == true)
            {
                await RunQuickTestAsync();
                return;
            }

            await RunNormalAsync();
        }

        private UniTask RunNormalAsync()
        {
            Debug.Log("[BootstrapFlow] 정상 스텝은 아직 구현되지 않았습니다.");
            return UniTask.CompletedTask;
        }

#region Quick Test
        private UniTask RunQuickTestAsync()
        {
            if (quickTestEntry == null)
            {
                Debug.LogError("[BootstrapFlow] Quick Test Entry가 지정되지 않았습니다.", this);
                return UniTask.CompletedTask;
            }

            return quickTestEntry.RunAsync(destroyCancellationToken);
        }
#endregion
    }
}
