using System.Collections;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;

namespace Pure.Primitives.Random.Tests.String;

using Random = System.Random;

public sealed record RandomStringCollectionTests
{
    [Fact]
    public void ProduceDifferentLengths()
    {
        IReadOnlyCollection<int> lengths =
        [
            .. new RandomStringCollection(new UShort(50)).Select(x => x.TextValue.Length),
        ];

        Assert.InRange(lengths.Distinct().Count(), 49, 50);
    }

    [Fact]
    public void ProduceEqualStringsWithEqualSeeds()
    {
        IEnumerable<string> first =
        [
            .. new RandomStringCollection(new Random(42))
                .Take(3)
                .Select(x => x.TextValue),
        ];

        IEnumerable<string> second =
        [
            .. new RandomStringCollection(new Random(42))
                .Take(3)
                .Select(x => x.TextValue),
        ];

        Assert.Equal(first, second);
    }

    [Fact]
    public void ProduceEqualStringsWithEqualSeedsAndCount()
    {
        IEnumerable<string> first =
        [
            .. new RandomStringCollection(new UShort(3), new Random(42)).Select(x =>
                x.TextValue
            ),
        ];

        IEnumerable<string> second =
        [
            .. new RandomStringCollection(new UShort(3), new Random(42)).Select(x =>
                x.TextValue
            ),
        ];

        Assert.Equal(first, second);
    }

    [Fact]
    public void ProduceCharactersOnlyFromProvidedRandom()
    {
        IEnumerable<char> symbols = new RandomStringCollection(new MaximumRandom())
            .Take(3)
            .SelectMany(x => x.TextValue);

        Assert.Equal([(char)(char.MaxValue - 1)], symbols.Distinct());
    }

    [Fact]
    public void ProduceCharactersOnlyFromProvidedRandomWithCount()
    {
        IEnumerable<char> symbols = new RandomStringCollection(
            new UShort(3),
            new MaximumRandom()
        ).SelectMany(x => x.TextValue);

        Assert.Equal([(char)(char.MaxValue - 1)], symbols.Distinct());
    }

    [Fact]
    public void ThrowsExceptionWhenLengthsShorterThanCount()
    {
        IEnumerable<IString> randoms = new RandomStringCollection(
            new UShort(100),
            new RandomUShortCollection(new UShort(50))
        );

        _ = Assert.Throws<ArgumentException>(() => randoms.Count());
    }

    [Fact]
    public void ProduceExactCount()
    {
        const ushort count = 1000;
        Assert.Equal(
            count,
            new RandomStringCollection(new UShort(count), new MinUshort()).Count()
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable randoms = new RandomStringCollection();

        int i = 0;

        foreach (object value in randoms)
        {
            i++;
        }

        Assert.True(i > 0);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomStringCollection(new MinUshort(), new MinUshort()).Equals(
                new RandomStringCollection(new MinUshort(), new MinUshort())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomStringCollection(new MinUshort(), new MinUshort()).Equals(
                new object()
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomStringCollection(new MinUshort(), new MinUshort()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new RandomStringCollection(new MinUshort(), new MinUshort()).ToString()
        );
    }
}
