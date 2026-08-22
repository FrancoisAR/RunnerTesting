using Core10;

namespace Tests10.MSTest;

[TestClass]
public sealed class GreeterTests
{
    [TestMethod]
    public void Greet_ReturnsExpectedMessage()
    {
        var greeter = new Greeter();
        Assert.AreEqual("Hello, net10! (from Core10, net10.0)", greeter.Greet("net10"));
    }

    [TestMethod]
    public void Add_ReturnsSum()
    {
        Assert.AreEqual(7, new Greeter().Add(3, 4));
    }
}
