using System;

namespace GreenFactory.Domain
{
    public sealed class ConveyorSessionState
    {
        private readonly ScoringConfigData _scoringConfig;
        private readonly IBinProcessStrategy _binProcessStrategy;
        private readonly int[] _binCounts = new int[3];
        private readonly int[] _binCapacities = new int[3];

        public int Gold { get; private set; }
        public int Score { get; private set; }
        public float BinWarningRatio { get; }
        public bool IsBankrupt => Gold < 0;

        public event Action<int, int, int> OnGoldChanged;
        public event Action<int, int, int> OnScoreChanged;
        public event Action<TrashCategory, int, int, bool, bool> OnBinCountChanged;
        public event Action<TrashRuntimeItem, BinProcessResult> OnTrashDropped;
        public event Action<int, int, bool> OnPitPenalty;
        public event Action OnBankrupt;

        public ConveyorSessionState(
            LevelConfigData levelConfig,
            ScoringConfigData scoringConfig,
            GameplayRulesData gameplayRules,
            IBinProcessStrategy binProcessStrategy = null)
        {
            if (levelConfig == null)
            {
                throw new ArgumentNullException(nameof(levelConfig));
            }

            _scoringConfig = scoringConfig ?? throw new ArgumentNullException(nameof(scoringConfig));
            if (gameplayRules == null)
            {
                throw new ArgumentNullException(nameof(gameplayRules));
            }

            _binProcessStrategy = binProcessStrategy ?? new DefaultBinProcessStrategy();

            Gold = levelConfig.InitialGold;
            Score = Math.Max(0, levelConfig.InitialScore);
            BinWarningRatio = gameplayRules.BinWarningRatio;

            _binCapacities[(int)TrashCategory.Organic] = Math.Max(0, levelConfig.OrganicCapacity);
            _binCapacities[(int)TrashCategory.Recyclable] = Math.Max(0, levelConfig.RecyclableCapacity);
            _binCapacities[(int)TrashCategory.Hazardous] = Math.Max(0, levelConfig.HazardousCapacity);
        }

        public BinProcessResult TryDropIntoBin(TrashRuntimeItem item, TrashCategory targetCategory)
        {
            int index = (int)targetCategory;
            int currentCount = _binCounts[index];
            int capacity = _binCapacities[index];

            BinProcessResult result = _binProcessStrategy.ProcessDrop(
                item,
                targetCategory,
                currentCount,
                capacity,
                _scoringConfig);

            if (result.Accepted)
            {
                _binCounts[index] = result.NewBinCount;
                OnBinCountChanged?.Invoke(
                    targetCategory,
                    result.NewBinCount,
                    capacity,
                    IsBinWarning(targetCategory),
                    IsBinFull(targetCategory));
            }

            ApplyDeltas(result.GoldDelta, result.ScoreDelta);
            OnTrashDropped?.Invoke(item, result);
            return result;
        }

        public bool ApplyTrashPitPenalty(TrashRuntimeItem item)
        {
            if (item == null || !item.TryFinalizeFallen())
            {
                return false;
            }

            int goldDelta = -_scoringConfig.PitItemGoldPenalty;
            int scoreDelta = -_scoringConfig.PitItemScorePenalty;
            ApplyDeltas(goldDelta, scoreDelta);
            OnPitPenalty?.Invoke(goldDelta, scoreDelta, false);
            return true;
        }

        public bool ApplyBalePitPenalty(BaleHealth bale)
        {
            if (bale == null || !bale.TryMarkFallenToPit())
            {
                return false;
            }

            int goldDelta = -_scoringConfig.UnopenedBaleGoldPenalty;
            int scoreDelta = -_scoringConfig.UnopenedBaleScorePenalty;
            ApplyDeltas(goldDelta, scoreDelta);
            OnPitPenalty?.Invoke(goldDelta, scoreDelta, true);
            return true;
        }

        public int GetBinCount(TrashCategory category) => _binCounts[(int)category];

        public int GetBinCapacity(TrashCategory category) => _binCapacities[(int)category];

        public bool IsBinWarning(TrashCategory category)
        {
            int capacity = GetBinCapacity(category);
            if (capacity <= 0)
            {
                return false;
            }

            return ((double)GetBinCount(category) / capacity) + 1e-6 >= BinWarningRatio;
        }

        public bool IsBinFull(TrashCategory category) => GetBinCount(category) >= GetBinCapacity(category);

        private void ApplyDeltas(int goldDelta, int scoreDelta)
        {
            if (goldDelta != 0)
            {
                int oldGold = Gold;
                Gold = oldGold + goldDelta;
                OnGoldChanged?.Invoke(oldGold, Gold, goldDelta);

                if (oldGold >= 0 && Gold < 0)
                {
                    OnBankrupt?.Invoke();
                }
            }

            if (scoreDelta != 0)
            {
                int oldScore = Score;
                Score = Math.Max(0, oldScore + scoreDelta);
                int actualDelta = Score - oldScore;
                if (actualDelta != 0)
                {
                    OnScoreChanged?.Invoke(oldScore, Score, actualDelta);
                }
            }
        }
    }
}
