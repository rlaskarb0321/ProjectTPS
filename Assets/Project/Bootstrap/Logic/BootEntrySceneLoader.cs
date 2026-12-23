using System.Threading;
using Cysharp.Threading.Tasks;
using Fusion;
using ProjectTPS.Loading;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootEntrySceneLoader : PostBootstrapProcessBase
    {
        public override async UniTask<bool> InitializePostBootAsync(CancellationToken ct)
        {
            var sceneTransition = AppRegistry.SceneTransitionManager;
            var transitionData = new SceneTransitionData
            (
                // entryTicket: ESessionEntryTicket.Boot,
                previousScene: ESceneType.None,
                nextScene: ESceneType.Hub
            );

            await sceneTransition.SwitchSessionAsync(transitionData, new StartGameArgs { GameMode = GameMode.Single });
            return true;
        }
    }
}
