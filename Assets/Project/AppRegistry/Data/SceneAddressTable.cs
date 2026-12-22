using ProjectTPS.Loading;
using UnityEngine;

namespace ProjectTPS.Registry
{
    [CreateAssetMenu(
        fileName = "SceneAdressTable",
        menuName = "ProjectTPS/Data/Scene Address Table")]
    public class SceneAddressTable : ScriptableObject, IAppInstance
    {
        [SerializeField] private SceneAdress[] sceneAddresses;

        // sceneType의 Addressable 주소를 찾는다. 등록되어 있지 않으면 false.
        public bool TryGetAddress(ESceneType sceneType, out string address)
        {
            for (int i = 0; i < sceneAddresses.Length; i++)
            {
                if (sceneAddresses[i].sceneType == sceneType)
                {
                    address = sceneAddresses[i].address;
                    return true;
                }
            }

            address = null;
            return false;
        }
    }

    [System.Serializable]
    public class SceneAdress
    {
        public ESceneType sceneType;
        public string address;
    }
}
