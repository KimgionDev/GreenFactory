using System;
using GreenFactory.Domain;

namespace GreenFactory.Presentation
{
    public interface IHUDView
    {
        event Action OnSkipRestClicked;
        event Action OnPauseClicked;
        event Action OnResumeClicked;

        void SetGold(int gold);
        void SetScore(int score);
        void SetBurstIndex(int burstIndex);
        void SetPhaseText(string phaseText);
        void SetRestCountdown(double remainingSeconds, bool visible, bool isWarning);
        void SetSkipRestVisible(bool visible);
        void SetBinCapacity(TrashCategory category, int current, int capacity, bool isWarning, bool isFull);
        void SetPausedOverlay(bool isPaused);
    }
}
