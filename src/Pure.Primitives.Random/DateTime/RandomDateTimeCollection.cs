using System.Collections;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Random.Number;

namespace Pure.Primitives.Random.DateTime;

using Random = System.Random;

public sealed record RandomDateTimeCollection : IEnumerable<IDateTime>
{
    private readonly INumber<ushort> _count;

    private readonly Random _random;

    public RandomDateTimeCollection()
        : this(Random.Shared) { }

    public RandomDateTimeCollection(Random random)
        : this(new RandomUShort(random), random) { }

    public RandomDateTimeCollection(INumber<ushort> count)
        : this(count, Random.Shared) { }

    public RandomDateTimeCollection(INumber<ushort> count, Random random)
    {
        _count = count;
        _random = random;
    }

    public IEnumerator<IDateTime> GetEnumerator()
    {
        return Enumerable
            .Range(0, _count.NumberValue)
            .Select(_ => new RandomDateTime(_random))
            .GetEnumerator();
    }

    public bool Equals(RandomDateTimeCollection? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
