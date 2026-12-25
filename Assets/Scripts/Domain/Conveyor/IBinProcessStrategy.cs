namespace GreenFactory.Domain
{
    public interface IBinProcessStrategy
    {
        BinProcessResult ProcessDrop(
            TrashRuntimeItem item,
            TrashCategory targetCategory,
            int currentBinCount,
            int binCapacity,
            ScoringConfigData scoringConfig);
    }
}
