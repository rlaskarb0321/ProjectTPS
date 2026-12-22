using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Loading;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootEntrySceneLoader : PostBootstrapProcessBase
    {
        public override UniTask<bool> InitializePostBootAsync(CancellationToken ct)
        {
            var sceneTransition = AppRegistry.SceneTransitionManager;
            var transitionData = new SceneTransitionData
            (
                entryTicket: ESessionEntryTicket.Boot,
                previousScene: ESceneType.None,
                nextScene: ESceneType.Hub
            );

            sceneTransition.RequestSceneTransition(transitionData);
            return UniTask.FromResult(true);
        }
    }
}
