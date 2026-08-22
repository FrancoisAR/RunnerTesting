using SharedLib;
using Xunit;

namespace Tests.xUnit10;

public class GreeterTests
{
    [Fact]
    public void Greet_ContainsName()
    {
        Assert.Contains("net10", new Greeter().Greet("net10"));
    }
}
