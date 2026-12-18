namespace Pure.Primitives.Random.Tests;

using Random = System.Random;

internal sealed class MaximumRandom : Random
{
    public override int Next(int maxValue)
    {
        return maxValue - 1;
    }

    public override int Next(int minValue, int maxValue)
    {
        return maxValue - 1;
    }
}
