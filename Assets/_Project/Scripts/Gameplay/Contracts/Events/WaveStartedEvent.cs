using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi một wave bắt đầu (UI "Wave 2/3").</summary>
    public readonly struct WaveStartedEvent : IEvent
    {
        public readonly int WaveIndex;
        public readonly int WaveCount;

        public WaveStartedEvent(int waveIndex, int waveCount)
        {
            WaveIndex = waveIndex;
            WaveCount = waveCount;
        }
    }
}
