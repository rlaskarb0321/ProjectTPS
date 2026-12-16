namespace ProjectTPS.Core
{
    // WorldContext에 등록될 수 있는 것 (World 범위에서 공유되는 대상).
    // 비교: IGlobalInstance는 Global에 등록되는 것, IWorldContext는 Global에 올라가는 World 저장소 자체.
    public interface IWorldInstance
    {
    }
}
