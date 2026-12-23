namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class OrderLineRow
    {
        public int RowNumber { get; set; }
        public string OrderId { get; set; }
        public int LineIndex { get; set; }
        public string ItemForm { get; set; }
        public string Category { get; set; }
        public int QuantityMin { get; set; }
        public int QuantityMax { get; set; }
        public int GoldPerUnit { get; set; }
    }
}
