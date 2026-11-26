namespace Game.Core.Pooling
{
    /// <summary>Object dùng lại qua pool. Reset toàn bộ trạng thái ở <see cref="OnDespawn"/>.</summary>
    public interface IPoolable
    {
        /// <summary>Gọi khi object được lấy ra khỏi pool (đã active, đã đặt vị trí).</summary>
        void OnSpawn();

        /// <summary>Gọi khi object trả về pool (trước khi bị tắt).</summary>
        void OnDespawn();
    }
}
