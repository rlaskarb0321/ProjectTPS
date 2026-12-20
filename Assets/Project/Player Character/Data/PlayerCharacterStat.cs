using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Character
{
    [CreateAssetMenu(
        fileName = "CharacterStat",
        menuName = "ProjectTPS/Data/Character Stat")]
    public class PlayerCharacterStat : AddressableData
    {
        public float walkSpeed;
        public float runSpeed;
        public float sprintSpeed;
        public float aimLocoSpeed;
    }
}
