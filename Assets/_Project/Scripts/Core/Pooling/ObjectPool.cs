using System;
using System.Collections.Generic;

namespace Game.Core.Pooling
{
    /// <summary>
    /// Pool thuần C# cho object kiểu tham chiếu.
    /// <para>Get: <c>onGet</c> → <see cref="IPoolable.OnSpawn"/>. Release: <see cref="IPoolable.OnDespawn"/> → <c>onRelease</c>
    /// (rồi <c>onDestroy</c> nếu pool đã đầy <c>maxSize</c>).</para>
    /// <para>Release trùng (object đang nằm trong pool) → throw <see cref="InvalidOperationException"/>.</para>
    /// </summary>
    public sealed class ObjectPool<T> where T : class
    {
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private readonly Action<T> _onDestroy;
        private readonly int _maxSize;
        private readonly Stack<T> _inactive;
        private readonly HashSet<T> _inactiveSet;
        private int _countAll;

        /// <param name="create">Tạo object mới khi pool rỗng.</param>
        /// <param name="onGet">Gọi mỗi lần lấy ra (trước OnSpawn).</param>
        /// <param name="onRelease">Gọi mỗi lần trả về (sau OnDespawn).</param>
        /// <param name="onDestroy">Gọi khi object bị loại khỏi pool (pool đầy hoặc <see cref="Clear"/>).</param>
        /// <param name="maxSize">Số object inactive tối đa giữ lại.</param>
        public ObjectPool(
            Func<T> create,
            Action<T> onGet = null,
            Action<T> onRelease = null,
            Action<T> onDestroy = null,
            int maxSize = 1000)
        {
            if (maxSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxSize), maxSize, "maxSize phải > 0.");
            }

            _create = create ?? throw new ArgumentNullException(nameof(create));
            _onGet = onGet;
            _onRelease = onRelease;
            _onDestroy = onDestroy;
            _maxSize = maxSize;
            _inactive = new Stack<T>();
            _inactiveSet = new HashSet<T>(ReferenceComparer<T>.Instance);
        }

        /// <summary>Tổng số object do pool tạo ra và chưa bị huỷ.</summary>
        public int CountAll => _countAll;

        /// <summary>Số object đang được dùng (đã Get, chưa Release).</summary>
        public int CountActive => _countAll - _inactive.Count;

        /// <summary>Số object đang nằm trong pool, sẵn sàng Get.</summary>
        public int CountInactive => _inactive.Count;

        /// <summary>Số object inactive tối đa.</summary>
        public int MaxSize => _maxSize;

        /// <summary>Lấy một object (tái dùng nếu có, tạo mới nếu không).</summary>
        public T Get()
        {
            T item;
            if (_inactive.Count > 0)
            {
                item = _inactive.Pop();
                _inactiveSet.Remove(item);
            }
            else
            {
                item = CreateItem();
            }

            _onGet?.Invoke(item);
            if (item is IPoolable poolable)
            {
                poolable.OnSpawn();
            }

            return item;
        }

        /// <summary>Trả object về pool.</summary>
        /// <exception cref="ArgumentNullException">item null.</exception>
        /// <exception cref="InvalidOperationException">item đã nằm trong pool (release trùng).</exception>
        public void Release(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (_inactiveSet.Contains(item))
            {
                throw new InvalidOperationException(
                    $"ObjectPool<{typeof(T).Name}>: release trùng — object đã nằm trong pool.");
            }

            if (item is IPoolable poolable)
            {
                poolable.OnDespawn();
            }

            _onRelease?.Invoke(item);

            if (_inactive.Count >= _maxSize)
            {
                _countAll--;
                _onDestroy?.Invoke(item);
                return;
            }

            _inactive.Push(item);
            _inactiveSet.Add(item);
        }

        /// <summary>
        /// Tạo sẵn object cho tới khi có ít nhất <paramref name="count"/> object inactive (giới hạn bởi maxSize).
        /// Object prewarm không qua onRelease/OnDespawn. Không gọi trong lúc combat.
        /// </summary>
        public void Prewarm(int count)
        {
            int target = Math.Min(count, _maxSize);
            while (_inactive.Count < target)
            {
                T item = CreateItem();
                _inactive.Push(item);
                _inactiveSet.Add(item);
            }
        }

        /// <summary>Huỷ (onDestroy) mọi object inactive. Object đang active không bị ảnh hưởng.</summary>
        public void Clear()
        {
            while (_inactive.Count > 0)
            {
                T item = _inactive.Pop();
                _countAll--;
                _onDestroy?.Invoke(item);
            }

            _inactiveSet.Clear();
        }

        private T CreateItem()
        {
            T item = _create();
            if (item == null)
            {
                throw new InvalidOperationException($"ObjectPool<{typeof(T).Name}>: hàm create trả về null.");
            }

            _countAll++;
            return item;
        }
    }
}
