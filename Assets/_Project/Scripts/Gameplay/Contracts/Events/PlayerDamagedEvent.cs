using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi player nhận sát thương (Trigger OnDamaged / LowHealth, HUD).</summary>
    public readonly struct PlayerDamagedEvent : IEvent
    {
        public readonly float Amount;
        public readonly float CurrentHealth;
        public readonly float MaxHealth;

        public PlayerDamagedEvent(float amount, float currentHealth, float maxHealth)
        {
            Amount = amount;
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }
    }
}
