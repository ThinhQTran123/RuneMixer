using Game.Core.Events;

namespace Game.Gameplay.Contracts.Events
{
    /// <summary>Raise khi một wave được clear.</summary>
    public readonly struct WaveClearedEvent : IEvent
    {
        public readonly int WaveIndex;
        public readonly int WaveCount;

        public WaveClearedEvent(int waveIndex, int waveCount)
        {
            WaveIndex = waveIndex;
            WaveCount = waveCount;
        }
    }
}
