using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi số Gold của run thay đổi.</summary>
    public readonly struct GoldChangedEvent : IEvent
    {
        public readonly int Current;
        public readonly int Delta;

        public GoldChangedEvent(int current, int delta)
        {
            Current = current;
            Delta = delta;
        }
    }
}
