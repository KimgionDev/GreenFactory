namespace GreenFactory.Application
{
    public interface IClock
    {
        long ElapsedMs { get; }
        double ElapsedSeconds { get; }
        bool IsPaused { get; }
    }
}
