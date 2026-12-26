using OzonWarehouse.Models;
namespace OzonWarehouse.Services.Abstractions;
public interface IOrderService
{
    List<Order> GetAll();
    Order? FindByNumber(string orderNumber);
    Order? FindById(int id);
    OrderCheckResult CheckAvailability(int warehouseId, List<(int ProductId, int Quantity)> items);
    (bool Success, string Message, Order? Order) CreateOrder(
        int warehouseId, string customerName, string phone, string deliveryAddress,
        List<(int ProductId, int Quantity)> items, string? comment = null);
    (bool Success, string Message) ChangeStatus(int orderId, OrderStatus newStatus);
}
