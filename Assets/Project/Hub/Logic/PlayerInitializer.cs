using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Character;
using ProjectTPS.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ProjectTPS.Hub
{
    // Hub 진입 시 대표 캐릭터를 Spawn하고 Hub World Catalog의 위치에 세운 뒤 WorldContext에 등록한다.
    // Hub를 떠날 때 Despawn한다.
    public class PlayerInitializer : HubWorldInitializerBase
    {
        private AsyncOperationHandle<GameObject> prefabHandle;
        private AsyncOperationHandle<PlayerCharacterStat> statHandle;
        private PlayerCharacter spawnedCharacter;

        public override async UniTask<bool> InitializeAsync(HubWorldCatalog catalog, WorldContext context, CancellationToken ct)
        {
            NetworkRunner runner = Global.Runner;
            if (runner == null || runner.IsServer == false)
            {
                Debug.LogError("[PlayerInitializer] Spawn할 수 있는 NetworkRunner가 없습니다.", this);
                return false;
            }

            // 1. 진입 데이터 (위치, 회전, 크기)
            if (catalog.TryGetWorldData(EPreviousScene.Boot, out HubWorldData worldData) == false)
            {
                Debug.LogError("[PlayerInitializer] Hub World Catalog에 Boot 진입 데이터가 없습니다.", this);
                return false;
            }

            // 2. 대표 캐릭터 → 프리팹 주소
            ECharacterType characterType = Global.PlayerData.representativeCharacter;
            (bool found, CharacterEntry character) = await Global.Catalog.TryGetCharacterAsync(characterType);
            if (found == false)
                return false;

            ct.ThrowIfCancellationRequested();

            // 3. 프리팹 로드 (Despawn할 때까지 유지)
            GameObject prefab = await LoadPrefabAsync(character.prefabAddress);
            if (prefab == null)
                return false;

            ct.ThrowIfCancellationRequested();

            if (prefab.TryGetComponent(out NetworkObject _) == false || prefab.TryGetComponent(out PlayerCharacter _) == false)
            {
                Debug.LogError($"[PlayerInitializer] {prefab.name} 프리팹의 루트에 NetworkObject와 PlayerCharacter가 필요합니다.", this);
                ReleasePrefab();
                return false;
            }

            // 4. 스탯 로드 (Despawn할 때까지 유지)
            PlayerCharacterStat stat = await LoadStatAsync(character.statAddress);
            if (stat == null)
            {
                ReleasePrefab();
                return false;
            }

            ct.ThrowIfCancellationRequested();

            // 5. Spawn (Spawned 전에 스탯을 넣어 둔다)
            Vector3 scale = worldData.characterScale;
            NetworkObject spawned = runner.Spawn(
                prefab,
                worldData.characterPosition,
                Quaternion.Euler(worldData.characterRotation),
                runner.LocalPlayer,
                onBeforeSpawned: (_, obj) =>
                {
                    if (scale != Vector3.zero)
                        obj.transform.localScale = scale;

                    obj.GetComponent<PlayerCharacter>().SetStat(stat);
                });

            if (spawned == null)
            {
                Debug.LogError($"[PlayerInitializer] {characterType} Spawn 실패", this);
                ReleaseStat();
                ReleasePrefab();
                return false;
            }

            // 6. World 범위에 등록
            spawnedCharacter = spawned.GetComponent<PlayerCharacter>();
            context.Register(spawnedCharacter);
            return true;
        }

        public override UniTask ExitAsync(CancellationToken ct)
        {
            NetworkRunner runner = Global.Runner;
            if (spawnedCharacter != null && runner != null && runner.IsRunning)
                runner.Despawn(spawnedCharacter.Object);

            spawnedCharacter = null;
            ReleaseStat();
            ReleasePrefab();
            return UniTask.CompletedTask;
        }

        private async UniTask<GameObject> LoadPrefabAsync(string address)
        {
            prefabHandle = Addressables.LoadAssetAsync<GameObject>(address);
            GameObject prefab = await prefabHandle.Task;

            if (prefabHandle.Status == AsyncOperationStatus.Succeeded && prefab != null)
                return prefab;

            Debug.LogError($"[PlayerInitializer] 캐릭터 프리팹 로드 실패: {address} (Addressable 등록과 주소 확인)", this);
            ReleasePrefab();
            return null;
        }

        private void ReleasePrefab()
        {
            if (prefabHandle.IsValid())
                Addressables.Release(prefabHandle);

            prefabHandle = default;
        }

        private async UniTask<PlayerCharacterStat> LoadStatAsync(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                Debug.LogError("[PlayerInitializer] Character Catalog에 캐릭터 스탯 주소가 비어 있습니다.", this);
                return null;
            }

            statHandle = Addressables.LoadAssetAsync<PlayerCharacterStat>(address);
            PlayerCharacterStat stat = await statHandle.Task;

            if (statHandle.Status == AsyncOperationStatus.Succeeded && stat != null)
                return stat;

            Debug.LogError($"[PlayerInitializer] 캐릭터 스탯 로드 실패: {address} (Addressable 등록과 주소 확인)", this);
            ReleaseStat();
            return null;
        }

        private void ReleaseStat()
        {
            if (statHandle.IsValid())
                Addressables.Release(statHandle);

            statHandle = default;
        }

        private void OnDestroy()
        {
            ReleaseStat();
            ReleasePrefab();
        }
    }
}
