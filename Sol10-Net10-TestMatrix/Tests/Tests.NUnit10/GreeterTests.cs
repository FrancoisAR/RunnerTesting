using SharedLib;
using NUnit.Framework;

namespace Tests.NUnit10;

public class GreeterTests
{
    [Test]
    public void Greet_ContainsName()
    {
        Assert.That(new Greeter().Greet("net10"), Does.Contain("net10"));
    }
}
