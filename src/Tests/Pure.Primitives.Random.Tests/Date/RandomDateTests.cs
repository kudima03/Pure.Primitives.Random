using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Random.Date;

namespace Pure.Primitives.Random.Tests.Date;

using Random = System.Random;

public sealed record RandomDateTests
{
    [Fact]
    public void ProduceFirstSupportedDate()
    {
        IDate date = new RandomDate(new MinimumRandom());

        Assert.Equal(1, date.Year.NumberValue);
        Assert.Equal(1, date.Month.NumberValue);
        Assert.Equal(1, date.Day.NumberValue);
    }

    [Fact]
    public void ProduceLastSupportedDate()
    {
        IDate date = new RandomDate(new MaximumRandom());

        Assert.Equal(9999, date.Year.NumberValue);
        Assert.Equal(12, date.Month.NumberValue);
        Assert.Equal(31, date.Day.NumberValue);
    }

    [Fact]
    public void ProduceCorrectDate()
    {
        Random random = new Random();

        IEnumerable<IDate> values = Enumerable
            .Range(0, 10000)
            .Select(_ => new RandomDate(random));

        Assert.All(
            values,
            x => new DateOnly(x.Year.NumberValue, x.Month.NumberValue, x.Day.NumberValue)
        );
    }

    [Fact]
    public void ProduceNormalStandardDeviationOnDay()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomDate(random))
                .Cast<IDate>()
                .Select(x => (int)x.Day.NumberValue),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 7.0, 10.5);
    }

    [Fact]
    public void ProduceNormalStandardDeviationOnMonth()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomDate(random))
                .Cast<IDate>()
                .Select(x => (int)x.Month.NumberValue),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 2.8, 3.9);
    }

    [Fact]
    public void ProduceNormalStandardDeviationOnYear()
    {
        Random random = new Random();

        IEnumerable<int> values =
        [
            .. Enumerable
                .Range(0, 10000)
                .Select(_ => new RandomDate(random))
                .Cast<IDate>()
                .Select(x => (int)x.Year.NumberValue),
        ];

        double mean = values.Average();
        double variance = values.Average(v => Math.Pow(v - mean, 2));
        double stdDev = Math.Sqrt(variance);

        Assert.InRange(stdDev, 2500, 3300);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomDate().Equals(new RandomDate())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomDate().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomDate().GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new RandomDate().ToString());
    }
}
