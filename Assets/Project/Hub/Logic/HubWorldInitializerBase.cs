using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public abstract class HubWorldInitializerBase : MonoBehaviour
    {
        public abstract UniTask InitializeAsync();
    }
}
