using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootstrapFlowManager : MonoBehaviour
    {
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

                bool succeeded = await flow.RunAsync(destroyCancellationToken);
                if (succeeded == false)
                {
                    Debug.LogError($"[BootstrapFlowManager] {flow.GetType().Name} 단계가 실패해 흐름을 중단합니다.", flow);
                    return;
                }
            }
        }
    }
}
