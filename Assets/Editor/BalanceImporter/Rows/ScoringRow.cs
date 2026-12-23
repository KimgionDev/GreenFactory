namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class ScoringRow
    {
        public int RowNumber { get; set; }
        public string LevelId { get; set; }
        public int WrongDropGoldPenalty { get; set; }
        public int WrongDropScorePenalty { get; set; }
        public int PitItemGoldPenalty { get; set; }
        public int PitItemScorePenalty { get; set; }
        public int UnopenedBaleGoldPenalty { get; set; }
        public int UnopenedBaleScorePenalty { get; set; }
        public int OneStarMinScore { get; set; }
        public int TwoStarMinScore { get; set; }
        public int ThreeStarMinScore { get; set; }
    }
}
