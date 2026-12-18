using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Random.DayOfWeek;

namespace Pure.Primitives.Random.Tests.DayOfWeek;

using Random = System.Random;

public sealed record RandomDayOfWeekTests
{
    [Fact]
    public void ProduceFirstDayAsMinimum()
    {
        Assert.Equal(
            1,
            new RandomDayOfWeek(new MinimumRandom()).DayNumberValue.NumberValue
        );
    }

    [Fact]
    public void ProduceSeventhDayAsMaximum()
    {
        Assert.Equal(
            7,
            new RandomDayOfWeek(new MaximumRandom()).DayNumberValue.NumberValue
        );
    }

    [Fact]
    public void ProduceOnlyExistingDays()
    {
        Random random = new Random(42);

        IEnumerable<int> days = Enumerable
            .Range(0, 10000)
            .Select(_ => new RandomDayOfWeek(random))
            .Select(x => (int)x.DayNumberValue.NumberValue)
            .Distinct()
            .Order();

        Assert.Equal(Enumerable.Range(1, 7), days);
    }

    [Fact]
    public void ProduceNormalStandardDeviationWithSharedProvider()
    {
        Random random = new Random();

        IEnumerable<double> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomDayOfWeek(random))
                .Cast<IDayOfWeek>()
                .Select(x => Convert.ToDouble(x.DayNumberValue.NumberValue)),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 1.7, 2.4);
    }

    [Fact]
    public void ProduceNormalStandardDeviation()
    {
        IEnumerable<double> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomDayOfWeek())
                .Cast<IDayOfWeek>()
                .Select(x => Convert.ToDouble(x.DayNumberValue.NumberValue)),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 1.7, 2.4);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomDayOfWeek().Equals(new RandomDayOfWeek())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomDayOfWeek().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomDayOfWeek().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomDayOfWeek().ToString());
    }
}
