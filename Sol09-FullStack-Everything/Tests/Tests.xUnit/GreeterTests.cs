using Core.Modern;
using Xunit;

namespace Tests.xUnit;

public class GreeterTests
{
    [Fact]
    public void Greet_ContainsName()
    {
        Assert.Contains("net8", new Greeter().Greet("net8"));
    }
}
