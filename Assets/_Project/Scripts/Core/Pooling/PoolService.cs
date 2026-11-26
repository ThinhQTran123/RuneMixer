using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Pooling
{
    /// <summary>
    /// <see cref="IPoolService"/> thuần C#: một <see cref="ObjectPool{T}"/> cho mỗi prefab (khoá theo component prefab).
    /// Instance inactive nằm dưới <see cref="Root"/> — root bị tắt nên instance mới tạo không chạy Awake/OnEnable
    /// cho tới lần Spawn đầu tiên.
    /// </summary>
    public sealed class PoolService : IPoolService
    {
        private const int DefaultMaxSizePerPool = 1000;

        private readonly Transform _root;
        private readonly int _maxSizePerPool;
        private readonly Dictionary<Object, ObjectPool<PooledInstance>> _pools =
            new Dictionary<Object, ObjectPool<PooledInstance>>(64);
        private readonly HashSet<PooledInstance> _active = new HashSet<PooledInstance>();

        /// <param name="parent">Parent của root chứa object inactive (null = gốc scene).</param>
        /// <param name="maxSizePerPool">Số instance inactive tối đa mỗi prefab.</param>
        public PoolService(Transform parent = null, int maxSizePerPool = DefaultMaxSizePerPool)
        {
            var rootObject = new GameObject("[PoolService]");
            rootObject.SetActive(false);
            _root = rootObject.transform;
            if (parent != null)
            {
                _root.SetParent(parent, false);
            }

            _maxSizePerPool = maxSizePerPool;
        }

        /// <summary>Transform (inactive) chứa mọi instance đang nằm trong pool.</summary>
        public Transform Root => _root;

        /// <summary>Số instance đang active do service này spawn.</summary>
        public int CountActive => _active.Count;

        /// <summary>Số instance inactive của pool ứng với prefab (0 nếu chưa có pool).</summary>
        public int GetInactiveCount(Component prefab)
        {
            return prefab != null && _pools.TryGetValue(prefab, out ObjectPool<PooledInstance> pool) ? pool.CountInactive : 0;
        }

        /// <inheritdoc />
        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            if (prefab == null)
            {
                throw new System.ArgumentNullException(nameof(prefab));
            }

            ObjectPool<PooledInstance> pool = GetOrCreatePool(prefab);
            PooledInstance instance = pool.Get();

            Transform t = instance.transform;
            t.SetParent(parent, false);
            t.SetPositionAndRotation(position, rotation);
            instance.gameObject.SetActive(true);

            _active.Add(instance);
            instance.NotifySpawn();
            return (T)instance.Component;
        }

        /// <inheritdoc />
        public void Despawn(Component instance)
        {
            if (instance == null)
            {
                return;
            }

            if (!instance.TryGetComponent(out PooledInstance pooled) || pooled.Owner != this)
            {
                Debug.LogWarning(
                    $"PoolService: '{instance.name}' không thuộc pool của service này — Destroy thay vì Despawn.",
                    instance);
                DestroyObject(instance.gameObject);
                return;
            }

            if (!pooled.IsSpawned)
            {
                Debug.LogWarning($"PoolService: '{instance.name}' đã được despawn trước đó — bỏ qua.", instance);
                return;
            }

            pooled.NotifyDespawn();
            pooled.gameObject.SetActive(false);
            pooled.transform.SetParent(_root, false);
            _active.Remove(pooled);
            pooled.Pool.Release(pooled);
        }

        /// <inheritdoc />
        public void Prewarm<T>(T prefab, int count) where T : Component
        {
            if (prefab == null)
            {
                throw new System.ArgumentNullException(nameof(prefab));
            }

            GetOrCreatePool(prefab).Prewarm(count);
        }

        /// <inheritdoc />
        public void ClearAll()
        {
            foreach (PooledInstance instance in _active)
            {
                if (instance != null)
                {
                    instance.Detach();
                    DestroyObject(instance.gameObject);
                }
            }

            _active.Clear();

            foreach (ObjectPool<PooledInstance> pool in _pools.Values)
            {
                pool.Clear();
            }

            _pools.Clear();
        }

        private ObjectPool<PooledInstance> GetOrCreatePool<T>(T prefab) where T : Component
        {
            if (_pools.TryGetValue(prefab, out ObjectPool<PooledInstance> pool))
            {
                return pool;
            }

            ObjectPool<PooledInstance> created = null;
            created = new ObjectPool<PooledInstance>(
                () => CreateInstance(prefab, created),
                onDestroy: DestroyInstance,
                maxSize: _maxSizePerPool);
            _pools.Add(prefab, created);
            return created;
        }

        private PooledInstance CreateInstance<T>(T prefab, ObjectPool<PooledInstance> pool) where T : Component
        {
            T clone = Object.Instantiate(prefab, _root, false);
            GameObject cloneObject = clone.gameObject;
            cloneObject.name = prefab.gameObject.name;
            cloneObject.SetActive(false);

            if (!cloneObject.TryGetComponent(out PooledInstance pooled))
            {
                pooled = cloneObject.AddComponent<PooledInstance>();
            }

            pooled.Initialize(this, pool, clone);
            return pooled;
        }

        private static void DestroyInstance(PooledInstance instance)
        {
            if (instance != null)
            {
                instance.Detach();
                DestroyObject(instance.gameObject);
            }
        }

        private static void DestroyObject(GameObject target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }
}
