namespace GreenFactory.Domain
{
    public sealed class OrderBoardConfigData
    {
        public string OrderBoardId { get; }
        public int ActiveOrderCount { get; }
        public int RefreshEveryBursts { get; }
        public bool AllowManualRefresh { get; }
        public int ManualRefreshGold { get; }
        public string OrderPoolId { get; }

        public OrderBoardConfigData(
            string orderBoardId,
            int activeOrderCount,
            int refreshEveryBursts,
            bool allowManualRefresh,
            int manualRefreshGold,
            string orderPoolId)
        {
            OrderBoardId = orderBoardId ?? string.Empty;
            ActiveOrderCount = activeOrderCount;
            RefreshEveryBursts = refreshEveryBursts;
            AllowManualRefresh = allowManualRefresh;
            ManualRefreshGold = manualRefreshGold;
            OrderPoolId = orderPoolId ?? string.Empty;
        }
    }
}
