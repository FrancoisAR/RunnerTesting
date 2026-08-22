using Core8;
using Data8;
using Xunit;

namespace Tests8.xUnit;

public class GreetingTests
{
    [Fact]
    public void Greeter_Add_ReturnsSum()
    {
        var greeter = new Greeter();
        Assert.Equal(5, greeter.Add(2, 3));
    }

    [Fact]
    public void GreetingRepository_RemembersHistory()
    {
        var repo = new GreetingRepository();
        repo.GreetAndRemember("net8");
        Assert.Single(repo.History);
    }
}
