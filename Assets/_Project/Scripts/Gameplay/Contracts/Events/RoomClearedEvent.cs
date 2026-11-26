using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi phòng combat clear hết wave → Reward.</summary>
    public readonly struct RoomClearedEvent : IEvent
    {
        public readonly int NodeDepth;

        public RoomClearedEvent(int nodeDepth)
        {
            NodeDepth = nodeDepth;
        }
    }
}
