using System;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

namespace ProjectTPS.Core
{
    public static class Global
    {
        private static readonly Dictionary<Type, IGlobalInstance> instances = new();

        // 숏컷 Properties
        public static NetworkRunner Runner => Get<NetworkManager>().Runner;
        public static GlobalCatalogHolder Catalog => Get<GlobalCatalogHolder>();
        public static string LoadingSceneAddress => Catalog.LoadingSceneAddress;
        public static PlayerData PlayerData => Get<PlayerDataManager>().Data;
        public static WorldContext World => Get<WorldContext>();
        public static Camera MainCamera => Get<MainCamera>().MainCam;

        public static void Register<T>(T instance) where T : class, IGlobalInstance
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            Type type = typeof(T);
            if (instances.TryGetValue(type, out IGlobalInstance existing) && !IsDestroyed(existing))
            {
                Debug.LogError($"[Global] {type.Name}가 이미 등록되어 있습니다. 새 인스턴스는 등록하지 않습니다.");
                return;
            }

            instances[type] = instance;
        }

        public static void Unregister<T>(T instance) where T : class, IGlobalInstance
        {
            Type type = typeof(T);
            if (instances.TryGetValue(type, out IGlobalInstance existing) && ReferenceEquals(existing, instance))
                instances.Remove(type);
        }

        public static T Get<T>() where T : class, IGlobalInstance
        {
            if (TryGet(out T instance))
                return instance;

            throw new InvalidOperationException($"[Global] {typeof(T).Name}가 등록되어 있지 않습니다.");
        }

        public static bool TryGet<T>(out T instance) where T : class, IGlobalInstance
        {
            if (instances.TryGetValue(typeof(T), out IGlobalInstance found) && !IsDestroyed(found))
            {
                instance = (T)found;
                return true;
            }

            instance = null;
            return false;
        }

        private static bool IsDestroyed(IGlobalInstance instance)
        {
            return instance is UnityEngine.Object unityObject && unityObject == null;
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instances.Clear();
        }

    }
}
