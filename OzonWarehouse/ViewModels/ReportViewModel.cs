using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.ViewModels;

public partial class ReportViewModel : ViewModelBase
{
    private readonly IReportService _reports;
    public ReportViewModel(IReportService reports, IWarehouseService wh)
    {
        _reports = reports;
        Warehouses = wh.GetAll();
    }

    [ObservableProperty] private List<Warehouse> warehouses = new();
    [ObservableProperty] private Warehouse? selectedWarehouse;
    [ObservableProperty] private StockReport? report;

    [RelayCommand]
    void BuildReport()
    {
        if (SelectedWarehouse == null) return;
        try { Report = _reports.GetStockReport(SelectedWarehouse.Id); }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка отчёта");
        }
    }
}
