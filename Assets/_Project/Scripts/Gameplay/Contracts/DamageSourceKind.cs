namespace Game.Gameplay.Contracts
{
    /// <summary>Nguồn gốc sát thương — Trigger rune lọc theo đây (ví dụ Hex chỉ kích nổ bởi ManualLane).</summary>
    public enum DamageSourceKind
    {
        Unknown = 0,
        Weapon = 1,
        AutoLane = 2,
        ManualLane = 3,
        StatusEffect = 4,
        Enemy = 5,
        Environment = 6
    }
}
