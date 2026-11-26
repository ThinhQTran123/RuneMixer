using System;
using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Bus sự kiện toàn cục cho một loại event struct.
    /// <para>
    /// Handler lưu trong mảng snapshot copy-on-write: chỉ Subscribe/Unsubscribe cấp phát, <see cref="Raise"/>
    /// không cấp phát. Subscribe/Unsubscribe trong lúc Raise an toàn — lần Raise đang chạy dùng snapshot cũ,
    /// thay đổi có hiệu lực từ lần Raise sau.
    /// </para>
    /// <para>Handler throw → exception được log (<see cref="Debug.LogException(Exception)"/>) và các handler còn lại vẫn được gọi.</para>
    /// </summary>
    public static class EventBus<T> where T : struct, IEvent
    {
        private static EventHandlerIn<T>[] _handlers = Array.Empty<EventHandlerIn<T>>();

        static EventBus()
        {
            EventBusRegistry.Register(Clear);
        }

        /// <summary>Số handler đang đăng ký.</summary>
        public static int HandlerCount => _handlers.Length;

        /// <summary>Đăng ký handler. Handler đã đăng ký rồi (cùng target + method) sẽ bị bỏ qua.</summary>
        /// <exception cref="ArgumentNullException">handler null.</exception>
        public static void Subscribe(EventHandlerIn<T> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            EventHandlerIn<T>[] current = _handlers;
            if (IndexOf(current, handler) >= 0)
            {
                return;
            }

            var next = new EventHandlerIn<T>[current.Length + 1];
            Array.Copy(current, next, current.Length);
            next[current.Length] = handler;
            _handlers = next;
        }

        /// <summary>Gỡ handler. Trả false nếu handler chưa đăng ký.</summary>
        public static bool Unsubscribe(EventHandlerIn<T> handler)
        {
            if (handler == null)
            {
                return false;
            }

            EventHandlerIn<T>[] current = _handlers;
            int index = IndexOf(current, handler);
            if (index < 0)
            {
                return false;
            }

            if (current.Length == 1)
            {
                _handlers = Array.Empty<EventHandlerIn<T>>();
                return true;
            }

            var next = new EventHandlerIn<T>[current.Length - 1];
            if (index > 0)
            {
                Array.Copy(current, 0, next, 0, index);
            }

            if (index < current.Length - 1)
            {
                Array.Copy(current, index + 1, next, index, current.Length - index - 1);
            }

            _handlers = next;
            return true;
        }

        /// <summary>Gọi mọi handler theo thứ tự đăng ký. Không cấp phát.</summary>
        public static void Raise(in T evt)
        {
            EventHandlerIn<T>[] snapshot = _handlers;
            for (int i = 0; i < snapshot.Length; i++)
            {
                try
                {
                    snapshot[i](in evt);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        /// <summary>Gỡ toàn bộ handler của bus này.</summary>
        public static void Clear()
        {
            _handlers = Array.Empty<EventHandlerIn<T>>();
        }

        private static int IndexOf(EventHandlerIn<T>[] handlers, EventHandlerIn<T> handler)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                if (handlers[i].Equals(handler))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
