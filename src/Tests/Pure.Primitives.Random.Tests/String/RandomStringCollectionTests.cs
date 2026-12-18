using System.Collections;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;

namespace Pure.Primitives.Random.Tests.String;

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
