using Xunit;

namespace Domain8.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_ContainsName()
    {
        Assert.Contains("net8", new Greeter().Greet("net8"));
    }
}
