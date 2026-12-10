using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Loading
{
    public class LoadingManager : MonoBehaviour, IGlobalInstance
    {
        [SerializeField] private string currentWorld;
        [SerializeField] private string nextWorld;
        
        private void Awake()
        {
            Global.Register(this);
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
        }
    }
}
