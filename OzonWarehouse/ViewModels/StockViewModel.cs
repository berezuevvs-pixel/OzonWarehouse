using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.ViewModels;

public partial class StockViewModel : ViewModelBase
{
    private readonly IStockService _stock;
    public StockViewModel(IStockService stock, IWarehouseService wh, IProductService pr)
    {
        _stock = stock;
        Warehouses = wh.GetActive();
        Products = pr.GetAll();
    }

    [ObservableProperty] private List<Warehouse> warehouses = new();
    [ObservableProperty] private List<Product> products = new();
    [ObservableProperty] private Warehouse? selectedWarehouse;
    [ObservableProperty] private Product? selectedProduct;
    [ObservableProperty] private int addQuantity = 1;
    [ObservableProperty] private List<StockItem> stockItems = new();
    [ObservableProperty] private string statusMessage = "";

    partial void OnSelectedWarehouseChanged(Warehouse? v) => LoadStock();

    void LoadStock()
    {
        StockItems = SelectedWarehouse == null ? new() : _stock.GetByWarehouse(SelectedWarehouse.Id);
    }

    [RelayCommand]
    void AddToStock()
    {
        if (SelectedWarehouse == null || SelectedProduct == null) { StatusMessage = "Выберите склад и товар."; return; }
        if (AddQuantity <= 0) { StatusMessage = "Количество > 0."; return; }
        if (_stock.AddStock(SelectedWarehouse.Id, SelectedProduct.Id, AddQuantity))
        {
            StatusMessage = $"Добавлено {AddQuantity} шт. «{SelectedProduct.Name}» → «{SelectedWarehouse.Name}».";
            LoadStock();
        }
        else StatusMessage = "Не удалось добавить.";
    }

    [RelayCommand] void Refresh() { LoadStock(); StatusMessage = "Обновлено."; }
}
