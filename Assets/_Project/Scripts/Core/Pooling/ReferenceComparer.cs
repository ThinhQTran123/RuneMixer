using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Core.Pooling
{
    /// <summary>So sánh theo tham chiếu (bỏ qua Equals/GetHashCode override) để pool theo dõi đúng instance.</summary>
    internal sealed class ReferenceComparer<T> : IEqualityComparer<T> where T : class
    {
        public static readonly ReferenceComparer<T> Instance = new ReferenceComparer<T>();

        private ReferenceComparer()
        {
        }

        public bool Equals(T x, T y) => ReferenceEquals(x, y);

        public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
