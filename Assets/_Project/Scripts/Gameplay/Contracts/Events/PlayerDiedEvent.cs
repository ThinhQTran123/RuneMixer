using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi player chết → RunEnd.</summary>
    public readonly struct PlayerDiedEvent : IEvent
    {
        public readonly Vector3 Position;

        public PlayerDiedEvent(Vector3 position)
        {
            Position = position;
        }
    }
}
