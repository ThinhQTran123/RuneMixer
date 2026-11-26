using UnityEngine;

namespace Game.Gameplay.Contracts
{
    /// <summary>Người thi triển spell (player). Rune Engine đọc vị trí/hướng ngắm qua đây, không phụ thuộc PlayerController.</summary>
    public interface ISpellCaster
    {
        Team Team { get; }
        Vector3 Position { get; }
        /// <summary>Hướng ngắm đã chuẩn hoá trên mặt phẳng XZ.</summary>
        Vector3 AimDirection { get; }
        /// <summary>Điểm ngắm trên mặt đất (chuột chiếu xuống mặt phẳng).</summary>
        Vector3 AimPoint { get; }
        Transform CastOrigin { get; }
    }
}
