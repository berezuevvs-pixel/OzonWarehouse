using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.ViewModels;

public partial class WarehouseViewModel : ViewModelBase
{
    private readonly IWarehouseService _svc;
    public WarehouseViewModel(IWarehouseService svc) { _svc = svc; Load(); }

    [ObservableProperty] private List<Warehouse> warehouses = new();
    [ObservableProperty] private Warehouse? selectedWarehouse;
    [ObservableProperty] private string formName = "", formAddress = "", formCity = "";
    [ObservableProperty] private bool formIsActive = true;
    [ObservableProperty] private string statusMessage = "";
    private int _editId;

    void Load() => Warehouses = _svc.GetAll();

    partial void OnSelectedWarehouseChanged(Warehouse? v)
    {
        if (v == null) return;
        _editId = v.Id; FormName = v.Name; FormAddress = v.Address; FormCity = v.City; FormIsActive = v.IsActive;
        StatusMessage = $"Редактирование: {v.Name}";
    }

    [RelayCommand] void New() { _editId = 0; SelectedWarehouse = null; FormName = FormAddress = FormCity = ""; FormIsActive = true; StatusMessage = "Новый склад"; }

    [RelayCommand]
    void Save()
    {
        if (string.IsNullOrWhiteSpace(FormName)) { StatusMessage = "Укажите название."; return; }
        var w = new Warehouse { Id = _editId, Name = FormName.Trim(), Address = FormAddress.Trim(), City = FormCity.Trim(), IsActive = FormIsActive };
        bool ok = _editId == 0 ? _svc.Add(w) : _svc.Update(w);
        StatusMessage = ok ? "Сохранено." : "Ошибка сохранения.";
        if (ok) { Load(); if (_editId == 0) New(); }
    }

    [RelayCommand]
    void Delete()
    {
        if (_editId == 0) { StatusMessage = "Выберите склад."; return; }
        StatusMessage = _svc.Delete(_editId) ? "Удалён." : "Нельзя удалить: есть остатки или заказы.";
        if (StatusMessage.StartsWith("Удалён")) { Load(); New(); }
    }
}
