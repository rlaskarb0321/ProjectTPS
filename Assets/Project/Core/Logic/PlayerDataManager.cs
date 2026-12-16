using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Bootstrap;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class PlayerDataManager : BootstrapFlow, IGlobalInstance
    {
        private const string FileName = "player_data.json";

        public PlayerData Data { get; private set; }

        private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public override async UniTask<bool> RunAsync(CancellationToken ct)
        {
            Data = await LoadAsync(ct);
            Global.Register(this);
            return true;
        }

        public async UniTask SaveAsync(CancellationToken ct = default)
        {
            if (Data == null)
            {
                Debug.LogError("[PlayerDataManager] 저장할 PlayerData가 없습니다.", this);
                return;
            }

            string json = JsonUtility.ToJson(Data, prettyPrint: true);
            await File.WriteAllTextAsync(FilePath, json, ct);
        }

        // 파일이 없거나 읽을 수 없으면 기본값으로 시작한다 (첫 실행 등).
        private async UniTask<PlayerData> LoadAsync(CancellationToken ct)
        {
            if (File.Exists(FilePath) == false)
                return new PlayerData();

            try
            {
                string json = await File.ReadAllTextAsync(FilePath, ct);
                PlayerData data = JsonUtility.FromJson<PlayerData>(json);
                return data ?? new PlayerData();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                Debug.LogError($"[PlayerDataManager] PlayerData 로드 실패, 기본값으로 시작합니다: {FilePath} ({e.Message})", this);
                return new PlayerData();
            }
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
        }
    }
}
