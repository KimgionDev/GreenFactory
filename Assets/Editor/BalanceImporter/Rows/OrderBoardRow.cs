namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class OrderBoardRow
    {
        public int RowNumber { get; set; }
        public string OrderBoardId { get; set; }
        public int ActiveOrderCount { get; set; }
        public int RefreshEveryBursts { get; set; }
        public bool AllowManualRefresh { get; set; }
        public int ManualRefreshGold { get; set; }
        public string OrderPoolId { get; set; }
    }
}
