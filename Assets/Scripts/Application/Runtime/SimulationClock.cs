using System;

namespace GreenFactory.Application
{
    public sealed class SimulationClock : IClock
    {
        private double _elapsedSeconds;

        public long ElapsedMs => (long)Math.Floor(_elapsedSeconds * 1000.0 + 1e-9);
        public double ElapsedSeconds => _elapsedSeconds;
        public bool IsPaused { get; private set; }

        public void Advance(double deltaSeconds)
        {
            if (double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds) || deltaSeconds < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "Delta seconds must be non-negative and finite.");
            }

            if (IsPaused)
            {
                return;
            }

            _elapsedSeconds += deltaSeconds;
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
        }

        public void RestoreElapsedMs(long savedElapsedMs)
        {
            if (savedElapsedMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(savedElapsedMs), "Saved elapsed ms must be non-negative.");
            }

            _elapsedSeconds = savedElapsedMs / 1000.0;
        }
    }
}
