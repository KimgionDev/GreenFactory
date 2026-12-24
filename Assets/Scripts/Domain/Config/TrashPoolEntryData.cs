namespace GreenFactory.Domain
{
    public sealed class TrashPoolEntryData
    {
        public string PoolId { get; }
        public string TrashId { get; }
        public double Weight { get; }

        public TrashPoolEntryData(string poolId, string trashId, double weight)
        {
            PoolId = poolId ?? string.Empty;
            TrashId = trashId ?? string.Empty;
            Weight = weight;
        }
    }
}
