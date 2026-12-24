namespace GreenFactory.Domain
{
    public enum TrashLifecycleState
    {
        OnConveyor = 0,
        HeldByPlayer = 1,
        TargetedByWorker = 2,
        Stored = 3,
        Fallen = 4
    }
}
