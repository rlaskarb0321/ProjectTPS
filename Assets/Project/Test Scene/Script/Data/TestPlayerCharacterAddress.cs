using UnityEngine;
using ProjectTPS.Core;

namespace ProjectTPS.TestPlayerCharacter
{
    [CreateAssetMenu(
        fileName = "Test Player Character Address",
        menuName = "ProjectTPS/Test/Player Character Address")]
    public class TestPlayerCharacterAddress : AddressableRef
    {
        public string[] playerPrefabAddresses;
    }
}