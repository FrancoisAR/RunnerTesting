using Modern.Common;
using NUnit.Framework;

namespace Modern.Tests.NUnit;

public class GreeterTests
{
    [Test]
    public void Add_ReturnsSum()
    {
        Assert.That(new Greeter().Add(4, 5), Is.EqualTo(9));
    }
}
