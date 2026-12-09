namespace ProjectTPS.Test
{
    // 이번 실행에서 조합할 모듈. Map은 필수, Character와 Enemy는 null일 수 있다.
    public sealed class ModuleSelection
    {
        public ModuleEntry Map { get; }
        public ModuleEntry Character { get; }
        public ModuleEntry Enemy { get; }

        public ModuleSelection(ModuleEntry map, ModuleEntry character, ModuleEntry enemy)
        {
            Map = map;
            Character = character;
            Enemy = enemy;
        }

        public override string ToString()
        {
            return $"Map={Map?.DisplayName ?? "None"}, Character={Character?.DisplayName ?? "None"}, Enemy={Enemy?.DisplayName ?? "None"}";
        }
    }
}
