using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi Hex trên quái bị kích nổ bởi manual lane (Trigger OnHexDetonated).</summary>
    public readonly struct HexDetonatedEvent : IEvent
    {
        public readonly int TargetId;
        public readonly Vector3 Position;
        public readonly int Stacks;
        public readonly int SourceLaneIndex;

        public HexDetonatedEvent(int targetId, Vector3 position, int stacks, int sourceLaneIndex)
        {
            TargetId = targetId;
            Position = position;
            Stacks = stacks;
            SourceLaneIndex = sourceLaneIndex;
        }
    }
}
