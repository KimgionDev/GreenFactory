using System.Collections.Generic;

namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class BalanceWorkbookData
    {
        public List<LevelRow> Levels { get; } = new List<LevelRow>();
        public List<TrashTypeRow> TrashTypes { get; } = new List<TrashTypeRow>();
        public List<TrashPoolRow> TrashPools { get; } = new List<TrashPoolRow>();
        public List<WaveRow> Waves { get; } = new List<WaveRow>();
        public List<OrderBoardRow> OrderBoards { get; } = new List<OrderBoardRow>();
        public List<OrderTemplateRow> OrderTemplates { get; } = new List<OrderTemplateRow>();
        public List<OrderPoolRow> OrderPools { get; } = new List<OrderPoolRow>();
        public List<OrderLineRow> OrderLines { get; } = new List<OrderLineRow>();
        public List<RecipeRow> Recipes { get; } = new List<RecipeRow>();
        public List<UpgradeRow> Upgrades { get; } = new List<UpgradeRow>();
        public List<BossRow> Bosses { get; } = new List<BossRow>();
        public List<ScoringRow> Scoring { get; } = new List<ScoringRow>();
    }
}
