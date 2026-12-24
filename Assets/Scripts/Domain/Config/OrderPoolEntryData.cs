namespace GreenFactory.Domain
{
    public sealed class OrderPoolEntryData
    {
        public string OrderPoolId { get; }
        public string OrderId { get; }

        public OrderPoolEntryData(string orderPoolId, string orderId)
        {
            OrderPoolId = orderPoolId ?? string.Empty;
            OrderId = orderId ?? string.Empty;
        }
    }
}
