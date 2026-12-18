using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;

namespace Pure.Primitives.Random.Tests.Number;

using Random = System.Random;

public sealed record RandomUShortTests
{
    [Fact]
    public void RangeAffectGeneration()
    {
        INumber<ushort> max = new RandomUShort(new UShort(10), new MaxUshort());
        INumber<ushort> min = new RandomUShort(new Zero<ushort>(), max);

        IEnumerable<ushort> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort(min, max))
                .Cast<INumber<ushort>>()
                .Select(x => x.NumberValue),
        ];

        Assert.True(values.All(x => min.NumberValue <= x && x < max.NumberValue));
    }

    [Fact]
    public void ThrowsExceptionOnMinValueGreaterThanMaxValue()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>

                new RandomUShort(new MaxUshort(), new MinUshort())
            .NumberValue
        );
    }

    [Fact]
    public void ProduceNormalStandardDeviationWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort(random))
                .Cast<INumber<ushort>>()
                .Select(x => (int)x.NumberValue),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 18000, 20000);
    }

    [Fact]
    public void ProduceNormalStandardDeviation()
    {
        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort())
                .Cast<INumber<ushort>>()
                .Select(x => (int)x.NumberValue),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 18000, 20000);
    }

    [Fact]
    public void MeanConsistencyWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort(random))
                .Cast<INumber<ushort>>()
                .Select(x => (int)x.NumberValue),
        ];

        double mean = values.Average();

        Assert.InRange(mean, 31767.0, 33767.0);
    }

    [Fact]
    public void MeanConsistency()
    {
        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort())
                .Cast<INumber<ushort>>()
                .Select(x => (int)x.NumberValue),
        ];

        double mean = values.Average();

        Assert.InRange(mean, 31767.0, 33767.0);
    }

    [Fact]
    public void DifferentSeedsProduceDifferentSequences()
    {
        Random random1 = new Random(42);
        Random random2 = new Random(137);

        IEnumerable<double> seq1 =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort(random1))
                .Cast<INumber<ushort>>()
                .Select(x => (double)x.NumberValue),
        ];

        IEnumerable<double> seq2 =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomUShort(random2))
                .Cast<INumber<ushort>>()
                .Select(x => (double)x.NumberValue),
        ];

        double mean1 = seq1.Average();
        double mean2 = seq2.Average();
        double numerator = seq1.Zip(seq2, (a, b) => (a - mean1) * (b - mean2)).Sum();
        double denom1 = Math.Sqrt(seq1.Sum(a => Math.Pow(a - mean1, 2)));
        double denom2 = Math.Sqrt(seq2.Sum(b => Math.Pow(b - mean2, 2)));
        double correlation = numerator / (denom1 * denom2);

        Assert.InRange(Math.Abs(correlation), 0, 0.05);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomUShort().Equals(new RandomUShort())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomUShort().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomUShort().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomUShort().ToString());
    }
}
