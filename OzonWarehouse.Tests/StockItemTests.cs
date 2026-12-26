using OzonWarehouse.Models;
using Xunit;

namespace OzonWarehouse.Tests;

public class StockItemTests
{
    [Fact]
    public void IsLow_WhenQuantityEqualsMin_ReturnsTrue()
    {
        var item = new StockItem { Quantity = 5, MinQuantity = 5 };
        Assert.True(item.IsLow);
    }

    [Fact]
    public void IsLow_WhenQuantityBelowMin_ReturnsTrue()
    {
        var item = new StockItem { Quantity = 2, MinQuantity = 10 };
        Assert.True(item.IsLow);
    }

    [Fact]
    public void IsLow_WhenQuantityAboveMin_ReturnsFalse()
    {
        var item = new StockItem { Quantity = 50, MinQuantity = 10 };
        Assert.False(item.IsLow);
    }
}
