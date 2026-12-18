using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Random.Bool;

namespace Pure.Primitives.Random.Tests.Bool;

using Random = System.Random;

public sealed record RandomBoolTests
{
    [Fact]
    public void ProduceCorrectlyWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomBool(random))
                .Cast<IBool>()
                .Select(x => Convert.ToInt32(x.BoolValue)),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 0.45, 0.53);
    }

    [Fact]
    public void ProduceCorrectlyOnSequentialCall()
    {
        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomBool())
                .Cast<IBool>()
                .Select(x => Convert.ToInt32(x.BoolValue)),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 0.45, 0.53);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomBool().Equals(new RandomBool())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomBool().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomBool().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomBool().ToString());
    }
}
