using Legacy.Core;
using Legacy.Data;

namespace Legacy.Tests;

[TestClass]
public sealed class CalculatorTests
{
    [TestMethod]
    public void Core_Add_ReturnsSum()
    {
        Assert.AreEqual(5, new Calculator().Add(2, 3));
    }

    [TestMethod]
    public void Data_Repository_DelegatesToCore()
    {
        Assert.AreEqual(7, new Repository().AddAndDescribe(3, 4));
    }
}
