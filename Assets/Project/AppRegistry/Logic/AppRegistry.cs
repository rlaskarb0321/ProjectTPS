using Fusion;
using ProjectTPS.Bootstrap;
using ProjectTPS.Loading;
using ProjectTPS.Network;
using UnityEngine;

namespace ProjectTPS.Registry
{
    // 앱이 켜져 있는 동안 하나씩만 존재하는 것(IAppInstance)을 담는 저장소.
    public static class AppRegistry
    {
        #region 저장소
        private static NetworkRunnerManager networkRunnerManager;
        private static SceneTransitionManager sceneTransitionManager;
        private static SceneAddressTable sceneAddressTable;
        private static MainCamGenerator mainCamGenerator;

        public static NetworkRunnerManager NetworkRunnerManager => networkRunnerManager;
        public static SceneTransitionManager SceneTransitionManager => sceneTransitionManager;
        public static SceneAddressTable SceneAddressTable => sceneAddressTable;
        #endregion

        #region 숏컷
        public static NetworkRunner Runner => NetworkRunnerManager.Runner;
        public static Camera MainCamera => mainCamGenerator.MainCamera;
        #endregion

        #region 등록
        public static void Register(IAppInstance instance)
        {
            switch (instance)
            {
                case NetworkRunnerManager runnerManager:
                    Set(ref networkRunnerManager, runnerManager);
                    break;

                case SceneTransitionManager transitionManager:
                    Set(ref sceneTransitionManager, transitionManager);
                    break;

                case SceneAddressTable addressTable:
                    Set(ref sceneAddressTable, addressTable);
                    break;
                
                case MainCamGenerator camGenerator:
                    Set(ref mainCamGenerator, camGenerator);
                    break;

                default:
                    Debug.LogError($"[AppRegistry] {instance.GetType().Name}를 담을 프로퍼티가 없습니다.");
                    break;
            }
        }

        public static void Unregister(IAppInstance instance)
        {
            switch (instance)
            {
                case NetworkRunnerManager runnerManager:
                    Clear(ref networkRunnerManager, runnerManager);
                    break;

                case SceneTransitionManager transitionManager:
                    Clear(ref sceneTransitionManager, transitionManager);
                    break;

                case SceneAddressTable addressTable:
                    Clear(ref sceneAddressTable, addressTable);
                    break;
                
                case MainCamGenerator camGenerator:
                    Clear(ref mainCamGenerator, camGenerator);
                    break;
            }
        }

        // 중복 검사는 여기 한 곳에만 둔다.
        private static void Set<T>(ref T slot, T instance) where T : class, IAppInstance
        {
            if (slot != null)
            {
                Debug.LogError($"[AppRegistry] {typeof(T).Name}가 이미 등록되어 있습니다.");
                return;
            }

            slot = instance;
        }

        // 등록된 것이 바로 이 인스턴스일 때만 비운다. (중복으로 거절된 인스턴스가 원래 것을 지우지 않게)
        private static void Clear<T>(ref T slot, T instance) where T : class, IAppInstance
        {
            if (slot == instance)
                slot = null;
        }
        #endregion
    }
}
