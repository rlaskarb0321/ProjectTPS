using System;
using UnityEngine;

namespace ProjectTPS.Core
{
    [CreateAssetMenu(
        fileName = "Character Catalog",
        menuName = "ProjectTPS/Data/Character Catalog")]
    public class CharacterCatalog : AddressableData
    {
        [SerializeField] private CharacterEntry[] characters;

        public bool TryGetCharacter(ECharacterType characterType, out CharacterEntry entry)
        {
            foreach (CharacterEntry character in characters)
            {
                if (character.characterType == characterType)
                {
                    entry = character;
                    return true;
                }
            }

            entry = default;
            return false;
        }
    }

    [Serializable]
    public struct CharacterEntry
    {
        public ECharacterType characterType;        // 캐릭터 코드
        public string prefabAddress;                // 캐릭터 프리팹의 Addressable 주소
        public string statAddress;                  // 캐릭터의 스탯 Addressable 주소
        public string camRigAddress;                // 캐릭터의 상황별 Camera 위치 Addressable 주소
    }

    public enum ECharacterType
    {
        BlueBot,
        RedBot,
    }
}
