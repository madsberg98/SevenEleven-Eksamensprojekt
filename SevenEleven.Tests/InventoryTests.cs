using Microsoft.VisualStudio.TestTools.UnitTesting;
using SevenEleven.Core.Models;

namespace SevenEleven.Tests;

[TestClass]
public class InventoryTests
{
    [TestMethod]
    public void IsBelowMinimum_StockIsLow_ReturnsTrue()
    {
        // Arrange
        var inventory = new Inventory { Quantity = 5, MinimumStock = 12 };

        // Act
        bool result = inventory.IsBelowMinimum();

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsBelowMinimum_StockEqualsMinimum_ReturnsFalse()
    {
        var inventory = new Inventory { Quantity = 12, MinimumStock = 12 };

        bool result = inventory.IsBelowMinimum();

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AddQuantity_PositiveQuantity_IncreasesStock()
    {
        var inventory = new Inventory { Quantity = 5 };

        inventory.AddQuantity(6);

        Assert.AreEqual(11, inventory.Quantity);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-3)]
    public void AddQuantity_InvalidQuantity_ThrowsArgumentException(int quantity)
    {
        var inventory = new Inventory { Quantity = 5 };

        Assert.ThrowsExactly<ArgumentException>(() => inventory.AddQuantity(quantity));
    }
}
