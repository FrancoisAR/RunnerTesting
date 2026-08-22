using Xunit;

namespace Contracts.Tests;

public class GreetingContractTests
{
    [Fact]
    public void Greet_ReturnsExpectedMessage()
    {
        var contract = new GreetingContract();
        Assert.Contains("net48", contract.Greet("test"));
    }
}
