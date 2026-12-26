using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using OzonWarehouse.Services.Abstractions;
using OzonWarehouse.ViewModels;
using OzonWarehouse.Views;

namespace OzonWarehouse;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void Warehouses_Click(object s, RoutedEventArgs e) =>
        MainContent.Content = new WarehouseView { DataContext = App.Services.GetRequiredService<WarehouseViewModel>() };
    private void Products_Click(object s, RoutedEventArgs e) =>
        MainContent.Content = new ProductView { DataContext = App.Services.GetRequiredService<ProductViewModel>() };
    private void Stock_Click(object s, RoutedEventArgs e) =>
        MainContent.Content = new StockView { DataContext = App.Services.GetRequiredService<StockViewModel>() };
    private void Orders_Click(object s, RoutedEventArgs e) =>
        MainContent.Content = new OrderView { DataContext = App.Services.GetRequiredService<OrderViewModel>() };
    private void Report_Click(object s, RoutedEventArgs e) =>
        MainContent.Content = new ReportView { DataContext = App.Services.GetRequiredService<ReportViewModel>() };

    private void Seed_Click(object s, RoutedEventArgs e)
    {
        try
        {
            var (ok, msg) = App.Services.GetRequiredService<ISeedService>().SeedDemoData();
            MessageBox.Show(msg, ok ? "Данные в БД" : "Информация");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка заполнения");
        }
    }
}
