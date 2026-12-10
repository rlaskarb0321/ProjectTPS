using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    [CreateAssetMenu(
        fileName = "Bootstrap Addressable Data",
        menuName = "ProjectTPS/Data/Bootstrap Addressable Data")]
    public class BootstrapAddressableData : AddressableData
    {
        [SerializeField] private string loadingSceneAddress;
        [SerializeField] private string hubSceneAddress;

        public string LoadingSceneAddress => loadingSceneAddress;
        public string HubSceneAddress => hubSceneAddress;
    }
}