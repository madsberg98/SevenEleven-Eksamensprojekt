using Microsoft.VisualStudio.TestTools.UnitTesting;
using SevenEleven.Core.Models;

namespace SevenEleven.Tests;

[TestClass]
public class SeasonPeriodTests
{
    [TestMethod]
    public void IsActive_DateWithinPeriod_ReturnsTrue()
    {
        var period = new SeasonPeriod
        {
            StartDate = new DateTime(2026, 12, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        bool result = period.IsActive(new DateTime(2026, 12, 15));

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsActive_DateOutsidePeriod_ReturnsFalse()
    {
        var period = new SeasonPeriod
        {
            StartDate = new DateTime(2026, 12, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        bool result = period.IsActive(new DateTime(2027, 1, 15));

        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(31)]
    public void IsActive_BoundaryDate_ReturnsTrue(int day)
    {
        var period = new SeasonPeriod
        {
            StartDate = new DateTime(2026, 12, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        bool result = period.IsActive(new DateTime(2026, 12, day));

        Assert.IsTrue(result);
    }
}
