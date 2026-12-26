using OzonWarehouse.Models;
using Xunit;

namespace OzonWarehouse.Tests;

public class OrderModelTests
{
    [Theory]
    [InlineData(0, "Новый")]
    [InlineData(2, "Подтверждён")]
    [InlineData(3, "Собран")]
    [InlineData(4, "Отгружен")]
    [InlineData(5, "Отменён")]
    public void StatusName_MatchesStatusId(int statusId, string expected)
    {
        var order = new Order { StatusId = statusId };
        Assert.Equal(expected, order.StatusName);
    }

    [Fact]
    public void OrderItem_Total_IsPriceTimesQuantity()
    {
        var item = new OrderItem { Price = 100.50m, Quantity = 3 };
        Assert.Equal(301.50m, item.Total);
    }
}
