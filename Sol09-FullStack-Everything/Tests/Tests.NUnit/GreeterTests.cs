using Core.Legacy;
using NUnit.Framework;

namespace Tests.NUnit;

public class GreeterTests
{
    [Test]
    public void Greet_ContainsName()
    {
        Assert.That(new Greeter().Greet("net48"), Does.Contain("net48"));
    }
}
