using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Bootstrap;
using UnityEngine;

namespace ProjectTPS.Test
{
    // Quick Test 전용 진입부. ModuleCatalog에서 테스트할 모듈 조합을 고른다.
    public class QuickTestEntry : BootstrapEntry
    {
        [SerializeField] private ModuleCatalog moduleCatalog;

        public override async UniTask RunAsync(CancellationToken ct)
        {
            if (moduleCatalog == null)
            {
                Debug.LogError("[QuickTestEntry] Module Catalog가 지정되지 않았습니다.", this);
                return;
            }

            ModuleSelection selection = await QuickTestModuleSelector.SelectAsync(moduleCatalog, ct);
            Debug.Log($"[QuickTestEntry] Quick Test 선택: {selection}");
        }
    }
}
