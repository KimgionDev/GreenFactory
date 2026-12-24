namespace GreenFactory.Application
{
    public interface IRandomSource
    {
        int Seed { get; }
        double NextDouble();
        int NextInt(int minInclusive, int maxExclusive);
    }
}
