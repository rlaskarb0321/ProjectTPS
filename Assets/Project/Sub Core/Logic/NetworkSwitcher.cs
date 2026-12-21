using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Character;
using ProjectTPS.Loading;
using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine.InputSystem;
#endif

namespace ProjectTPS.Core
{
    // 임시 테스트용: . 키로 Single <-> Host를 전환, 나중에 Interact 항목으로 옮겨갈 예졍임
    public class NetworkSwitcher : MonoBehaviour, IGlobalSubInstance
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [SerializeField] private string hostSessionName = "[Session - Host]";
        [SerializeField] private int hostPlayerCount = 3;

        private void Update()
        {
            if (Keyboard.current == null || Keyboard.current.periodKey.wasPressedThisFrame == false)
                return;

            SwitchAsync(destroyCancellationToken).Forget();
        }

        private async UniTaskVoid SwitchAsync(CancellationToken ct)
        {
            NetworkManager networkManager = Global.Get<NetworkManager>();
            NetworkRunner runner = networkManager.Runner;
            GameMode currentMode;
            ENetworkEntry netEntry = ENetworkEntry.Boot;
            StartGameArgs args;
            WorldEntry hub;
            bool succeeded = false;

            // 전환 중에는 Runner가 비어 있다. (중복 요청은 LoadingManager와 NetworkManager도 막는다)
            if (runner == null)
            {
                Debug.LogWarning("[NetworkSwitcher] 실행 중인 Runner가 없거나 전환 중입니다.", this);
                return;
            }

            if (Global.Catalog.TryGetWorld(EWorldType.Hub, out hub) == false)
            {
                Debug.LogError("[NetworkSwitcher] Global Catalog에 Hub World가 없습니다.", this);
                return;
            }

            currentMode = runner.GameMode;
            args = new StartGameArgs
            {
                GameMode = currentMode == GameMode.Single ? GameMode.Host : GameMode.Single
            };

            if (args.GameMode == GameMode.Host)
            {
                args.SessionName = hostSessionName;
                args.PlayerCount = hostPlayerCount;
            }

            switch (args.GameMode)
            {
                case GameMode.Host:
                    netEntry = ENetworkEntry.HostSession;
                    break;
                
                case GameMode.Client:
                    netEntry = ENetworkEntry.JoinSession;
                    break;
                
                case GameMode.Single:
                    netEntry = ENetworkEntry.LeaveSession;
                    break;
                
                default: break;
            }

            // 1. 유지할 값 저장 (지금은 로그만). 캐릭터가 아직 살아 있을 때 읽는다.
            LogValuesToKeep();

            // 2~4. World 나가기 → Runner 전환 → Hub 다시 들어가기
            Debug.Log($"[NetworkSwitcher] {currentMode} → {args.GameMode} 전환 요청", this);
            succeeded = await Global.Get<LoadingManager>().ChangeWorldAsync(hub, ct, netEntry, async token =>
            {
                bool switched = await networkManager.StartRunnerAsync(args, token);
                Debug.Log($"[NetworkSwitcher] Runner 전환 {(switched ? "성공" : "실패")}, 현재: {networkManager.Runner?.GameMode}", this);
            });
            Debug.Log($"[NetworkSwitcher] Hub 재진입 {(succeeded ? "성공" : "실패")}", this);
        }

        // 다음 단계에서 실제로 저장해 Spawn에 넘길 값. 지금은 확인용 로그만 남긴다.
        private void LogValuesToKeep()
        {
            if (Global.TryGet(out WorldContext world) == false || world.TryGet(out PlayerCharacter character) == false)
            {
                Debug.LogWarning("[NetworkSwitcher] 유지할 값을 읽을 캐릭터가 없습니다.", this);
                return;
            }

            Debug.Log($"[NetworkSwitcher] 유지할 값 - 위치: {character.transform.position}, 회전: {character.transform.eulerAngles}", this);
        }
#endif

        private void Awake()
        {
            Global.RegisterSubInstance(this);
        }

        private void OnDestroy()
        {
            Global.UnregisterSubInstance(this);
        }
    }
}
