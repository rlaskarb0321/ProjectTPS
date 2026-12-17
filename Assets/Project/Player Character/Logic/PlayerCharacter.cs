using Fusion;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Character
{
    public class PlayerCharacter : NetworkBehaviour, IWorldInstance
    {
        [SerializeField] private Transform camTarget;

        public PlayerCharacterStat Stat { get; private set; }
        public Transform CamTarget => camTarget;

        public void SetStat(PlayerCharacterStat stat)
        {
            Stat = stat;
        }
    }
}
