using Modern.Core;
using Modern.Utils;
using Xunit;

namespace Modern.Tests;

public class GreeterTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        Assert.Equal(9, new Greeter().Add(4, 5));
    }

    [Fact]
    public void FormatShout_UppercasesGreeting()
    {
        var result = new GreetingFormatter().FormatShout("net48");
        Assert.Equal(result, result.ToUpperInvariant());
    }
}
