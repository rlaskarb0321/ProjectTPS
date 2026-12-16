namespace ProjectTPS.Core
{
    // Global에 등록되지만 게임 전체가 아니라 현재 World 범위에서만 유효한 것.
    // World가 바뀔 때마다 LoadingManager가 교체해서 등록한다.
    public interface IWorldContext : IGlobalInstance
    {
    }
}
