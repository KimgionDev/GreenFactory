namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class OrderTemplateRow
    {
        public int RowNumber { get; set; }
        public string OrderId { get; set; }
        public string DisplayName { get; set; }
        public double Weight { get; set; }
        public double RewardMultiplierMin { get; set; }
        public double RewardMultiplierMax { get; set; }
    }
}
