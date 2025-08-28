using FluentAssertions;
using DoJoin.Core.Infrastructure;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Core.Tests.Infrastructure;

[TestFixture]
public class TypeFinderTests : BaseDoJoinTest
{
    [Test]
    public void TypeFinderBenchmarkFindings()
    {
        var finder = GetService<ITypeFinder>();
        var type = finder.FindClassesOfType<ISomeInterface>().ToList();
        type.Count.Should().Be(1);
        typeof(ISomeInterface).IsAssignableFrom(type.FirstOrDefault()).Should().BeTrue();
    }

    public interface ISomeInterface
    {
    }

    public class SomeClass : ISomeInterface
    {
    }
}