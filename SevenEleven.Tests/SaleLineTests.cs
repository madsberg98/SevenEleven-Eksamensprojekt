using Microsoft.VisualStudio.TestTools.UnitTesting;
using SevenEleven.Core.Models;

namespace SevenEleven.Tests;

[TestClass]
public class SaleLineTests
{
    [TestMethod]
    public void CalculateLineTotal_ThreeItems_ReturnsTotal()
    {
        var line = new SaleLine { Quantity = 3, SalePrice = 20m };

        decimal result = line.CalculateLineTotal();

        Assert.AreEqual(60m, result);
    }
}
