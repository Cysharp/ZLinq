namespace ZLinq.Tests.Linq;

public class Empty
{
    [Fact]
    public void Standard()
    {
        ValueEnumerable.Empty<int>().Select(x => x).ToArray().ShouldBe(Enumerable.Empty<int>().ToArray());

        ValueEnumerable.Empty<int>().TryGetNonEnumeratedCount(out var count).ShouldBeTrue();
        count.ShouldBe(0);
    }

    [Fact]
    public void ForEach()
    {
        var e = Enumerable.Empty<int>().GetEnumerator();
        foreach (var item in ValueEnumerable.Empty<int>())
        {
            e.MoveNext();
            item.ShouldBe(e.Current);
        }
    }

    [Fact]
    public void TryGetSpanTryCopyTo()
    {
        var valueEnumerable = ValueEnumerable.Empty<int>();

        valueEnumerable.TryGetSpan(out var span).ShouldBeTrue();
        span.Length.ShouldBe(0);

        valueEnumerable.TryCopyTo([], 0).ShouldBeTrue();
        valueEnumerable.TryCopyTo(new int[1], 0).ShouldBeFalse();
        valueEnumerable.TryCopyTo(new int[1], ^1).ShouldBeFalse();
    }

    [Fact]
    public void ElementAccessThroughOperators()
    {
        Assert.Throws<InvalidOperationException>(() => ValueEnumerable.Empty<int>().Select(x => x - 1).First());
        Assert.Throws<InvalidOperationException>(() => ValueEnumerable.Empty<int>().Select(x => x - 1).Last());
        Assert.Throws<InvalidOperationException>(() => ValueEnumerable.Empty<int>().Reverse().First());
        Assert.Throws<InvalidOperationException>(() => ValueEnumerable.Empty<int>().OrderBy(x => x).First());

        ValueEnumerable.Empty<int>().Select(x => x - 1).FirstOrDefault().ShouldBe(0);
        ValueEnumerable.Empty<int>().Select(x => x - 1).LastOrDefault(-5).ShouldBe(-5);
        ValueEnumerable.Empty<int>().Select(x => x - 1).ElementAtOrDefault(3).ShouldBe(0);
        ValueEnumerable.Empty<int>().Reverse().FirstOrDefault(-5).ShouldBe(-5);
        ValueEnumerable.Empty<int>().Distinct().FirstOrDefault(-5).ShouldBe(-5);
        ValueEnumerable.Empty<int>().Union([2, 7]).First().ShouldBe(2);
    }
}
