using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectTPS.Registry;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class MainCamGenerator : PostBootstrapProcessBase, IAppInstance
    {
        [SerializeField] private Camera mainCam;
        
        public Camera MainCamera => mainCam;
        
        public override UniTask<bool> InitializePostBootAsync(CancellationToken ct)
        {
            mainCam.gameObject.SetActive(true);
            return UniTask.FromResult(true);
        }

        private void Awake()
        {
            AppRegistry.Register(this);
        }

        private void OnDestroy()
        {
            AppRegistry.Unregister(this);
        }
    }
}
