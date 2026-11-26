using System;
using System.Collections.Generic;

namespace Game.Core.Stats
{
    /// <summary>Tập <see cref="Stat"/> khoá theo enum (dictionary dùng comparer không boxing).</summary>
    public sealed class StatCollection<TKey> where TKey : struct, Enum
    {
        private readonly Dictionary<TKey, Stat> _stats = new Dictionary<TKey, Stat>(EqualityComparer<TKey>.Default);

        /// <summary>Số stat trong collection.</summary>
        public int Count => _stats.Count;

        /// <summary>Giá trị cuối của stat <paramref name="key"/>.</summary>
        /// <exception cref="KeyNotFoundException">Chưa có stat.</exception>
        public float this[TKey key] => Get(key).Value;

        /// <summary>Lấy stat.</summary>
        /// <exception cref="KeyNotFoundException">Chưa có stat.</exception>
        public Stat Get(TKey key)
        {
            if (_stats.TryGetValue(key, out Stat stat))
            {
                return stat;
            }

            throw new KeyNotFoundException($"StatCollection<{typeof(TKey).Name}>: chưa có stat '{key}'.");
        }

        /// <summary>Lấy stat nếu có.</summary>
        public bool TryGet(TKey key, out Stat stat) => _stats.TryGetValue(key, out stat);

        /// <summary>Có stat <paramref name="key"/> chưa.</summary>
        public bool Contains(TKey key) => _stats.ContainsKey(key);

        /// <summary>Thêm stat mới.</summary>
        /// <exception cref="ArgumentException">Stat đã tồn tại.</exception>
        public Stat Add(TKey key, float baseValue)
        {
            if (_stats.ContainsKey(key))
            {
                throw new ArgumentException($"StatCollection<{typeof(TKey).Name}>: stat '{key}' đã tồn tại.", nameof(key));
            }

            var stat = new Stat(baseValue);
            _stats.Add(key, stat);
            return stat;
        }

        /// <summary>Đặt BaseValue nếu stat đã có (giữ modifier), ngược lại tạo mới.</summary>
        public Stat Set(TKey key, float baseValue)
        {
            if (_stats.TryGetValue(key, out Stat stat))
            {
                stat.BaseValue = baseValue;
                return stat;
            }

            stat = new Stat(baseValue);
            _stats.Add(key, stat);
            return stat;
        }

        /// <summary>Gỡ modifier của <paramref name="source"/> khỏi mọi stat. Trả tổng số đã gỡ.</summary>
        /// <exception cref="ArgumentNullException">source null.</exception>
        public int RemoveAllFromSource(object source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            int removed = 0;
            foreach (Stat stat in _stats.Values)
            {
                removed += stat.RemoveAllFromSource(source);
            }

            return removed;
        }
    }
}
