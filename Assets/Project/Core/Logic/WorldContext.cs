using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectTPS.Core
{
    // World 범위의 저장소. 각 IWorldMode가 하나씩 가지며, World 안에서 여러 곳이 쓰는 대상(플레이어 캐릭터 등)을 등록한다.
    public class WorldContext : IWorldContext
    {
        private readonly Dictionary<Type, IWorldInstance> instances = new();

        public void Register<T>(T instance) where T : class, IWorldInstance
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            Type type = typeof(T);
            if (instances.TryGetValue(type, out IWorldInstance existing) && !IsDestroyed(existing))
            {
                Debug.LogError($"[WorldContext] {type.Name}가 이미 등록되어 있습니다. 새 인스턴스는 등록하지 않습니다.");
                return;
            }

            instances[type] = instance;
        }

        public void Unregister<T>(T instance) where T : class, IWorldInstance
        {
            Type type = typeof(T);
            if (instances.TryGetValue(type, out IWorldInstance existing) && ReferenceEquals(existing, instance))
                instances.Remove(type);
        }

        public T Get<T>() where T : class, IWorldInstance
        {
            if (TryGet(out T instance))
                return instance;

            throw new InvalidOperationException($"[WorldContext] {typeof(T).Name}가 등록되어 있지 않습니다.");
        }

        public bool TryGet<T>(out T instance) where T : class, IWorldInstance
        {
            if (instances.TryGetValue(typeof(T), out IWorldInstance found) && !IsDestroyed(found))
            {
                instance = (T)found;
                return true;
            }

            instance = null;
            return false;
        }

        // World를 떠날 때 호출한다. 다음 World에서 이전 World의 대상에 접근하지 못하게 한다.
        public void Clear()
        {
            instances.Clear();
        }

        private static bool IsDestroyed(IWorldInstance instance)
        {
            return instance is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
