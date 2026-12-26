using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.ViewModels;

public partial class ProductViewModel : ViewModelBase
{
    private readonly IProductService _svc;
    public ProductViewModel(IProductService svc) { _svc = svc; Load(); }

    [ObservableProperty] private List<Product> products = new();
    [ObservableProperty] private Product? selectedProduct;
    [ObservableProperty] private string formSku = "", formName = "", formCategory = "", formUnit = "шт";
    [ObservableProperty] private decimal formPrice;
    [ObservableProperty] private string statusMessage = "";
    private int _editId;

    void Load() => Products = _svc.GetAll();

    partial void OnSelectedProductChanged(Product? v)
    {
        if (v == null) return;
        _editId = v.Id; FormSku = v.Sku; FormName = v.Name; FormCategory = v.Category; FormPrice = v.Price; FormUnit = v.Unit;
        StatusMessage = $"Редактирование: {v.Name}";
    }

    [RelayCommand] void New() { _editId = 0; SelectedProduct = null; FormSku = FormName = FormCategory = ""; FormPrice = 0; FormUnit = "шт"; StatusMessage = "Новый товар"; }

    [RelayCommand]
    void Save()
    {
        if (string.IsNullOrWhiteSpace(FormSku) || string.IsNullOrWhiteSpace(FormName)) { StatusMessage = "Артикул и название обязательны."; return; }
        if (FormPrice < 0) { StatusMessage = "Цена не может быть < 0."; return; }
        var p = new Product { Id = _editId, Sku = FormSku.Trim(), Name = FormName.Trim(), Category = FormCategory.Trim(), Price = FormPrice, Unit = string.IsNullOrWhiteSpace(FormUnit) ? "шт" : FormUnit.Trim() };
        bool ok = _editId == 0 ? _svc.Add(p) : _svc.Update(p);
        StatusMessage = ok ? "Сохранено." : "Ошибка (возможно, артикул занят).";
        if (ok) { Load(); if (_editId == 0) New(); }
    }

    [RelayCommand]
    void Delete()
    {
        if (_editId == 0) { StatusMessage = "Выберите товар."; return; }
        StatusMessage = _svc.Delete(_editId) ? "Удалён." : "Нельзя удалить: есть в остатках/заказах.";
        if (StatusMessage.StartsWith("Удалён")) { Load(); New(); }
    }
}
