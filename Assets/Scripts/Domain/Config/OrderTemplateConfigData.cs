namespace GreenFactory.Domain
{
    public sealed class OrderTemplateConfigData
    {
        public string OrderId { get; }
        public string DisplayName { get; }
        public double Weight { get; }
        public double RewardMultiplierMin { get; }
        public double RewardMultiplierMax { get; }

        public OrderTemplateConfigData(
            string orderId,
            string displayName,
            double weight,
            double rewardMultiplierMin,
            double rewardMultiplierMax)
        {
            OrderId = orderId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            Weight = weight;
            RewardMultiplierMin = rewardMultiplierMin;
            RewardMultiplierMax = rewardMultiplierMax;
        }
    }
}
