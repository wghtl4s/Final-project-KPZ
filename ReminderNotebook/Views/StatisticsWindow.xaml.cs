using System.Windows;
using Microsoft.Win32;
using ReminderNotebook.Services.Interfaces;
using ReminderNotebook.ViewModels;

namespace ReminderNotebook.Views;

public partial class StatisticsWindow : Window
{
    private readonly IExportService _exportService;

    public StatisticsWindow(StatisticsViewModel viewModel, IExportService exportService)
    {
        InitializeComponent();
        DataContext = viewModel;
        _exportService = exportService;
    }

    private async void OnExportJsonClick(object sender, RoutedEventArgs e)
    {
        var saveFileDialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json",
            FileName = $"NotesExport_{DateTime.Now:yyyyMMdd}"
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            bool result = await _exportService.ExportToJsonAsync(saveFileDialog.FileName);
            if (result)
            {
                MessageBox.Show("Дані успішно експортовано в JSON!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Помилка при експорті даних.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void OnExportCsvClick(object sender, RoutedEventArgs e)
    {
        var saveFileDialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"NotesExport_{DateTime.Now:yyyyMMdd}"
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            bool result = await _exportService.ExportToCsvAsync(saveFileDialog.FileName);
            if (result)
            {
                MessageBox.Show("Дані успішно експортовано в CSV!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Помилка при експорті даних.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
