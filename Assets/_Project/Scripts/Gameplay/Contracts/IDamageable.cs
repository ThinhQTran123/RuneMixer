using UnityEngine;

namespace Game.Gameplay.Contracts
{
    public interface IDamageable
    {
        Team Team { get; }
        bool IsAlive { get; }
        Vector3 Position { get; }
        DamageResult TakeDamage(in DamageInfo info);
    }
}
