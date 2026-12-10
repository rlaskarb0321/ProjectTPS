using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootstrapFlowManager : MonoBehaviour
    {
        [Tooltip("각 단계에 전달할 Bootstrap 데이터")]
        [SerializeField] private BootstrapAddressableData addressableData;

        [Tooltip("순서대로 실행할 단계.")]
        [SerializeField] private BootstrapFlow[] flows;

        private async UniTaskVoid Start()
        {
            for (int i = 0; i < flows.Length; i++)
            {
                BootstrapFlow flow = flows[i];
                if (flow == null)
                {
                    Debug.LogError($"[BootstrapFlowManager] Flows[{i}]가 비어 있습니다. 흐름을 중단합니다.", this);
                    return;
                }

                bool succeeded = await flow.RunAsync(destroyCancellationToken, addressableData);
                if (succeeded == false)
                {
                    Debug.LogError($"[BootstrapFlowManager] {flow.GetType().Name} 단계가 실패해 흐름을 중단합니다.", flow);
                    return;
                }
            }
        }
    }
}
