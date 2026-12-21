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
    // 임시 테스트용: . 키로 Single <-> 세션(Host 또는 Client)을 전환, 나중에 Interact 항목으로 옮겨갈 예졍임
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
            LoadingManager loadingManager = Global.Get<LoadingManager>();
            NetworkRunner runner = networkManager.Runner;
            GameMode currentMode;
            ENetworkEntry netEntry;
            StartGameArgs args;
            WorldEntry hub;
            bool succeeded = false;

            // 전환 중에는 Runner가 비어 있다.
            if (runner == null || loadingManager.CanExitWorld == false)
            {
                Debug.LogWarning("[NetworkSwitcher] 실행 중인 Runner가 없거나 전환 중입니다.", this);
                return;
            }

            if (Global.Catalog.TryGetWorld(EWorldType.Hub, out hub) == false)
            {
                Debug.LogError("[NetworkSwitcher] Global Catalog에 Hub World가 없습니다.", this);
                return;
            }

            // Single이면 세션으로: 같은 이름의 세션이 있으면 Client로 합류, 없으면 Host로 연다.
            // 세션 중이면 Single로 돌아간다.
            currentMode = runner.GameMode;
            args = new StartGameArgs
            {
                GameMode = currentMode == GameMode.Single ? GameMode.AutoHostOrClient : GameMode.Single
            };

            if (args.GameMode == GameMode.AutoHostOrClient)
            {
                args.SessionName = hostSessionName;
                args.PlayerCount = hostPlayerCount;
            }

            // 1. 유지할 값 저장 (지금은 로그만). 캐릭터가 아직 살아 있을 때 읽는다.
            LogValuesToKeep();

            Debug.Log($"[NetworkSwitcher] {currentMode} → {args.GameMode} 전환 요청", this);
            try
            {
                // 2. World 나가기 (이전 Runner로 정리)
                if (await loadingManager.ExitWorldAsync(ct) == false)
                    return;

                // 3. Runner 전환 (실패하면 NetworkManager가 Single로 되돌린다)
                bool switched = await networkManager.StartRunnerAsync(args, ct);
                Debug.Log($"[NetworkSwitcher] Runner 전환 {(switched ? "성공" : "실패")}, 현재: {networkManager.Runner?.GameMode}", this);
            }
            finally
            {
                // 4. 무슨 일이 있어도 화면이 가려진 채로 멈추지 않게, 지금 있는 Runner로 Hub에 다시 들어간다.
                //    진입 종류는 Runner 전환 결과를 보고 정한다.
                if (loadingManager.IsWorldExited)
                {
                    netEntry = DecideEntry(networkManager.Runner);
                    Debug.Log($"[NetworkSwitcher] Hub 진입 종류: {netEntry}", this);

                    succeeded = await loadingManager.EnterWorldAsync(hub, CancellationToken.None, netEntry);
                    Debug.Log($"[NetworkSwitcher] Hub 재진입 {(succeeded ? "성공" : "실패")}", this);
                }
            }
        }

        // 전환이 끝난 Runner를 보고 Hub 진입 종류를 정한다.
        // AutoHostOrClient로 시작하면 Host가 될지 Client가 될지 StartGame이 끝나야 알 수 있다.
        private ENetworkEntry DecideEntry(NetworkRunner runner)
        {
            if (runner != null && runner.IsClient)
                return ENetworkEntry.JoinSession;

            if (runner != null && runner.GameMode != GameMode.Single)
                return ENetworkEntry.HostSession;

            // Single로 돌아왔거나, 세션 시작에 실패해 Single로 되돌아온 경우
            return ENetworkEntry.LeaveSession;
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
