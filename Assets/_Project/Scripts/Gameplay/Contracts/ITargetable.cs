namespace Game.Gameplay.Contracts
{
    /// <summary>Mục tiêu mà spell/weapon có thể nhắm tới (quái, boss).</summary>
    public interface ITargetable : IDamageable, IStatusReceiver
    {
        /// <summary>Id duy nhất trong phòng hiện tại — dùng để tránh trúng lặp (pierce/bounce).</summary>
        int TargetId { get; }
        float Radius { get; }
    }
}
