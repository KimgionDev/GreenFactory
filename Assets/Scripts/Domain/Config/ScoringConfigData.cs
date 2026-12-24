namespace GreenFactory.Domain
{
    public sealed class ScoringConfigData
    {
        public string LevelId { get; }
        public int WrongDropGoldPenalty { get; }
        public int WrongDropScorePenalty { get; }
        public int PitItemGoldPenalty { get; }
        public int PitItemScorePenalty { get; }
        public int UnopenedBaleGoldPenalty { get; }
        public int UnopenedBaleScorePenalty { get; }
        public int OneStarMinScore { get; }
        public int TwoStarMinScore { get; }
        public int ThreeStarMinScore { get; }

        public ScoringConfigData(
            string levelId,
            int wrongDropGoldPenalty,
            int wrongDropScorePenalty,
            int pitItemGoldPenalty,
            int pitItemScorePenalty,
            int unopenedBaleGoldPenalty,
            int unopenedBaleScorePenalty,
            int oneStarMinScore,
            int twoStarMinScore,
            int threeStarMinScore)
        {
            LevelId = levelId ?? string.Empty;
            WrongDropGoldPenalty = wrongDropGoldPenalty;
            WrongDropScorePenalty = wrongDropScorePenalty;
            PitItemGoldPenalty = pitItemGoldPenalty;
            PitItemScorePenalty = pitItemScorePenalty;
            UnopenedBaleGoldPenalty = unopenedBaleGoldPenalty;
            UnopenedBaleScorePenalty = unopenedBaleScorePenalty;
            OneStarMinScore = oneStarMinScore;
            TwoStarMinScore = twoStarMinScore;
            ThreeStarMinScore = threeStarMinScore;
        }
    }
}
