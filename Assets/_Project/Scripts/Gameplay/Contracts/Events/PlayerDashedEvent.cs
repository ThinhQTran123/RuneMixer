using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi player dash (Trigger OnDash).</summary>
    public readonly struct PlayerDashedEvent : IEvent
    {
        public readonly Vector3 Origin;
        public readonly Vector3 Direction;

        public PlayerDashedEvent(Vector3 origin, Vector3 direction)
        {
            Origin = origin;
            Direction = direction;
        }
    }
}
