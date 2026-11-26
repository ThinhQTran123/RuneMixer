using System;
using System.Collections.Generic;

namespace Game.Core.Services
{
    /// <summary>
    /// Registry service toàn cục, đăng ký theo interface. Đăng ký một lần trong GameBootstrap;
    /// lấy ở Awake/Start rồi cache — không gọi <see cref="Get{T}"/> mỗi frame.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>(32);

        /// <summary>Số service đang đăng ký.</summary>
        public static int Count => _services.Count;

        /// <summary>Đăng ký service theo kiểu <typeparamref name="T"/>. Throw nếu kiểu đã được đăng ký.</summary>
        /// <exception cref="ArgumentNullException">service null.</exception>
        /// <exception cref="InvalidOperationException">Kiểu <typeparamref name="T"/> đã có service.</exception>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            Type type = typeof(T);
            if (_services.ContainsKey(type))
            {
                throw new InvalidOperationException(
                    $"ServiceLocator: service '{type.FullName}' đã được đăng ký. Unregister trước khi đăng ký lại.");
            }

            _services.Add(type, service);
        }

        /// <summary>Lấy service đã đăng ký.</summary>
        /// <exception cref="InvalidOperationException">Chưa đăng ký service kiểu <typeparamref name="T"/>.</exception>
        public static T Get<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out object service))
            {
                return (T)service;
            }

            throw new InvalidOperationException(
                $"ServiceLocator: chưa đăng ký service '{typeof(T).FullName}'. Kiểm tra GameBootstrap (scene Boot) hoặc SetUp của test.");
        }

        /// <summary>Lấy service nếu có; trả false nếu chưa đăng ký.</summary>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out object obj))
            {
                service = (T)obj;
                return true;
            }

            service = null;
            return false;
        }

        /// <summary>Kiểu <typeparamref name="T"/> đã có service chưa.</summary>
        public static bool IsRegistered<T>() where T : class => _services.ContainsKey(typeof(T));

        /// <summary>Gỡ service kiểu <typeparamref name="T"/>. Trả false nếu không có.</summary>
        public static bool Unregister<T>() where T : class => _services.Remove(typeof(T));

        /// <summary>Gỡ toàn bộ service (kết thúc game / TearDown của test).</summary>
        public static void Clear() => _services.Clear();
    }
}
