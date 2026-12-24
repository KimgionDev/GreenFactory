namespace GreenFactory.Domain
{
    public sealed class OrderLineConfigData
    {
        public string OrderId { get; }
        public int LineIndex { get; }
        public string ItemForm { get; }
        public TrashCategory Category { get; }
        public int QuantityMin { get; }
        public int QuantityMax { get; }
        public int GoldPerUnit { get; }

        public OrderLineConfigData(
            string orderId,
            int lineIndex,
            string itemForm,
            TrashCategory category,
            int quantityMin,
            int quantityMax,
            int goldPerUnit)
        {
            OrderId = orderId ?? string.Empty;
            LineIndex = lineIndex;
            ItemForm = itemForm ?? string.Empty;
            Category = category;
            QuantityMin = quantityMin;
            QuantityMax = quantityMax;
            GoldPerUnit = goldPerUnit;
        }
    }
}
