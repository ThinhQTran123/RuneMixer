using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Contracts
{
    /// <summary>
    /// Truy vấn mục tiêu cho spell. Impl mặc định duyệt EnemyRegistry (≤ 40 quái).
    /// Không cấp phát: kết quả ghi vào list do caller cung cấp (caller tự Clear/tái sử dụng).
    /// </summary>
    public interface ITargetQuery
    {
        int AliveCount { get; }
        bool TryGetNearest(Vector3 origin, float maxRange, out ITargetable target);
        /// <summary>Thêm các mục tiêu trong bán kính vào <paramref name="results"/>; trả về số đã thêm.</summary>
        int GetInRadius(Vector3 origin, float radius, List<ITargetable> results);
        /// <summary>Đếm số mục tiêu trong bán kính (cho Trigger Crowd), không cấp phát.</summary>
        int CountInRadius(Vector3 origin, float radius);
    }
}
