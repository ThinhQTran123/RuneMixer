using UnityEngine;

namespace Game.Core.Pooling
{
    /// <summary>
    /// Gắn tự động bởi <see cref="PoolService"/> lên instance để biết pool gốc. Cache mảng <see cref="IPoolable"/>
    /// (gồm cả con, kể cả inactive) một lần lúc tạo. Không tự thêm component này bằng tay.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PooledInstance : MonoBehaviour
    {
        private PoolService _owner;
        private ObjectPool<PooledInstance> _pool;
        private Component _component;
        private IPoolable[] _poolables;
        private bool _isSpawned;

        /// <summary>Instance đang được dùng (đã Spawn, chưa Despawn).</summary>
        public bool IsSpawned => _isSpawned;

        internal PoolService Owner => _owner;
        internal ObjectPool<PooledInstance> Pool => _pool;
        internal Component Component => _component;

        internal void Initialize(PoolService owner, ObjectPool<PooledInstance> pool, Component component)
        {
            _owner = owner;
            _pool = pool;
            _component = component;
            _poolables = GetComponentsInChildren<IPoolable>(true);
            _isSpawned = false;
        }

        internal void NotifySpawn()
        {
            _isSpawned = true;
            for (int i = 0; i < _poolables.Length; i++)
            {
                _poolables[i].OnSpawn();
            }
        }

        internal void NotifyDespawn()
        {
            _isSpawned = false;
            for (int i = 0; i < _poolables.Length; i++)
            {
                _poolables[i].OnDespawn();
            }
        }

        internal void Detach()
        {
            _owner = null;
            _pool = null;
            _isSpawned = false;
        }
    }
}
