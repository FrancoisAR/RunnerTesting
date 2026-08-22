using Website.Services;

namespace Website.Tests;

[TestClass]
public sealed class GreetingServiceTests
{
    [TestMethod]
    public void Greet_ReturnsExpectedMessage()
    {
        var result = new GreetingService().Greet("net48");
        Assert.Contains("net48", result);
    }
}
