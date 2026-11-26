using UnityEngine;

namespace Game.Core.Pooling
{
    /// <summary>Pool GameObject theo prefab. Chỉ Factory gọi trực tiếp; code khác đi qua Factory.</summary>
    public interface IPoolService
    {
        /// <summary>Lấy instance của prefab (tạo mới nếu pool rỗng), đặt vị trí/xoay/parent, active, gọi IPoolable.OnSpawn.</summary>
        T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component;

        /// <summary>Trả instance về pool. Object không thuộc pool → bị Destroy kèm warning.</summary>
        void Despawn(Component instance);

        /// <summary>Tạo sẵn để pool của prefab có ít nhất <paramref name="count"/> instance inactive.</summary>
        void Prewarm<T>(T prefab, int count) where T : Component;

        /// <summary>Huỷ mọi instance (active lẫn inactive) do service tạo ra và xoá các pool.</summary>
        void ClearAll();
    }
}
