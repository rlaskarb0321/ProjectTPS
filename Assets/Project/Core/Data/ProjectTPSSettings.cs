using UnityEngine;

namespace ProjectTPS.Core
{
    // 빌드에 포함되어 Bootstrap 전에도 동기로 읽을 수 있는 프로젝트 전역 설정.
    // 값은 Edit > Project Settings > ProjectTPS 에서 수정한다.
    public class ProjectTPSSettings : ScriptableObject
    {
        public const string ResourcesPath = "ProjectTPS Settings";   // Resources 폴더 기준 경로

        private static ProjectTPSSettings instance;

        [Header("Network")]
        [Tooltip("Client로 합류할 때 Host가 내 캐릭터를 Spawn해 줄 때까지 기다리는 최대 시간(초). 넘기면 합류 실패로 보고 Single로 돌아간다.")]
        [SerializeField] private float clientCharacterWaitSeconds;

        public float ClientCharacterWaitSeconds => clientCharacterWaitSeconds;

        public static ProjectTPSSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<ProjectTPSSettings>(ResourcesPath);
                    if (instance == null)
                        Debug.LogError($"[ProjectTPSSettings] Resources/{ResourcesPath} 에셋이 없습니다. Project Settings > ProjectTPS를 열면 만들어집니다.");
                }

                return instance;
            }
        }
    }
}
