using OrderApp.Discounts;

namespace OrderApp.Tests;

[TestClass]
public class DiscountTests
{
    [TestMethod]
    public void Total_of_100_is_90()
    {
        Assert.AreEqual(90m, Discount.Apply(100m));
    }

    [TestMethod]
    public void Total_of_0_is_0()
    {
        Assert.AreEqual(0m, Discount.Apply(0m));
    }
}
