using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.ViewModels;

public partial class CartLine : ObservableObject
{
    [ObservableProperty] private Product? product;
    [ObservableProperty] private int quantity = 1;
}

public partial class OrderViewModel : ViewModelBase
{
    private readonly IOrderService _orders;
    public OrderViewModel(IOrderService orders, IWarehouseService wh, IProductService pr)
    {
        _orders = orders;
        Warehouses = wh.GetActive();
        Products = pr.GetAll();
        Orders = orders.GetAll();
        Cart = new ObservableCollection<CartLine>();
    }

    [ObservableProperty] private List<Warehouse> warehouses = new();
    [ObservableProperty] private List<Product> products = new();
    [ObservableProperty] private List<Order> orders = new();
    [ObservableProperty] private Warehouse? selectedWarehouse;
    [ObservableProperty] private Product? selectedProduct;
    [ObservableProperty] private int quantity = 1;
    [ObservableProperty] private ObservableCollection<CartLine> cart;
    [ObservableProperty] private string customerName = "", phone = "", deliveryAddress = "", comment = "";
    [ObservableProperty] private string statusMessage = "", checkResultText = "";
    [ObservableProperty] private Order? selectedOrder;

    [RelayCommand]
    void AddToCart()
    {
        if (SelectedProduct == null) { StatusMessage = "Выберите товар."; return; }
        if (Quantity <= 0) { StatusMessage = "Количество > 0."; return; }
        var ex = Cart.FirstOrDefault(c => c.Product?.Id == SelectedProduct.Id);
        if (ex != null) ex.Quantity += Quantity;
        else Cart.Add(new CartLine { Product = SelectedProduct, Quantity = Quantity });
        StatusMessage = $"В корзину: {SelectedProduct.Name} × {Quantity}";
    }

    [RelayCommand] void ClearCart() { Cart.Clear(); CheckResultText = ""; StatusMessage = "Корзина очищена."; }

    [RelayCommand]
    void CheckStock()
    {
        if (SelectedWarehouse == null) { StatusMessage = "Выберите склад."; return; }
        if (Cart.Count == 0) { StatusMessage = "Корзина пуста."; return; }
        var items = Cart.Where(c => c.Product != null).Select(c => (c.Product!.Id, c.Quantity)).ToList();
        var r = _orders.CheckAvailability(SelectedWarehouse.Id, items);
        CheckResultText = string.Join("\n", r.Messages) + $"\n\nИтого: {r.TotalAmount:N2} ₽"
            + (r.IsAvailable ? "\n✓ Можно оформлять" : "\n✗ Не хватает товара");
        StatusMessage = r.IsAvailable ? "Проверка OK." : "Есть недостачи.";
    }

    [RelayCommand]
    void CreateOrder()
    {
        if (SelectedWarehouse == null) { StatusMessage = "Выберите склад."; return; }
        if (Cart.Count == 0) { StatusMessage = "Корзина пуста."; return; }
        if (string.IsNullOrWhiteSpace(CustomerName)) { StatusMessage = "Укажите ФИО."; return; }
        var items = Cart.Where(c => c.Product != null).Select(c => (c.Product!.Id, c.Quantity)).ToList();
        var (ok, msg, _) = _orders.CreateOrder(SelectedWarehouse.Id, CustomerName.Trim(), Phone.Trim(), DeliveryAddress.Trim(), items,
            string.IsNullOrWhiteSpace(Comment) ? null : Comment.Trim());
        StatusMessage = msg; CheckResultText = msg;
        if (ok) { Cart.Clear(); Orders = _orders.GetAll(); }
    }

    [RelayCommand] void Assemble() => Change(OrderStatus.Assembled);
    [RelayCommand] void Ship() => Change(OrderStatus.Shipped);
    [RelayCommand] void Cancel() => Change(OrderStatus.Cancelled);
    [RelayCommand] void RefreshOrders() { Orders = _orders.GetAll(); StatusMessage = "Обновлено."; }

    void Change(OrderStatus s)
    {
        if (SelectedOrder == null) { StatusMessage = "Выберите заказ."; return; }
        var (ok, msg) = _orders.ChangeStatus(SelectedOrder.Id, s);
        StatusMessage = msg;
        if (ok) Orders = _orders.GetAll();
    }
}
