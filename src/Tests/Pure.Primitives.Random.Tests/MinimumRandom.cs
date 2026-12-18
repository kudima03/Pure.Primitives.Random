namespace Pure.Primitives.Random.Tests;

using Random = System.Random;

internal sealed class MinimumRandom : Random
{
    public override int Next(int maxValue)
    {
        return 0;
    }

    public override int Next(int minValue, int maxValue)
    {
        return minValue;
    }
}
