using System.Collections.Generic;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class AddressableRef : ScriptableObject
    {
        [SerializeField] private string[] playerPrefabAddresses;

        public IReadOnlyList<string> PlayerPrefabAddress => playerPrefabAddresses;
    }
}