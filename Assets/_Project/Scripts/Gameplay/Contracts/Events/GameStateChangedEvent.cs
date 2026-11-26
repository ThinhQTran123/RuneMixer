using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise mỗi lần game flow chuyển state.</summary>
    public readonly struct GameStateChangedEvent : IEvent
    {
        public readonly GameFlowState Previous;
        public readonly GameFlowState Current;

        public GameStateChangedEvent(GameFlowState previous, GameFlowState current)
        {
            Previous = previous;
            Current = current;
        }
    }
}
