using Legacy.Common;
using NUnit.Framework;

namespace Legacy.Tests.NUnit;

public class CalculatorTests
{
    [Test]
    public void Add_ReturnsSum()
    {
        Assert.That(new Calculator().Add(2, 3), Is.EqualTo(5));
    }
}
