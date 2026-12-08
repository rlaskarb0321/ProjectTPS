using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class AddressableLoader : BootstrapComponent
    {
        [SerializeField] private AddressableRef[] addressableRefs;
        
        public override UniTask BootstrapAsync(CancellationToken ct)
        {
            throw new System.NotImplementedException();
        }
    }
}
