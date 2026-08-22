using SharedLib;

namespace Tests.MSTestFx48;

[TestClass]
public sealed class GreeterTests
{
    [TestMethod]
    public void Greet_ContainsName()
    {
        Assert.Contains("net48", new Greeter().Greet("net48"));
    }
}
