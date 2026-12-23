using System;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class HubEntryPresetSelector : HubWorldInitializerBase
    {
        [SerializeField] private HubEntryPreset entryPreset;
        [SerializeField] private HubEntryData data;
        
        public override async UniTask InitializeAsync()
        {
            var hubEntryData = GetHubEntryData();
            data = hubEntryData;
            await UniTask.CompletedTask;
        }

        private HubEntryData GetHubEntryData()
        {
            GameMode gameMode = AppRegistry.Runner.GameMode;
            EHubEntryType entryType = ResolveEntryType(gameMode);

            if (entryPreset.TryGetEntryData(entryType, out HubEntryData entryData) == false)
                Debug.LogError($"[HubEntryPresetSelector] {entryType}에 맞는 HubEntryData 가 없음", this);

            return entryData;
        }

        private static EHubEntryType ResolveEntryType(GameMode gameMode)
        {
            return gameMode switch
            {
                GameMode.Single => EHubEntryType.BootOrLeaveSession,
                GameMode.Host   => EHubEntryType.HostSession,
                GameMode.Client => EHubEntryType.JoinSession,
                _ => throw new ArgumentOutOfRangeException(nameof(gameMode), gameMode, null)
            };
        }
    }
}
