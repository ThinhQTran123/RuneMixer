using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi một quái chết (toàn cục — UI, Gold, thống kê, Trigger OnKill).</summary>
    public readonly struct EnemyKilledEvent : IEvent
    {
        public readonly int TargetId;
        public readonly Vector3 Position;
        public readonly ElementType KillingElement;
        public readonly DamageSourceKind SourceKind;
        public readonly int SourceLaneIndex;
        public readonly int GoldValue;

        public EnemyKilledEvent(int targetId, Vector3 position, ElementType killingElement, DamageSourceKind sourceKind, int sourceLaneIndex, int goldValue)
        {
            TargetId = targetId;
            Position = position;
            KillingElement = killingElement;
            SourceKind = sourceKind;
            SourceLaneIndex = sourceLaneIndex;
            GoldValue = goldValue;
        }
    }
}
