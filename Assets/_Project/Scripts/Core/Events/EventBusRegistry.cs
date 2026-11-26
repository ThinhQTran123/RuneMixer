using System;
using System.Collections.Generic;

namespace Game.Core.Events
{
    /// <summary>
    /// Theo dõi mọi <see cref="EventBus{T}"/> đã từng được dùng để có thể xoá toàn bộ handler một lần
    /// (kết thúc run, TearDown của test).
    /// </summary>
    public static class EventBusRegistry
    {
        private static readonly List<Action> _clearActions = new List<Action>(64);

        /// <summary>Số loại EventBus đã đăng ký vào registry.</summary>
        public static int RegisteredBusCount => _clearActions.Count;

        /// <summary>Xoá handler của mọi EventBus đã từng dùng. Các bus vẫn ở trong registry.</summary>
        public static void ClearAll()
        {
            for (int i = 0; i < _clearActions.Count; i++)
            {
                _clearActions[i]();
            }
        }

        /// <summary>Gọi một lần bởi static constructor của mỗi <see cref="EventBus{T}"/>.</summary>
        internal static void Register(Action clearAction)
        {
            if (clearAction == null)
            {
                throw new ArgumentNullException(nameof(clearAction));
            }

            _clearActions.Add(clearAction);
        }
    }
}
