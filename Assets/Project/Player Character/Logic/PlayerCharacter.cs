using Fusion;
using ProjectTPS.Core;

namespace ProjectTPS.Character
{
    public class PlayerCharacter : NetworkBehaviour, IWorldInstance
    {
        // 캐릭터 스탯. Spawn 직전(onBeforeSpawned)에 Spawn한 쪽이 넣어 준다.
        public PlayerCharacterStat Stat { get; private set; }

        public void SetStat(PlayerCharacterStat stat)
        {
            Stat = stat;
        }
    }
}
